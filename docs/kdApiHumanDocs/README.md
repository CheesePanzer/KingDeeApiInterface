# 金蝶 API 人类文档抓取

脚本：

```text
tools/kd_api_doc_crawler.py
```

脚本读取 CSV 清单，通过金蝶公开接口抓取页面中从“接口基本信息”到“错误码”的完整 Markdown 文档。每个 API 保存为单独的 `.md` 文件，不解析或改写其中的参数表格和 JSON 示例。

## CSV 格式

可直接使用目录中的模板：

```text
docs/kdApiHumanDocs/api-list.template.csv
```

```csv
名称,链接,已爬取
客户批量启用,https://dev.kingdee.com/open/detail/api/1769178934819182592,否
```

必需列：

- `名称`：输出文件名，不需要填写 `.md`；
- `链接`：金蝶 API 详情页链接，也可以直接填写数字页面 ID；
- `已爬取`：可省略该列，脚本会自动添加。

`已爬取` 的以下值会被视为已经完成，不再请求：

```text
是、已爬取、完成、done、true、yes、y、1
```

空值、`否`、`未爬取` 等其他值会重新抓取，并覆盖同名 Markdown 文件。抓取并写入成功后，脚本立即将该行改为 `是`；失败时保持原值，方便下次重试。

CSV 使用 UTF-8 编码。脚本写回时使用带 BOM 的 UTF-8，便于 Excel 正确识别中文。

## 运行

使用默认输出目录 `docs/kdApiHumanDocs`：

```powershell
py tools/kd_api_doc_crawler.py path/to/api-list.csv
```

指定输出目录：

```powershell
py tools/kd_api_doc_crawler.py path/to/api-list.csv -o path/to/output
```

调整请求间隔和超时：

```powershell
py tools/kd_api_doc_crawler.py path/to/api-list.csv --delay 1 --timeout 60
```

默认在每次成功请求后等待 0.5 秒。只使用 Python 标准库，不需要安装第三方包。

## 输出内容

输出直接取自页面数据的 `detail_tag`，完整保留：

- 接口基本信息和请求 URL；
- 请求头参数表；
- 请求体参数表；
- 返回参数表；
- 完整请求结构示例；
- 完整返回结构示例；
- 错误码表。

因此请求包络中的 `data` 是对象还是数组，会以官网页面展示的完整示例为准，不再根据 DTS 字段猜测。
