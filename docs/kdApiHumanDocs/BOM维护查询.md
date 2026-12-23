## 接口基本信息
用途说明：  
请求方式：POST  
请求URL：/v2/fmm/pdm_mftbom/bomQuery  
创建者：administrator  
## 请求头参数  
| 参数名称    | 参数值  | 说明  |   
| :----  |  :----  |  :----  |  
| Content-Type | application/json | 内容格式 |  
| accesstoken | 获取的accesstoken值 | Token认证方式的请求令牌，其它访问策略请查看【认证鉴权指南】了解 |  
| Idempotency-Key | 唯一的requestId | 非必传参数，防止接口被重复调用 |  
| x-acgw-identity | 获取的x-acgw-identity值 | 调用API的身份标识，第三方应用启用后自动颁发 |  
## 请求体参数  
| 参数名称    | 参数类型    | 必填  | 说明  | 层级  | 示例  |   
| :----  |  :----  |  :----  |  :----  |  :----  |  :----  |  
| id | Array<Long> | 否 | id | 1 | ["6793793324929351680","2959409914709820416"] |  
| numbers | Array<String> | 否 | BOM编码 | 1 | ["BOM-1123-001538","BOM-1123-001539"] |  
| createorg_number | Array<String> | 否 | 创建组织.编码 | 1 | ["yQ5MY","MQDWr"] |  
| status | Array<String> | 否 | 数据状态 [A:暂存, B:已提交, C:已审核] | 1 | ["A","B"] |  
| enable | Array<String> | 否 | 使用状态 [0:禁用, 1:可用] | 1 | ["0","1"] |  
| material_masterid_number | Array<String> | 否 | 产品编码.物料编码.编码 | 1 | ["4YyBQ","PTrKC"] |  
| start_createtime | DateTime | 否 | 过滤创建日期起始日期 | 1 | "2024-05-13 10:19:26" |  
| end_createtime | DateTime | 否 | 过滤创建日期截止日期 | 1 | "2024-05-13 10:19:53" |  
| start_modifytime | DateTime | 否 | 过滤修改日期起始日期 | 1 | "2024-05-13 10:19:55" |  
| end_modifytime | DateTime | 否 | 过滤修改日期截止日期 | 1 | "2024-05-13 10:19:58" |  
| start_auditdate | DateTime | 否 | 过滤审核日期起始日期 | 1 | "2024-05-13 10:20:00" |  
| end_auditdate | DateTime | 否 | 过滤审核日期截止日期 | 1 | "2024-05-13 10:20:02" |  
| pageSize | Integer | 是 | 分页参数，分页数量 | 0 | 10 |  
| pageNo | Integer | 否 | 分页参数，查询页码 | 0 | 1 |  
## 返回参数  
| 参数名称    | 参数类型    | 说明  | 层级  | 示例  |   
| :----  |  :----  |  :----  |  :----  |  :----  |  
| data | Object | 结果数据 | 1 | {} |  
| &nbsp;&nbsp;-filter | String | 过滤条件 | 2 | "操作执行的过滤条件，如：billno in ('CGSQ-220228-000258','CGSQ-220228-000259')" |  
| &nbsp;&nbsp;-lastPage | Boolean | 是否最后一页 | 2 | "true/false" |  
| &nbsp;&nbsp;-pageNo | Integer | 分页参数，查询页码 | 2 | 1 |  
| &nbsp;&nbsp;-pageSize | Integer | 分页参数，分页数量 | 2 | 10 |  
| &nbsp;&nbsp;-rows | Array | 结果数据列表 | 2 | [] |  
| &nbsp;&nbsp;&nbsp;--number | String | BOM编码 | 3 | "BOM-00090149" |  
| &nbsp;&nbsp;&nbsp;--entry | Entries | 组件明细 | 3 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;---seq | Integer | 组件明细.分录行号 | 4 | 33 |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrytype | String | 组件明细.组件类型 [A:库存] | 4 | "A" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryqtytype | String | 组件明细.用量类型 [A:变动, B:固定, C:阶梯] | 4 | "A" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryqtynumerator | Decimal | 组件明细.用量：分子 | 4 | "693.39" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryqtydenominator | Decimal | 组件明细.用量：分母 | 4 | "694.42" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryvaliddate | DateTime | 组件明细.生效时间 | 4 | "2022-08-12 16:30:27" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryinvaliddate | DateTime | 组件明细.失效时间 | 4 | "2022-08-12 16:30:27" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoperationnumber | String | 组件明细.工序号 | 4 | "TbZuu" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryprocessseq | String | 组件明细.序列号 | 4 | "ZEPv1" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterial_number | String | 组件明细.组件编码 | 4 | "FJFZw" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---childnumerator | Decimal | 子项信息.用量：分子 | 4 | "46.40" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---childdenominator | Decimal | 子项信息.用量：分母 | 4 | "455.04" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryfixscrap | Decimal | 子项信息.固定损耗 | 4 | "756.61" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryscraprate | Decimal | 子项信息.变动损耗率 | 4 | "513.63" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryunit_id | Long | 基本单位.id | 4 | "3783896404255735808" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryunit_number | String | 基本单位.编码 | 4 | "2BqLe" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryunit_name | String | 基本单位.名称 | 4 | "nU4vD" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---childunitid_id | Long | 子项单位.id | 4 | "7462858259672709120" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---childunitid_number | String | 子项单位.编码 | 4 | "EIpjP" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---childunitid_name | String | 子项单位.名称 | 4 | "nn2dJ" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterial_id | Long | 子项编码.id | 4 | "5731941888644503552" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterial_name | String | 子项编码.名称 | 4 | "zqz3R" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---id | Long | 子项信息.id | 4 | "7352172681232274432" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryqty | Decimal | 子项信息.数量 | 4 | "932.96" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryauxproperty | Flex | 子项信息.辅助属性 | 4 | - |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryisreplace | Boolean | 子项信息.替代件 | 4 | false |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryisreplaceplanmm | Boolean | 子项信息.替代主料 | 4 | false |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryisjumplevel | Boolean | 子项信息.跳层 | 4 | false |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryremark | String | 子项信息.备注 | 4 | "LUCnI" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecnno | String | 子项信息.工程变更单编码 | 4 | "zJLFj" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterialattr | String | 子项信息.物料属性 [10030:自制, 10040:外购, 10050:委外, 10020:虚拟] | 4 | "10030" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryownertype | String | 子项信息.货主类型 [bos_org:业务组织, bd_supplier:供应商, bd_customer:客户] | 4 | "bos_org" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryissuemode | String | 子项信息.领送料方式 [11010:生产领料, 11030:看板, 11050:直送, 11040:不领料] | 4 | "11010" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryiskey | Boolean | 子项信息.关键件 | 4 | false |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryisstockalloc | Boolean | 子项信息.备料调拨 | 4 | false |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryleadtime | Integer | 子项信息.提前期偏置时间(天) | 4 | 85 |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrytimeunit | String | 子项信息.时间单位 [D:天, H:时, M:分, S:秒] | 4 | "D" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrysupplytype | String | 子项信息.供应类型 [10910:本库存组织领料, 10920:跨库存组织调拨, 10930:跨库存组织领料, 10940:跨库存组织直送] | 4 | "10910" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrysupplymode | String | 子项信息.供应方式 [A:供应商提供, B:客户提供] | 4 | "A" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecnverion | String | 子项信息.ECN版本 | 4 | "GMSNr" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecnvaliddate | DateTime | 子项信息.ECN生效时间 | 4 | "2023-05-26 09:20:06" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryisbulkmaterial | Boolean | 子项信息.散装物料 | 4 | false |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryisbackflush | String | 子项信息.倒冲 [A:不倒冲, B:始终倒冲, C:工作中心决定是否倒冲] | 4 | "A" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrynumber | String | 子项信息.分录子项编码 | 4 | "3miQS" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecnid | String | 子项信息.工程变更单ID | 4 | "q5T9V" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---reppriority | Integer | 子项信息.优先级 | 4 | 26 |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryversion_id | Long | 版本号.id | 4 | "590556865911292928" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryversion_number | String | 版本号.编码 | 4 | "occnx" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryversion_name | String | 版本号.BOM版本 | 4 | "TbVQX" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryconfiguredcode_id | Long | 配置号.id | 4 | "8288168660521031680" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryconfiguredcode_number | String | 配置号.配置号 | 4 | "YyLxk" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryreplaceplan_id | Long | 替代方案.id | 4 | "1101889973538544640" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryreplaceplan_number | String | 替代方案.替代编码 | 4 | "XAiGn" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryreplaceplan_name | String | 替代方案.描述 | 4 | "AUpHI" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryowner_id | Long | 货主.id | 4 | "4697240946375931904" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryowner_number | String | 货主.编码 | 4 | "JuFFl" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryowner_name | String | 货主.名称 | 4 | "FKwRP" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutorg_id | Long | 调出库存组织.id | 4 | "3057595320837224448" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutorg_number | String | 调出库存组织.编码 | 4 | "og7hB" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutorg_name | String | 调出库存组织.名称 | 4 | "IzjBR" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutwarehouse_id | Long | 调出仓库.id | 4 | "538762762460181504" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutwarehouse_number | String | 调出仓库.编码 | 4 | "Ldbx7" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutwarehouse_name | String | 调出仓库.名称 | 4 | "wDTY0" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrysupplyorg_id | Long | 发料组织.id | 4 | "4121521947948366848" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrysupplyorg_number | String | 发料组织.编码 | 4 | "9WxTv" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrysupplyorg_name | String | 发料组织.名称 | 4 | "P5LpT" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrywarehouse_id | Long | 默认发料仓库.id | 4 | "1474435380393568256" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrywarehouse_number | String | 默认发料仓库.编码 | 4 | "MPegR" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrywarehouse_name | String | 默认发料仓库.名称 | 4 | "pbhBk" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrylocation_id | Long | 默认发料仓位.id | 4 | "2807267849094024192" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrylocation_number | String | 默认发料仓位.编码 | 4 | "tYbuJ" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrylocation_name | String | 默认发料仓位.名称 | 4 | "JUYU7" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecn_id | Long | 组件ECN版本.id | 4 | "2200031371956635648" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecn_number | String | 组件ECN版本.ECN版本 | 4 | "xex2I" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecn_masterid | Long | 组件ECN版本.主数据内码 | 4 | "548662982412496896" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecn_validdate | DateTime | 组件ECN版本.生效日期 | 4 | "2023-05-26 09:22:03" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryecn_invaliddate | DateTime | 组件ECN版本.失效日期 | 4 | "2023-05-26 09:22:03" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterialid_id | Long | 子物料.id | 4 | "7450873365964300288" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterialid_number | String | 子物料.编码 | 4 | "Z7tvr" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrymaterialid_name | String | 子物料.名称 | 4 | "mlhop" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutlocation_id | Long | 调出仓位.id | 4 | "7047882027479488512" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutlocation_number | String | 调出仓位.编码 | 4 | "6htgU" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryoutlocation_name | String | 调出仓位.名称 | 4 | "8LXS2" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryprovideorg_id | Long | 供应组织.id | 4 | "2938874941448934400" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryprovideorg_number | String | 供应组织.编码 | 4 | "zi3TV" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entryprovideorg_name | String | 供应组织.名称 | 4 | "HXuso" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrytagnum | String | 子项信息.位号 | 4 | "DEa3a" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---entrytagnum_tag | String | 子项信息.位号_详情 | 4 | "3y8iY" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---pid | Long | 子项信息.pid | 4 | "8757494227717313536" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---tagnumentry | Entries | 位号具体值 | 4 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----id | Long | 位号具体值.id | 5 | "6712989288709218304" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----seq | Integer | 位号具体值.分录行号 | 5 | 65 |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----tagnumentrytagnum | String | 位号具体值.位号 | 5 | "5uKsY" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----tagnumentrylineno | Integer | 位号具体值.行号 | 5 | 42 |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----tagnumentrymaterial_id | Long | 子项编码.id | 5 | "5822984573891402752" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----tagnumentrymaterial_masterid_number | String | 物料编码.编码 | 5 | "M21wI" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----tagnumentrymaterial_masterid_name | String | 物料编码.名称 | 5 | "fT34f" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---qtyentry | Entries | 阶梯用量 | 4 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----id | Long | 阶梯用量.id | 5 | "1786335284778748928" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----seq | Integer | 阶梯用量.分录行号 | 5 | 76 |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----qtyentrybatchstartqty | Decimal | 阶梯用量.批量从（>=） | 5 | "598.37" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----qtyentrybatchendqty | Decimal | 阶梯用量.批量至（<） | 5 | "254.66" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----qtyentryqtynumerator | Decimal | 阶梯用量.用量：分子 | 5 | "906.27" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----qtyentryqtydenominator | Decimal | 阶梯用量.用量：分母 | 5 | "165.15" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----qtyentryscraprate | Decimal | 阶梯用量.变动损耗率% | 5 | "400.20" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----qtyentrykey | String | 阶梯用量.备注 | 5 | "QNf4P" |  
| &nbsp;&nbsp;&nbsp;&nbsp;---setupentry | Entries | 安装位置 | 4 | [{},{}] |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----id | Long | 安装位置.id | 5 | "1329024664362832896" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----seq | Integer | 安装位置.分录行号 | 5 | 77 |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----setupentrysetuplocation | String | 安装位置.安装位置 | 5 | "JToVO" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----setupentrykey | String | 安装位置.关键字 | 5 | "Yqnvr" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----setupentryremark | String | 安装位置.备注 | 5 | "TQPYz" |  
| &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;----setupentryqty | Decimal | 安装位置.子项数量 | 5 | "186.76" |  
| &nbsp;&nbsp;&nbsp;--type_number | String | BOM类型.编码 | 3 | "aDxWs" |  
| &nbsp;&nbsp;&nbsp;--material_number | String | 产品编码.编码 | 3 | "OqWUw" |  
| &nbsp;&nbsp;&nbsp;--bomuse | String | BOM用途 [A:自制, B:委外, C:报价, D:组装] | 3 | "000" |  
| &nbsp;&nbsp;&nbsp;--unitid_id | Long | 生产单位.id | 3 | "2204556022874387456" |  
| &nbsp;&nbsp;&nbsp;--unitid_number | String | 生产单位.编码 | 3 | "MM8Aw" |  
| &nbsp;&nbsp;&nbsp;--unitid_name | String | 生产单位.名称 | 3 | "GIl9e" |  
| &nbsp;&nbsp;&nbsp;--baseunitid_id | Long | 基本单位.id | 3 | "364224676790622208" |  
| &nbsp;&nbsp;&nbsp;--baseunitid_number | String | 基本单位.编码 | 3 | "6rQT6" |  
| &nbsp;&nbsp;&nbsp;--baseunitid_name | String | 基本单位.名称 | 3 | "NXqeF" |  
| &nbsp;&nbsp;&nbsp;--material_id | Long | 产品编码.id | 3 | "8385607891724758016" |  
| &nbsp;&nbsp;&nbsp;--material_name | String | 产品编码.名称 | 3 | "WKn1J" |  
| &nbsp;&nbsp;&nbsp;--createorg_id | Long | 创建组织.id | 3 | "7895973707092520960" |  
| &nbsp;&nbsp;&nbsp;--createorg_number | String | 创建组织.编码 | 3 | "xVVIc" |  
| &nbsp;&nbsp;&nbsp;--creator_id | Long | 创建人.id | 3 | 65 |  
| &nbsp;&nbsp;&nbsp;--creator_number | String | 创建人.工号 | 3 | "bp8FV" |  
| &nbsp;&nbsp;&nbsp;--creator_name | String | 创建人.姓名 | 3 | "UtA1y" |  
| &nbsp;&nbsp;&nbsp;--modifier_id | Long | 修改人.id | 3 | 16 |  
| &nbsp;&nbsp;&nbsp;--modifier_number | String | 修改人.工号 | 3 | "zMWrQ" |  
| &nbsp;&nbsp;&nbsp;--modifier_name | String | 修改人.姓名 | 3 | "cmTCz" |  
| &nbsp;&nbsp;&nbsp;--group_id | Long | BOM分组.id | 3 | "3537318717831208960" |  
| &nbsp;&nbsp;&nbsp;--group_number | String | BOM分组.编码 | 3 | "W8Ste" |  
| &nbsp;&nbsp;&nbsp;--group_name | String | BOM分组.名称 | 3 | "aeTsj" |  
| &nbsp;&nbsp;&nbsp;--org_id | Long | 组织.id | 3 | "2558673079740406784" |  
| &nbsp;&nbsp;&nbsp;--org_number | String | 组织.编码 | 3 | "LZ9K9" |  
| &nbsp;&nbsp;&nbsp;--org_name | String | 组织.名称 | 3 | "nuf9w" |  
| &nbsp;&nbsp;&nbsp;--createorg_name | String | 创建组织.名称 | 3 | "277up" |  
| &nbsp;&nbsp;&nbsp;--useorg_id | Long | 业务组织.id | 3 | "4574843447207467008" |  
| &nbsp;&nbsp;&nbsp;--useorg_number | String | 业务组织.编码 | 3 | "yFH5D" |  
| &nbsp;&nbsp;&nbsp;--useorg_name | String | 业务组织.名称 | 3 | "gwFih" |  
| &nbsp;&nbsp;&nbsp;--version_id | Long | 版本号.id | 3 | "756513977861539840" |  
| &nbsp;&nbsp;&nbsp;--version_number | String | 版本号.编码 | 3 | "HwkQM" |  
| &nbsp;&nbsp;&nbsp;--version_name | String | 版本号.BOM版本 | 3 | "9MdIf" |  
| &nbsp;&nbsp;&nbsp;--type_id | Long | BOM类型.id | 3 | "1933302633646325760" |  
| &nbsp;&nbsp;&nbsp;--type_name | String | BOM类型.名称 | 3 | "7a5Mv" |  
| &nbsp;&nbsp;&nbsp;--configuredcode_id | Long | 配置号.id | 3 | "5665151161694406656" |  
| &nbsp;&nbsp;&nbsp;--configuredcode_number | String | 配置号.配置号 | 3 | "tcZLa" |  
| &nbsp;&nbsp;&nbsp;--bomversionrule_id | Long | BOM版本规则.id | 3 | "5909402252572460032" |  
| &nbsp;&nbsp;&nbsp;--bomversionrule_number | String | BOM版本规则.规则编码 | 3 | "cnTYO" |  
| &nbsp;&nbsp;&nbsp;--bomversionrule_name | String | BOM版本规则.规则名称 | 3 | "8SVvD" |  
| &nbsp;&nbsp;&nbsp;--materialid_id | Long | 主物料.id | 3 | "5274930269230124032" |  
| &nbsp;&nbsp;&nbsp;--materialid_number | String | 主物料.编码 | 3 | "0ERDd" |  
| &nbsp;&nbsp;&nbsp;--materialid_name | String | 主物料.名称 | 3 | "RbTzO" |  
| &nbsp;&nbsp;&nbsp;--qty | Decimal | 生产单位数量 | 3 | "633.59" |  
| &nbsp;&nbsp;&nbsp;--baseqty | Decimal | 基本单位数量 | 3 | "82.89" |  
| &nbsp;&nbsp;&nbsp;--auditdate | DateTime | 审核日期 | 3 | "2023-05-26 09:18:07" |  
| &nbsp;&nbsp;&nbsp;--enabledate | DateTime | 启用日期 | 3 | "2023-05-26 09:18:07" |  
| &nbsp;&nbsp;&nbsp;--ecnversion | String | ECN版本 | 3 | "lHm0o" |  
| &nbsp;&nbsp;&nbsp;--modifytime | DateTime | 修改时间 | 3 | "2023-05-26 09:18:07" |  
| &nbsp;&nbsp;&nbsp;--createtime | DateTime | 创建时间 | 3 | "2023-05-26 09:18:07" |  
| &nbsp;&nbsp;&nbsp;--enable | String | 使用状态 [0:禁用, 1:可用] | 3 | "1" |  
| &nbsp;&nbsp;&nbsp;--id | Long | id | 3 | "3429413161371139072" |  
| &nbsp;&nbsp;&nbsp;--status | String | 数据状态 [A:暂存, B:已提交, C:已审核] | 3 | "A" |  
| &nbsp;&nbsp;&nbsp;--name | String | 名称 | 3 | "QP5pg" |  
| &nbsp;&nbsp;&nbsp;--ctrlstrategy | String | 控制策略 [5:全局共享, 2:自由分配, 7:私有] | 3 | "5" |  
| &nbsp;&nbsp;&nbsp;--yieldrate | Decimal | 成品率 | 3 | "128.20" |  
| &nbsp;&nbsp;&nbsp;--auxproperty | Flex | 辅助属性 | 3 | - |  
| &nbsp;&nbsp;-totalCount | String | 总数 | 2 | "-1" |  
| errorCode | String | 错误码 | 1 | "成功时为0，失败时会返回错误码如400" |  
| message | String | 接口调用错误信息 | 1 | "成功时为空，失败时会返回错误信息如“操作失败”" |  
| status | Boolean | 接口访问是否成功 | 1 | "true/false" |  
## 请求结构示例  
```json  
{
	"data":{
		"id":[
			"6793793324929351680",
			"2959409914709820416"
		],
		"numbers":[
			"BOM-1123-001538",
			"BOM-1123-001539"
		],
		"createorg_number":[
			"yQ5MY",
			"MQDWr"
		],
		"status":[
			"A",
			"B"
		],
		"enable":[
			"0",
			"1"
		],
		"material_masterid_number":[
			"4YyBQ",
			"PTrKC"
		],
		"start_createtime":"2024-05-13 10:19:26",
		"end_createtime":"2024-05-13 10:19:53",
		"start_modifytime":"2024-05-13 10:19:55",
		"end_modifytime":"2024-05-13 10:19:58",
		"start_auditdate":"2024-05-13 10:20:00",
		"end_auditdate":"2024-05-13 10:20:02"
	},
	"pageNo":1,
	"pageSize":10
}  
```  
## 返回结构示例  
```json  
{
	"data":{
		"filter":null,
		"lastPage":null,
		"pageNo":1,
		"pageSize":10,
		"rows":[
			{
				"number":"BOM-00090149",
				"entry":[
					{
						"seq":33,
						"entrytype":"A",
						"entryqtytype":"A",
						"entryqtynumerator":"693.39",
						"entryqtydenominator":"694.42",
						"entryvaliddate":"2022-08-12 16:30:27",
						"entryinvaliddate":"2022-08-12 16:30:27",
						"entryoperationnumber":"TbZuu",
						"entryprocessseq":"ZEPv1",
						"entrymaterial_number":"FJFZw",
						"childnumerator":"46.40",
						"childdenominator":"455.04",
						"entryfixscrap":"756.61",
						"entryscraprate":"513.63",
						"entryunit_id":"3783896404255735808",
						"entryunit_number":"2BqLe",
						"entryunit_name":"nU4vD",
						"childunitid_id":"7462858259672709120",
						"childunitid_number":"EIpjP",
						"childunitid_name":"nn2dJ",
						"entrymaterial_id":"5731941888644503552",
						"entrymaterial_name":"zqz3R",
						"id":"7352172681232274432",
						"entryqty":"932.96",
						"entryauxproperty":{
							"弹性域名称-辅助资料类型":{
								"number":"svwqL",
								"name":"EBbR0",
								"id":"6136442347300202496"
							},
							"弹性域名称-基础资料类型":{
								"number":"svwqL",
								"name":"EBbR0",
								"id":"6136442347300202496"
							},
							"弹性域名称-其他类型":"mfBBZ",
							"id":"3662351997286907904"
						},
						"entryisreplace":false,
						"entryisreplaceplanmm":false,
						"entryisjumplevel":false,
						"entryremark":"LUCnI",
						"entryecnno":"zJLFj",
						"entrymaterialattr":"10030",
						"entryownertype":"bos_org",
						"entryissuemode":"11010",
						"entryiskey":false,
						"entryisstockalloc":false,
						"entryleadtime":85,
						"entrytimeunit":"D",
						"entrysupplytype":"10910",
						"entrysupplymode":"A",
						"entryecnverion":"GMSNr",
						"entryecnvaliddate":"2023-05-26 09:20:06",
						"entryisbulkmaterial":false,
						"entryisbackflush":"A",
						"entrynumber":"3miQS",
						"entryecnid":"q5T9V",
						"reppriority":26,
						"entryversion_id":"590556865911292928",
						"entryversion_number":"occnx",
						"entryversion_name":"TbVQX",
						"entryconfiguredcode_id":"8288168660521031680",
						"entryconfiguredcode_number":"YyLxk",
						"entryreplaceplan_id":"1101889973538544640",
						"entryreplaceplan_number":"XAiGn",
						"entryreplaceplan_name":"AUpHI",
						"entryowner_id":"4697240946375931904",
						"entryowner_number":"JuFFl",
						"entryowner_name":"FKwRP",
						"entryoutorg_id":"3057595320837224448",
						"entryoutorg_number":"og7hB",
						"entryoutorg_name":"IzjBR",
						"entryoutwarehouse_id":"538762762460181504",
						"entryoutwarehouse_number":"Ldbx7",
						"entryoutwarehouse_name":"wDTY0",
						"entrysupplyorg_id":"4121521947948366848",
						"entrysupplyorg_number":"9WxTv",
						"entrysupplyorg_name":"P5LpT",
						"entrywarehouse_id":"1474435380393568256",
						"entrywarehouse_number":"MPegR",
						"entrywarehouse_name":"pbhBk",
						"entrylocation_id":"2807267849094024192",
						"entrylocation_number":"tYbuJ",
						"entrylocation_name":"JUYU7",
						"entryecn_id":"2200031371956635648",
						"entryecn_number":"xex2I",
						"entryecn_masterid":"548662982412496896",
						"entryecn_validdate":"2023-05-26 09:22:03",
						"entryecn_invaliddate":"2023-05-26 09:22:03",
						"entrymaterialid_id":"7450873365964300288",
						"entrymaterialid_number":"Z7tvr",
						"entrymaterialid_name":"mlhop",
						"entryoutlocation_id":"7047882027479488512",
						"entryoutlocation_number":"6htgU",
						"entryoutlocation_name":"8LXS2",
						"entryprovideorg_id":"2938874941448934400",
						"entryprovideorg_number":"zi3TV",
						"entryprovideorg_name":"HXuso",
						"entrytagnum":"DEa3a",
						"entrytagnum_tag":"3y8iY",
						"pid":"8757494227717313536",
						"tagnumentry":[
							{
								"id":"6712989288709218304",
								"seq":65,
								"tagnumentrytagnum":"5uKsY",
								"tagnumentrylineno":42,
								"tagnumentrymaterial_id":"5822984573891402752",
								"tagnumentrymaterial_masterid_number":"M21wI",
								"tagnumentrymaterial_masterid_name":"fT34f"
							}
						],
						"qtyentry":[
							{
								"id":"1786335284778748928",
								"seq":76,
								"qtyentrybatchstartqty":"598.37",
								"qtyentrybatchendqty":"254.66",
								"qtyentryqtynumerator":"906.27",
								"qtyentryqtydenominator":"165.15",
								"qtyentryscraprate":"400.20",
								"qtyentrykey":"QNf4P"
							}
						],
						"setupentry":[
							{
								"id":"1329024664362832896",
								"seq":77,
								"setupentrysetuplocation":"JToVO",
								"setupentrykey":"Yqnvr",
								"setupentryremark":"TQPYz",
								"setupentryqty":"186.76"
							}
						]
					}
				],
				"type_number":"aDxWs",
				"material_number":"OqWUw",
				"bomuse":"000",
				"unitid_id":"2204556022874387456",
				"unitid_number":"MM8Aw",
				"unitid_name":"GIl9e",
				"baseunitid_id":"364224676790622208",
				"baseunitid_number":"6rQT6",
				"baseunitid_name":"NXqeF",
				"material_id":"8385607891724758016",
				"material_name":"WKn1J",
				"createorg_id":"7895973707092520960",
				"createorg_number":"xVVIc",
				"creator_id":65,
				"creator_number":"bp8FV",
				"creator_name":"UtA1y",
				"modifier_id":16,
				"modifier_number":"zMWrQ",
				"modifier_name":"cmTCz",
				"group_id":"3537318717831208960",
				"group_number":"W8Ste",
				"group_name":"aeTsj",
				"org_id":"2558673079740406784",
				"org_number":"LZ9K9",
				"org_name":"nuf9w",
				"createorg_name":"277up",
				"useorg_id":"4574843447207467008",
				"useorg_number":"yFH5D",
				"useorg_name":"gwFih",
				"version_id":"756513977861539840",
				"version_number":"HwkQM",
				"version_name":"9MdIf",
				"type_id":"1933302633646325760",
				"type_name":"7a5Mv",
				"configuredcode_id":"5665151161694406656",
				"configuredcode_number":"tcZLa",
				"bomversionrule_id":"5909402252572460032",
				"bomversionrule_number":"cnTYO",
				"bomversionrule_name":"8SVvD",
				"materialid_id":"5274930269230124032",
				"materialid_number":"0ERDd",
				"materialid_name":"RbTzO",
				"qty":"633.59",
				"baseqty":"82.89",
				"auditdate":"2023-05-26 09:18:07",
				"enabledate":"2023-05-26 09:18:07",
				"ecnversion":"lHm0o",
				"modifytime":"2023-05-26 09:18:07",
				"createtime":"2023-05-26 09:18:07",
				"enable":"1",
				"id":"3429413161371139072",
				"status":"A",
				"name":"QP5pg",
				"ctrlstrategy":"5",
				"yieldrate":"128.20",
				"auxproperty":{
					"弹性域名称-辅助资料类型":{
						"number":"yBUd6",
						"name":"lME7C",
						"id":"8724709234714594304"
					},
					"弹性域名称-基础资料类型":{
						"number":"yBUd6",
						"name":"lME7C",
						"id":"8724709234714594304"
					},
					"弹性域名称-其他类型":"FpeMz",
					"id":"4207815965645235200"
				}
			}
		],
		"totalCount":-1
	},
	"errorCode":"",
	"message":"",
	"status":true
}  
```  
## 错误码  
| 错误码   | 错误信息 |   
| :----  |  :----  |
