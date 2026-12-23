## 接口基本信息
用途说明：  
请求方式：POST  
请求URL：/v2/fmm/pdm_mftbom/batchDelete  
创建者：administrator  
## 请求头参数  
| 参数名称    | 参数值  | 说明  |   
| :----  |  :----  |  :----  |  
| Content-Type | application/json | 内容格式 |  
| accesstoken | 获取的accesstoken值 | Token认证方式的请求令牌，其它访问策略请查看认证鉴权指南了解。 |  
| Idempotency-Key | 唯一的requestId | 非必传参数，防止接口被重复调用 |  
| x-acgw-identity | 获取的“x-acgw-identity”值 | 调用API的身份标识，第三方应用启用后自动颁发 |  
## 请求体参数  
| 参数名称    | 参数类型    | 必填  | 说明  | 层级  | 示例  |   
| :----  |  :----  |  :----  |  :----  |  :----  |  :----  |  
| id | Array<Long> | 是 | id数组 | 1 | ["1823106793724188631","1823106793724188632"] |  
## 返回参数  
| 参数名称    | 参数类型    | 说明  | 层级  | 示例  |   
| :----  |  :----  |  :----  |  :----  |  :----  |  
| data | Object | 结果数据 | 1 | {} |  
| &nbsp;&nbsp;-filter | String | 过滤条件 | 2 | 操作执行的过滤条件，如：billno in ('CGSQ-220228-000258','CGSQ-220228-000259') |  
| &nbsp;&nbsp;-result | Array<Map> | 返回结果详细信息 | 2 | "[]" |  
| &nbsp;&nbsp;-failCount | String | 操作失败数量 | 2 | "2" |  
| &nbsp;&nbsp;-successCount | String | 操作成功数量 | 2 | "1" |  
| &nbsp;&nbsp;-totalCount | String | 总数 | 2 | "3" |  
| errorCode | String | 错误码 | 1 | 成功时为0，失败时会返回错误码如400 |  
| message | String | 接口调用错误信息 | 1 | 成功时为空，失败时会返回错误信息如“操作失败” |  
| status | Boolean | 接口访问是否成功 | 1 | true/false |  
## 请求结构示例  
```json  
{
	"data":{
		"id":[
			"1823106793724188631",
			"1823106793724188632"
		]
	}
}  
```  
## 返回结构示例  
```json  
{
	"data":{
		"failCount":"0",
		"filter":null,
		"result":[],
		"successCount":"0",
		"totalCount":"0"
	},
	"errorCode":"",
	"message":null,
	"status":true
}  
```  
## 错误码  
| 错误码   | 错误信息 |   
| :----  |  :----  |
