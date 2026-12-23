#!/usr/bin/env python3
"""Crawl the human-readable documentation region from Kingdee API detail pages."""

from __future__ import annotations

import argparse
import csv
import json
import re
import sys
import time
from pathlib import Path
from typing import Any
from urllib.error import HTTPError, URLError
from urllib.parse import parse_qs, urlencode, urlparse
from urllib.request import Request, urlopen


API_ENDPOINT = "https://dev.kingdee.com/prod-api/kd/ecos/open/queryOpenAPI"
DONE_VALUES = {"1", "true", "yes", "y", "是", "已爬取", "完成", "done"}
INVALID_FILENAME_CHARS = re.compile(r'[<>:"/\\|?*\x00-\x1f]')
DOCUMENT_START = "## 接口基本信息"
DOCUMENT_END = "## 错误码"


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description="按 CSV 清单抓取金蝶 API 页面中的完整人类可读 Markdown 文档。"
    )
    parser.add_argument("csv_file", type=Path, help="CSV 清单，列名为：名称,链接,已爬取")
    parser.add_argument(
        "-o",
        "--output-dir",
        type=Path,
        default=Path("docs/kdApiHumanDocs"),
        help="文档输出目录，默认 docs/kdApiHumanDocs",
    )
    parser.add_argument(
        "--delay",
        type=float,
        default=0.5,
        help="每次成功请求后的间隔秒数，默认 0.5",
    )
    parser.add_argument(
        "--timeout",
        type=float,
        default=30,
        help="单次请求超时秒数，默认 30",
    )
    return parser.parse_args()


def is_done(value: str | None) -> bool:
    return (value or "").strip().casefold() in DONE_VALUES


def extract_group_id(value: str) -> str:
    text = value.strip()
    if text.isdigit():
        return text

    parsed = urlparse(text)
    query = parse_qs(parsed.query)
    group = query.get("group", [""])[0]
    if group.isdigit():
        return group

    match = re.search(r"/open/detail/(?:api|restfulAPI)/(\d+)(?:/|$)", parsed.path)
    if match:
        return match.group(1)
    raise ValueError("链接中没有找到 API 页面 ID")


def fetch_json(group_id: str, timeout: float) -> dict[str, Any]:
    url = f"{API_ENDPOINT}?{urlencode({'group': group_id})}"
    request = Request(
        url,
        headers={
            "Accept": "application/json",
            "User-Agent": "KingDeeApi documentation crawler/1.0",
            "lang": "zh",
        },
    )
    with urlopen(request, timeout=timeout) as response:
        charset = response.headers.get_content_charset() or "utf-8"
        return json.loads(response.read().decode(charset))


def select_row(payload: dict[str, Any], group_id: str) -> dict[str, Any]:
    if payload.get("code") != 200:
        raise ValueError(f"服务返回失败：{payload.get('msg') or payload.get('code')}")
    data = payload.get("data")
    rows = data.get("rows") if isinstance(data, dict) else None
    if not isinstance(rows, list) or not rows:
        raise ValueError("接口没有返回文档记录")
    if len(rows) > 1:
        exact = [row for row in rows if str(row.get("group")) == group_id]
        if len(exact) == 1:
            return exact[0]
        raise ValueError(f"接口返回 {len(rows)} 条记录，无法确定目标文档")
    if not isinstance(rows[0], dict):
        raise ValueError("文档记录格式无效")
    return rows[0]


def extract_human_document(row: dict[str, Any]) -> str:
    document = row.get("detail_tag")
    if not isinstance(document, str) or not document.strip():
        raise ValueError("detail_tag 为空，页面没有人类可读文档")

    document = document.replace("\r\n", "\n").replace("\r", "\n").strip()
    start = document.find(DOCUMENT_START)
    if start < 0:
        raise ValueError(f"文档缺少 {DOCUMENT_START}")
    document = document[start:]
    if DOCUMENT_END not in document:
        raise ValueError(f"文档缺少 {DOCUMENT_END}")
    return document.rstrip() + "\n"


def safe_filename(name: str, group_id: str) -> str:
    cleaned = INVALID_FILENAME_CHARS.sub("_", name.strip()).rstrip(". ")
    return f"{cleaned or group_id}.md"


def read_manifest(path: Path) -> tuple[list[str], list[dict[str, str]]]:
    with path.open("r", encoding="utf-8-sig", newline="") as file:
        reader = csv.DictReader(file)
        if reader.fieldnames is None:
            raise ValueError("CSV 缺少表头")
        fieldnames = list(reader.fieldnames)
        required = {"名称", "链接"}
        missing = required.difference(fieldnames)
        if missing:
            raise ValueError(f"CSV 缺少列：{', '.join(sorted(missing))}")
        if "已爬取" not in fieldnames:
            fieldnames.append("已爬取")
        rows = [dict(row) for row in reader]
    return fieldnames, rows


def write_manifest(path: Path, fieldnames: list[str], rows: list[dict[str, str]]) -> None:
    temporary = path.with_name(f"{path.name}.tmp")
    with temporary.open("w", encoding="utf-8-sig", newline="") as file:
        writer = csv.DictWriter(file, fieldnames=fieldnames, extrasaction="ignore")
        writer.writeheader()
        writer.writerows(rows)
    temporary.replace(path)


def crawl(args: argparse.Namespace) -> int:
    if not args.csv_file.is_file():
        print(f"CSV 文件不存在：{args.csv_file}", file=sys.stderr)
        return 2
    if args.delay < 0 or args.timeout <= 0:
        print("--delay 不能为负数，--timeout 必须大于 0", file=sys.stderr)
        return 2

    try:
        fieldnames, rows = read_manifest(args.csv_file)
        args.output_dir.mkdir(parents=True, exist_ok=True)
    except (OSError, ValueError) as exc:
        print(f"初始化失败：{exc}", file=sys.stderr)
        return 2

    pending = [(index, row) for index, row in enumerate(rows) if not is_done(row.get("已爬取"))]
    if not pending:
        print("没有未爬取的记录。")
        return 0

    succeeded = 0
    failed = 0
    for position, (index, row) in enumerate(pending, start=1):
        name = (row.get("名称") or "").strip()
        link = (row.get("链接") or "").strip()
        label = name or link or f"第 {index + 2} 行"
        try:
            if not link:
                raise ValueError("链接为空")
            group_id = extract_group_id(link)
            payload = fetch_json(group_id, args.timeout)
            api_row = select_row(payload, group_id)
            document = extract_human_document(api_row)
            output_name = safe_filename(name or str(api_row.get("name") or ""), group_id)
            output_path = args.output_dir / output_name
            output_path.write_text(document, encoding="utf-8")
            row["已爬取"] = "是"
            write_manifest(args.csv_file, fieldnames, rows)
            succeeded += 1
            print(f"[{position}/{len(pending)}] 已爬取：{label} -> {output_path}")
            if args.delay and position < len(pending):
                time.sleep(args.delay)
        except (HTTPError, URLError, TimeoutError, OSError, ValueError, json.JSONDecodeError) as exc:
            failed += 1
            print(f"[{position}/{len(pending)}] 失败：{label}：{exc}", file=sys.stderr)

    print(f"完成：成功 {succeeded}，失败 {failed}，跳过 {len(rows) - len(pending)}。")
    return 1 if failed else 0


def main() -> int:
    return crawl(parse_args())


if __name__ == "__main__":
    raise SystemExit(main())
