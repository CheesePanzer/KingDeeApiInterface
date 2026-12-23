## 接口基本信息
用途说明：BOM维护批量新增操作  
请求方式：POST  
请求URL：/v2/fmm/pdm_mftbom/batchAdd  
创建者：administrator  
## 请求头参数  
| 参数名称    | 参数值  | 说明  |   
| :----  |  :----  |  :----  |  
| Content-Type | application/json | 内容格式 |  
| accesstoken | 获取的accesstoken值 | Token认证方式的请求令牌，其它访问策略请查看认证鉴权指南了解。 |  
| Idempotency-Key | 唯一的requestId | 非必传参数，防止接口被重复调用 |  
| x-acgw-identity | 获取的x-acgw-identity值 | 调用API的身份标识，第三方应用启用后自动颁发 |  
## 请求体参数  
| 参数名称    | 参数类型    | 必填  | 说明  | 层级  | 示例  |   
| :----  |  :----  |  :----  |  :----  |  :----  |  :----  |  
| number | String | 是 | BOM编码 | 1 | "BOM-1123-001538" |  
| createorg_number | String | 是 | 创建组织.编码 | 1 | "tenant_shr_dev" |  
| type_number | String | 是 | BOM类型.编码 | 1 | "MFGBOM" |  
| bomuse | String | 是 | BOM用途 [A:自制, B:委外, C:报价, D:组装] | 1 | ",A,B,C,D," |  
| iscoproduct | Boolean | 否 | 联副产品 | 1 | true |  
| material_number | String | 是 | 产品编码.编码 | 1 | "huajuan-11210" |  
| auxproperty | Flex | 否 | 辅助属性 | 1 | - |  
| unitid_number | String | 是 | 生产单位.编码 | 1 | "UM-611" |  
| baseunitid_number | String | 是 | 基本单位.编码 | 1 | "UM-611" |  
| qty | Decimal | 否 | 生产单位数量 | 1 | "540" |  
| baseqty | Decimal | 否 | 基本单位数量 | 1 | "540" |  
| yieldrate | Decimal | 否 | 成品率% | 1 | "96.8" |  
| copentry | Entries | 否 | 联副产品 | 1 | [{},{}] |  
| &nbsp;&nbsp;-copentrytype | String | 是 | 联副产品.产品类型 [10720:联产品, 10730:副产品] | 2 | "10720" |  
| &nbsp;&nbsp;-seq | Integer | 否 | 联副产品.分录行号 | 2 | 1 |  
| &nbsp;&nbsp;-copentrymaterial_number | String | 否 | 产品编码.编码 | 2 | "huajuan-2401030201" |  
| &nbsp;&nbsp;-copentryversion_number | String | 否 | 物料版本.物料版本编码 | 2 | "" |  
| &nbsp;&nbsp;-copentryauxproperty | Flex | 否 | 联副产品.辅助属性 | 2 | - |  
| &nbsp;&nbsp;-copentryprodunit_number | String | 是 | 生产单位.编码 | 2 | "double" |  
| &nbsp;&nbsp;-copentryunit_number | String | 是 | 基本单位.编码 | 2 | "pcs" |  
| &nbsp;&nbsp;-copentryprodqty | Decimal | 否 | 联副产品.生产单位数量 | 2 | "25" |  
| &nbsp;&nbsp;-copentryqty | Decimal | 否 | 联副产品.基本单位数量 | 2 | "50" |  
| &nbsp;&nbsp;-copentryvaliddate | DateTime | 是 | 联副产品.生效时间 | 2 | "2024-03-08 14:27:20" |  
| &nbsp;&nbsp;-copentryinvaliddate | DateTime | 是 | 联副产品.失效时间 | 2 | "2999-12-31 23:59:59" |  
| &nbsp;&nbsp;-copentryremark | String | 否 | 联副产品.备注 | 2 | "联副产品第一行分录" |  
| entry | Entries | 是 | 子项信息 | 1 | [{},{}] |  
| &nbsp;&nbsp;-entrytype | String | 是 | 子项信息.选配类型 [A:库存] | 2 | "A" |  
| &nbsp;&nbsp;-entrymaterial_number | String | 是 | 子项编码.编码 | 2 | "huajuan-11211" |  
| &nbsp;&nbsp;-entryversion_number | String | 否 | 物料版本.物料版本编码 | 2 | "" |  
| &nbsp;&nbsp;-entryauxproperty | Flex | 否 | 子项信息.辅助属性 | 2 | - |  
| &nbsp;&nbsp;-entrymaterialattr | String | 否 | 子项信息.物料属性 [10030:自制, 10040:外购, 10050:委外, 10020:虚拟, 10060:内协] | 2 | "10030" |  
| &nbsp;&nbsp;-entrychildtype | String | 是 | 子项信息.子项类型 [1:标准件, 2:返还件] | 2 | "1" |  
| &nbsp;&nbsp;-entryprovideorg_number | String | 否 | 供应组织.编码 | 2 | "tenant_shr_dev" |  
| &nbsp;&nbsp;-entrybomid_number | String | 否 | BOM编码.BOM编码 | 2 | "" |  
| &nbsp;&nbsp;-entryqtytype | String | 是 | 子项信息.用量类型 [A:变动, B:固定, C:阶梯] | 2 | "A" |  
| &nbsp;&nbsp;-childunitid_number | String | 是 | 子项单位.编码 | 2 | "double" |  
| &nbsp;&nbsp;-childnumerator | String | 是 | 子项信息.用量：分子 | 2 | "1" |  
| &nbsp;&nbsp;-childdenominator | String | 是 | 子项信息.用量：分母 | 2 | "1" |  
| &nbsp;&nbsp;-entryscraprate | String | 否 | 子项信息.变动损耗率% | 2 | "10" |  
| &nbsp;&nbsp;-entryownertype | String | 是 | 子项信息.货主类型 [bos_org:业务组织, bd_supplier:供应商, bd_customer:客户] | 2 | "bos_org" |  
| &nbsp;&nbsp;-entryowner_number | String | 否 | 货主.编码 | 2 | null |  
| &nbsp;&nbsp;-entrysupplyorg_number | String | 否 | 发料组织.编码 | 2 | null |  
| &nbsp;&nbsp;-entrywarehouse_number | String | 否 | 默认发料仓库.编码 | 2 | null |  
| &nbsp;&nbsp;-entrylocation_number | String | 否 | 默认发料仓位.编码 | 2 | null |  
| &nbsp;&nbsp;-entryissuemode | String | 是 | 子项信息.领送料方式 [11010:生产领料, 11030:看板, 11050:直送, 11040:不领料] | 2 | "11010" |  
| &nbsp;&nbsp;-entryisstockalloc | Boolean | 否 | 子项信息.备料调拨 | 2 | false |  
| &nbsp;&nbsp;-entryoutorg_number | String | 否 | 调出库存组织.编码 | 2 | null |  
| &nbsp;&nbsp;-entryoutwarehouse_number | String | 否 | 调出仓库.编码 | 2 | null |  
| &nbsp;&nbsp;-entryoutlocation_number | String | 否 | 调出仓位.编码 | 2 | null |  
| &nbsp;&nbsp;-entryisbackflush | String | 是 | 子项信息.倒冲 [A:不倒冲, B:始终倒冲, C:工作中心决定是否倒冲] | 2 | "A" |  
| &nbsp;&nbsp;-entryvaliddate | DateTime | 是 | 子项信息.生效时间 | 2 | "2024-03-08 14:14:16" |  
| &nbsp;&nbsp;-entryinvaliddate | DateTime | 是 | 子项信息.失效时间 | 2 | "2999-12-31 23:59:59" |  
| &nbsp;&nbsp;-entryiskey | Boolean | 否 | 子项信息.关键件 | 2 | false |  
| &nbsp;&nbsp;-entryisjumplevel | Boolean | 否 | 子项信息.跳层 | 2 | false |  
| &nbsp;&nbsp;-entryleadtime | Integer | 否 | 子项信息.提前期偏置时间(天) | 2 | 31 |  
| &nbsp;&nbsp;-replacegroup | Integer | 否 | 子项信息.替代组号 | 2 | 0 |  
| &nbsp;&nbsp;-entryisreplace | Boolean | 否 | 子项信息.替代件 | 2 | false |  
| &nbsp;&nbsp;-entryisreplaceplanmm | Boolean | 否 | 子项信息.替代主料 | 2 | false |  
| &nbsp;&nbsp;-reppriority | Integer | 否 | 子项信息.优先级 | 2 | 1 |  
| &nbsp;&nbsp;-entryreplacemode | String | 否 | 子项信息.替代方式 [A:替代, B:取代, C:按比例] | 2 | "A" |  
| &nbsp;&nbsp;-entryreplacestrategy | String | 否 | 子项信息.替代策略 [1001:整批替代, 1002:混用替代, 1003:整批+混用, 1004:手工替代] | 2 | "1001" |  
| &nbsp;&nbsp;-entryreplaceplan_id | Long | 否 | 替代方案.id | 2 | "0" |  
| &nbsp;&nbsp;-replaceplanentryid | Long | 否 | 子项信息.替代方案分录ID | 2 | "0" |  
| &nbsp;&nbsp;-entrytagnum | String | 否 | 子项信息.位号 | 2 | "e1,e2,e3,e4,e5" |  
| &nbsp;&nbsp;-entrytagnum_tag | String | 否 | 子项信息.位号_详情 | 2 | "e1,e2,e3,e4,e5" |  
| &nbsp;&nbsp;-pid | Long | 否 | 子项信息.pid | 2 | "0" |  
| &nbsp;&nbsp;-id | Long | 否 | 子项信息.id | 2 | "1904437142588405760" |  
| &nbsp;&nbsp;-qtyentry | Entries | 否 | 阶梯用量 | 2 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;--seq | Integer | 否 | 阶梯用量.分录行号 | 3 | 55 |  
| &nbsp;&nbsp;&nbsp;&nbsp;--qtyentrybatchstartqty | String | 是 | 阶梯用量.批量从（>=） | 3 | "1" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--qtyentrybatchendqty | String | 是 | 阶梯用量.批量至（<） | 3 | "10" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--qtyentryqtynumerator | String | 是 | 阶梯用量.用量：分子 | 3 | "1" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--qtyentryqtydenominator | String | 是 | 阶梯用量.用量：分母 | 3 | "1" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--qtyentryscraprate | String | 否 | 阶梯用量.变动损耗率% | 3 | "99.9" |  
| &nbsp;&nbsp;-setupentry | Entries | 否 | 安装位置 | 2 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;--seq | Integer | 否 | 安装位置.分录行号 | 3 | 5 |  
| &nbsp;&nbsp;&nbsp;&nbsp;--setupentrysetuplocation | String | 是 | 安装位置.安装位置 | 3 | "SMMPX" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--setupentryqty | Decimal | 否 | 安装位置.子项数量 | 3 | "941.71" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--setupentryremark | String | 否 | 安装位置.备注 | 3 | "B1BgW" |  
| &nbsp;&nbsp;-tagnumentry | Entries | 否 | 位号具体值 | 2 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;--id | Long | 否 | 位号具体值.id | 3 | "667213623866741760" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--seq | Integer | 否 | 位号具体值.分录行号 | 3 | 50 |  
| &nbsp;&nbsp;&nbsp;&nbsp;--tagnumentrytagnum | String | 否 | 位号具体值.位号 | 3 | "scRnl" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--tagnumentrylineno | Integer | 否 | 位号具体值.行号 | 3 | 30 |  
| &nbsp;&nbsp;&nbsp;&nbsp;--tagnumentrymaterial_id | Long | 否 | 子项编码.id | 3 | "5649769620238266368" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--tagnumentrymaterial_number | String | 否 | 子项编码.编码 | 3 | "GMCms" |  
| &nbsp;&nbsp;&nbsp;&nbsp;--tagnumentrymaterial_name | String | 否 | 子项编码.名称 | 3 | "VOb4j" |  
| saleorderentity | Entries | 否 | 销售订单 | 1 | [{},{}] |  
| &nbsp;&nbsp;-id | Long | 否 | 销售订单.id | 2 | "0" |  
## 返回参数  
| 参数名称    | 参数类型    | 说明  | 层级  | 示例  |   
| :----  |  :----  |  :----  |  :----  |  :----  |  
| data | Object | 结果数据 | 1 | {} |  
| &nbsp;&nbsp;-result | Array<Map> | 返回结果详细信息 | 2 | "[]" |  
| &nbsp;&nbsp;-failCount | String | 操作失败数量 | 2 | "2" |  
| &nbsp;&nbsp;-successCount | String | 操作成功数量 | 2 | "1" |  
| errorCode | String | 错误码 | 1 | 成功时为0，失败时会返回错误码如400 |  
| message | String | 接口调用错误信息 | 1 | 成功时为空，失败时会返回错误信息如“操作失败” |  
| status | Boolean | 接口访问是否成功 | 1 | true/false |  
## 请求结构示例  
```json  
{
	"data":[
		{
			"number":"BOM-1123-001538",
			"createorg_number":"tenant_shr_dev",
			"type_number":"MFGBOM",
			"bomuse":",A,B,C,D,",
			"iscoproduct":true,
			"material_number":"huajuan-11210",
			"auxproperty":"-",
			"unitid_number":"UM-611",
			"baseunitid_number":"UM-611",
			"qty":"540",
			"baseqty":"540",
			"yieldrate":"96.8",
			"copentry":[
				{
					"copentrytype":"10720",
					"seq":1,
					"copentrymaterial_number":"huajuan-2401030201",
					"copentryversion_number":"",
					"copentryauxproperty":"-",
					"copentryprodunit_number":"double",
					"copentryunit_number":"pcs",
					"copentryprodqty":"25",
					"copentryqty":"50",
					"copentryvaliddate":"2024-03-08 14:27:20",
					"copentryinvaliddate":"2999-12-31 23:59:59",
					"copentryremark":"联副产品第一行分录"
				}
			],
			"entry":[
				{
					"entrytype":"A",
					"entrymaterial_number":"huajuan-11211",
					"entryversion_number":"",
					"entryauxproperty":"-",
					"entrymaterialattr":"10030",
					"entrychildtype":"1",
					"entryprovideorg_number":"tenant_shr_dev",
					"entrybomid_number":"",
					"entryqtytype":"A",
					"childunitid_number":"double",
					"childnumerator":"1",
					"childdenominator":"1",
					"entryscraprate":"10",
					"entryownertype":"bos_org",
					"entryowner_number":null,
					"entrysupplyorg_number":null,
					"entrywarehouse_number":null,
					"entrylocation_number":null,
					"entryissuemode":"11010",
					"entryisstockalloc":false,
					"entryoutorg_number":null,
					"entryoutwarehouse_number":null,
					"entryoutlocation_number":null,
					"entryisbackflush":"A",
					"entryvaliddate":"2024-03-08 14:14:16",
					"entryinvaliddate":"2999-12-31 23:59:59",
					"entryiskey":false,
					"entryisjumplevel":false,
					"entryleadtime":31,
					"replacegroup":0,
					"entryisreplace":false,
					"entryisreplaceplanmm":false,
					"reppriority":1,
					"entryreplacemode":"A",
					"entryreplacestrategy":"1001",
					"entryreplaceplan_id":"0",
					"replaceplanentryid":"0",
					"entrytagnum":"e1,e2,e3,e4,e5",
					"entrytagnum_tag":"e1,e2,e3,e4,e5",
					"pid":"0",
					"id":"1904437142588405760",
					"qtyentry":[
						{
							"seq":55,
							"qtyentrybatchstartqty":"1",
							"qtyentrybatchendqty":"10",
							"qtyentryqtynumerator":"1",
							"qtyentryqtydenominator":"1",
							"qtyentryscraprate":"99.9"
						}
					],
					"setupentry":[
						{
							"seq":5,
							"setupentrysetuplocation":"SMMPX",
							"setupentryqty":"941.71",
							"setupentryremark":"B1BgW"
						}
					],
					"tagnumentry":[
						{
							"id":"667213623866741760",
							"seq":50,
							"tagnumentrytagnum":"scRnl",
							"tagnumentrylineno":30,
							"tagnumentrymaterial_id":"5649769620238266368",
							"tagnumentrymaterial_number":"GMCms",
							"tagnumentrymaterial_name":"VOb4j"
						}
					]
				}
			],
			"saleorderentity":[
				{
					"id":"0"
				}
			]
		}
	]
}  
```  
## 返回结构示例  
```json  
{
	"data":{
		"failCount":"0",
		"result":[],
		"successCount":"0"
	},
	"errorCode":"",
	"message":null,
	"status":true
}  
```  
## 错误码  
| 错误码   | 错误信息 |   
| :----  |  :----  |
