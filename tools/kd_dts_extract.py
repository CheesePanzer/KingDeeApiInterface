#!/usr/bin/env python3
"""Convert Kingdee DTS exports into concise JSON API reports for LLM review."""

from __future__ import annotations

import argparse
import json
import sys
from datetime import datetime, timedelta, timezone
from pathlib import Path
from typing import Any, Iterable


SEPARATOR = "@ISC@"

# Verified against the current official web-page samples. Unknown codes stay visible.
HTTP_METHODS = {"1": "POST"}


def localized(value: Any, locale: str) -> Any:
    if not isinstance(value, dict):
        return value
    for key in (locale, "zh_CN", "GLang", "en_US", "zh_TW"):
        selected = value.get(key)
        if selected not in (None, ""):
            return selected
    return next((item for item in value.values() if item not in (None, "")), None)


def required_value(value: Any) -> bool | None:
    if value in ("1", 1, True, "true", "True"):
        return True
    if value in ("0", 0, False, "false", "False"):
        return False
    return None


def format_timestamp(value: Any) -> str:
    if not isinstance(value, (int, float)):
        return str(value) if value not in (None, "") else ""
    # Official pages display Cosmic timestamps in UTC+8.
    utc8 = timezone(timedelta(hours=8))
    instant = datetime.fromtimestamp(value / 1000, tz=utc8)
    return instant.strftime("%Y-%m-%d %H:%M:%S UTC+8")


def creator_name(record: dict[str, Any], locale: str) -> str:
    creator = record.get("creator") or {}
    name = localized(creator.get("name"), locale)
    if isinstance(name, str) and not name.startswith("$["):
        return name
    modifier = record.get("modifier") or {}
    return localized(modifier.get("name"), locale) or creator.get("number") or ""


def remove_outer_parentheses(text: str) -> str:
    stripped = text.strip()
    if len(stripped) >= 2 and stripped.startswith("(") and stripped.endswith(")"):
        return stripped[1:-1]
    raise ValueError("引用元数据没有使用圆括号包裹")


def parse_dts(path: Path) -> list[dict[str, Any]]:
    text = path.read_text(encoding="utf-8-sig")
    if text.count(SEPARATOR) != 1:
        raise ValueError(f"应有一个 {SEPARATOR!r} 分隔符，实际为 {text.count(SEPARATOR)} 个")
    reference_text, records_text = text.split(SEPARATOR, 1)
    reference = json.loads(remove_outer_parentheses(reference_text))
    records = json.loads(records_text)
    if not isinstance(reference, dict) or not isinstance(records, list) or not records:
        raise ValueError("DTS 顶层结构无效或接口记录为空")

    result = []
    for index, record in enumerate(records):
        if not isinstance(record, dict):
            raise ValueError(f"第 {index + 1} 条接口记录不是对象")
        result.append({"source": path.name, "reference": reference, "record": record})
    return result


def extract_fields(
    items: list[dict[str, Any]], direction: str, locale: str
) -> list[dict[str, Any]]:
    if direction == "request":
        name_key, type_key = "paramname", "paramtype"
        required_key, description_key = "must", "bodyparamdes"
        level_key, example_key = "body_level", "example"
    else:
        name_key, type_key = "respparamname", "respparamtype"
        required_key, description_key = "respparammust", "respdes"
        level_key, example_key = "resp_level", "respexample"

    fields = []
    for item in items:
        level_value = item.get(level_key)
        try:
            level = max(int(level_value or 1), 1)
        except (TypeError, ValueError):
            level = 1
        field = {
            "name": item.get(name_key),
            "type": item.get(type_key),
            "description": localized(item.get(description_key), locale) or "",
            "level": level,
            "example": parse_example(item.get(example_key), locale),
        }
        if direction == "request":
            field["required"] = required_value(item.get(required_key))
        fields.append(field)
    return fields


def parse_example(value: Any, locale: str) -> Any:
    raw = localized(value, locale)
    if not isinstance(raw, str) or raw == "":
        return None
    try:
        return json.loads(raw)
    except json.JSONDecodeError:
        return raw


def request_example(items: list[dict[str, Any]], locale: str) -> Any:
    """Build only the field object; DTS does not reliably describe its transport envelope."""
    nodes: list[dict[str, Any]] = []
    by_id: dict[Any, dict[str, Any]] = {}
    for item in items:
        node = {"source": item, "value": parse_example(item.get("example"), locale)}
        nodes.append(node)
        if item.get("id") is not None:
            by_id[item["id"]] = node

    roots: dict[str, Any] = {}
    for node in nodes:
        item = node["source"]
        name = item.get("paramname")
        if not name:
            continue
        parent = by_id.get(item.get("pid"))
        if parent is None:
            roots[name] = node["value"]
            continue
        parent_value = parent["value"]
        if isinstance(parent_value, list) and parent_value and isinstance(parent_value[0], dict):
            parent_value[0][name] = node["value"]
        elif isinstance(parent_value, dict):
            parent_value[name] = node["value"]
    return roots or None


def extract_api(api: dict[str, Any], locale: str) -> dict[str, Any]:
    source = api["source"]
    reference = api["reference"]
    record = api["record"]
    name = localized(record.get("name"), locale) or reference.get("number") or source
    description = localized(record.get("discription"), locale)
    raw_method = record.get("httpmethod")
    method = HTTP_METHODS.get(str(raw_method), f"未知（DTS 编码：{raw_method}）")
    request_fields = record.get("bodyentryentity") or []
    response_fields = record.get("respentryentity") or []

    headers = record.get("headerentryentity") or []
    generated_example = request_example(request_fields, locale)
    notes = []
    if not response_fields:
        notes.append("DTS 未包含返回参数和返回结构示例，不能仅根据该文件设计强类型返回模型。")
    else:
        notes.append("DTS 包含返回字段定义，但不一定包含完整返回 JSON 示例。")
    if raw_method is not None and str(raw_method) not in HTTP_METHODS:
        notes.append(f"请求方式内部编码 {raw_method} 尚未确认，未自动映射。")
    if generated_example is not None:
        notes.append("requestExample 仅由字段示例组合；DTS 未可靠描述 data 等请求外层结构。")

    return {
        "name": name,
        "operationId": record.get("number"),
        "description": description or "",
        "method": method,
        "path": record.get("urlformat"),
        "productVersion": f"Cosmic V{record.get('cosmicver')}",
        "apiVersion": record.get("version"),
        "updatedAt": format_timestamp(record.get("modifytime")),
        "creator": creator_name(record, locale),
        "sourceFile": source,
        "headers": [
            {
                "name": item.get("headername"),
                "value": localized(item.get("headervalue"), locale) or "",
                "description": localized(item.get("headerdes"), locale) or "",
            }
            for item in headers
        ],
        "requestFields": extract_fields(request_fields, "request", locale),
        "responseFields": extract_fields(response_fields, "response", locale),
        "requestExample": generated_example,
        "responseExample": None,
        "notes": notes,
    }


def discover(inputs: Iterable[str]) -> list[Path]:
    files: set[Path] = set()
    for raw_input in inputs:
        path = Path(raw_input)
        if path.is_dir():
            files.update(item for item in path.rglob("*.dts") if item.is_file())
        elif path.is_file() and path.suffix.lower() == ".dts":
            files.add(path)
        else:
            raise FileNotFoundError(f"输入不存在或不是 DTS 文件：{path}")
    return sorted(files, key=lambda item: item.as_posix().casefold())


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="提取 DTS 中人类可读的 API 契约并生成 JSON 报告。")
    parser.add_argument("inputs", nargs="+", help="DTS 文件或目录，目录会递归扫描")
    parser.add_argument("-o", "--output", type=Path, help="输出 JSON 文件；省略时写入标准输出")
    parser.add_argument("--locale", default="zh_CN", help="首选语言，默认 zh_CN")
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    try:
        paths = discover(args.inputs)
        if not paths:
            raise FileNotFoundError("没有找到 .dts 文件")
        apis = [api for path in paths for api in parse_dts(path)]
    except (FileNotFoundError, OSError, UnicodeError, ValueError, json.JSONDecodeError) as exc:
        print(f"提取失败：{exc}", file=sys.stderr)
        return 1

    report = {
        "reportVersion": "1.0",
        "locale": args.locale,
        "description": "供 LLM 审阅和设计接口的人类可读 API 契约；不用于直接生成源码。",
        "apis": [extract_api(api, args.locale) for api in apis],
    }
    content = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(content, encoding="utf-8")
    else:
        if hasattr(sys.stdout, "reconfigure"):
            sys.stdout.reconfigure(encoding="utf-8")
        sys.stdout.write(content)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
