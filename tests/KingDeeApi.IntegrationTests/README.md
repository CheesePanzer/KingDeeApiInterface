# KingDeeApi 接口联调程序

该项目使用 `WebApplication.CreateBuilder` 模拟 ASP.NET Core 应用注册并直接调用真实金蝶接口。它是可执行联调程序，不是 xUnit 测试项目。

## 配置

连接与认证配置保存在本地 `appsettings.Development.json`：

```json
{
  "KingDeeIntegration": {
    "Connection": {
      "Domain": "https://example.kingdee.com",
      "Identity": "identity",
      "AppId": "app-id",
      "AppSecret": "app-secret",
      "Username": "username",
      "AccountId": "account-id",
      "Language": "zh_CN"
    }
  }
}
```

该文件已被 `.gitignore` 排除。也可以改用环境变量：

```powershell
$env:KingDeeIntegration__Connection__Domain = "https://example.kingdee.com"
$env:KingDeeIntegration__Connection__Identity = "identity"
$env:KingDeeIntegration__Connection__AppId = "app-id"
$env:KingDeeIntegration__Connection__AppSecret = "app-secret"
$env:KingDeeIntegration__Connection__Username = "username"
$env:KingDeeIntegration__Connection__AccountId = "account-id"
```

测试数据单独保存在 `appsettings.IntegrationTests.json` 的 `KingDeeIntegration:MockMaterial` 节点，默认沿用 `docs/ErpApiTest.py`：

```text
创建组织：01
基本单位：pcs
物料类型：1
物料属性：10030
存货类别：CHJZFL01-SYS
领送料方式：11010
倒冲方式：A
生产单位：pcs
供货库存组织：01
子项单位：pcs
```

如环境中的基础资料编码不同，可使用 `KingDeeIntegration__MockMaterial__配置项` 环境变量覆盖，或创建不提交 Git 的 `appsettings.IntegrationTests.local.json`。

## 执行

```powershell
dotnet run --project tests/KingDeeApi.IntegrationTests/KingDeeApi.IntegrationTests.csproj
```

也可以在 Visual Studio 中将 `KingDeeApi.IntegrationTests` 设为启动项目后直接运行。

当前场景按顺序调用：

1. 物料和组织公共信息批量新增；
2. 更新批量新增物料时自动生成的物料生产信息。
3. 暂停并等待人工在金蝶中审核新物料；
4. 按 Enter 后，使用新物料作为产品、既有基础物料作为子项创建 BOM。
5. 新增客户并按客户编码查询确认；
6. 使用新物料和新客户创建销售订单。

BOM 模拟数据位于 `KingDeeIntegration:MockBom`。默认子项物料编码沿用旧 Python 测试中的 `04.06.03.0001`，发料组织为 `01`，默认发料仓库为 `CK-005`。运行前应确认目标环境中存在对应物料、单位、组织和仓库。

客户模拟数据位于 `KingDeeIntegration:MockCustomer`。新增客户只使用文档必填的名称、编码和创建组织。客户删除接口已在 `TestErpApi.DeleteCustomerAsync` 中提供，但默认流程不会删除已被销售订单引用的客户。

销售订单模拟数据位于 `KingDeeIntegration:MockSalesOrder`。默认流程使用刚创建的客户，因此不必填写 `CustomerNumber`；如果单独调用销售订单方法，可填写目标环境中已审核、可用的客户编码。当前真实环境要求销售部门 `010301`、销售员 `ID-001026`、汇率表 `ERT-01`，这些值已作为默认测试配置；如果目标环境编码不同需要覆盖。

每次运行会按 UTC 时间生成新的物料编码。程序会在真实环境创建数据，目前不会自动删除；连接或业务调用失败时进程退出码为 1。
