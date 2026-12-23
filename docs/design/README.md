# KingDeeApi 设计文档

## 1. 文档目的

本文描述 KingDeeApi 类库的总体设计，作为后续实现和评审的依据。类库用于通过金蝶 AIOpenAPI 访问金蝶 ERP，并支持：

- 通过依赖注入容器注册和使用客户端；
- 通过 `IHttpClientFactory` 管理 HTTP 客户端；
- 使用增强型 Token 认证；
- 自动获取、缓存并在到期前重新认证；
- 自动添加金蝶 API 所需的公共请求头；
- 以强类型方法逐步封装物料、订单等业务接口；
- 既可直接引用项目源码，也可作为 NuGet 包使用。

本文中的物料查询只用于说明通用请求结构和请求头设计，不代表首期必须实现该接口。具体业务接口应在取得完整、有效的官方接口文档后单独设计。

## 2. 设计原则

1. 面向接口使用：使用方依赖 `IKingDeeErpClient`，不依赖内部认证与 HTTP 实现。
2. 自动管理认证：业务调用方不直接获取、保存 Token，也不触发重新认证流程。
3. 安全保存凭据：不得在日志、异常和诊断信息中输出 `appSecret`、`access_token`、`refresh_token` 或 `id_token`。
4. 避免重复认证：进程内复用有效的 `access_token`，并对并发重新认证进行互斥控制。
5. 谨慎重试请求：不默认重放创建、修改、删除等非幂等业务请求。
6. 保持公共 API 稳定：认证 DTO、Token 缓存等协议细节保留在程序集内部。
7. 按官方协议实现：示例中未明确的 Header、错误码和幂等规则，在实现前应以目标金蝶环境的实际文档为准。

## 3. 使用方式

预期在应用启动时注册：

```csharp
services.AddKingDeeErp(options =>
{
    options.Domain = "https://example.kingdee.com";
    options.Identity = "x-acgw-identity-value";
    options.AppId = "app-id";
    options.AppSecret = "app-secret";
    options.Username = "zhangSan";
    options.AccountId = "account-id";
    options.Language = "zh_CN";
    options.TimestampTimeZone = KingDeeTimeZones.ChinaStandard;
});
```

增强型 Token 认证要求 `AppId`、`AppSecret`、`Username` 和 `AccountId`。`Language` 是可选属性，使用方不需要时可以省略：

```csharp
services.AddKingDeeErp(options =>
{
    options.Domain = "https://example.kingdee.com";
    options.Identity = "x-acgw-identity-value";
    options.AppId = "app-id";
    options.AppSecret = "app-secret";
    options.Username = "zhangSan";
    options.AccountId = "account-id";
});
```

业务服务中通过构造函数注入：

```csharp
public sealed class OrderService
{
    private readonly IKingDeeErpClient _client;

    public OrderService(IKingDeeErpClient client)
    {
        _client = client;
    }

    public Task CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        return _client.CreateNewOrderAsync(request, cancellationToken);
    }
}
```

以上代码仅表示目标调用形态。订单请求模型和方法签名需根据订单接口协议另行确定。

## 4. 总体架构

```text
业务应用
   |
   v
IKingDeeErpClient
   |
   v
KingDeeErpClient
   |
   v
KingDeeAuthenticationHandler
   |-- 获取或复用 access_token
   |-- 添加 x-acgw-identity
   |-- 添加 accesstoken
   |-- 按需添加 x-acgw-appid
   v
HttpClientFactory 管理的业务 HttpClient
   |
   v
金蝶 ERP API
```

认证请求必须使用不包含 `KingDeeAuthenticationHandler` 的独立客户端：

```text
认证 HttpClient
   |-- POST /kapi/oauth2/getToken
   `-- POST /kapi/oauth2/verifyToken

业务 HttpClient
   `-- 使用 KingDeeAuthenticationHandler 后调用业务 API
```

该隔离可防止认证 Handler 在获取 Token 时再次触发自身，形成递归调用。

## 5. 建议目录结构

```text
src/KingDeeApi/
|-- Authentication/
|   |-- IKingDeeTokenStore.cs
|   |-- InMemoryKingDeeTokenStore.cs
|   |-- KingDeeTokenManager.cs
|   |-- KingDeeAuthenticationHandler.cs
|   `-- KingDeeAccessToken.cs
|-- Clients/
|   |-- IKingDeeErpClient.cs
|   `-- KingDeeErpClient.cs
|-- Configuration/
|   |-- KingDeeErpOptions.cs
|-- KingDeeServiceCollectionExtensions.cs
|-- Exceptions/
|   |-- KingDeeApiException.cs
|   `-- KingDeeAuthenticationException.cs
|-- Models/
|   |-- Authentication/
|   `-- Common/
|-- Services/
`-- KingDeeApi.csproj
```

业务接口增多后，再按物料、订单、库存等领域增加客户端或模型目录。首期不为空的未来功能创建大量占位类型。

## 6. 配置设计

`KingDeeErpOptions` 完整包含认证协议所需配置：

| 配置项 | C# 类型 | 必填 | 协议字段或用途 |
| --- | --- | --- | --- |
| `Domain` | `string` | 是 | 金蝶服务根地址，不直接进入请求体 |
| `Identity` | `string` | 是 | 业务请求 Header `x-acgw-identity` |
| `AppId` | `string` | 是 | `client_id`；同时可用于 Header `x-acgw-appid` |
| `AppSecret` | `string` | 是 | `client_secret` |
| `Username` | `string` | 是 | `username`，第三方应用代理用户的用户名 |
| `AccountId` | `string` | 是 | `accountId`，数据中心 ID |
| `Language` | `string?` | 否 | `language` |
| `TimestampTimeZone` | `TimeZoneInfo` | 否 | 认证时间戳时区，默认东八区 |

`Language` 保持 `null` 时，请求序列化应省略该字段，由服务端使用系统默认语言。

`nonce` 和 `timestamp` 由类库在每次认证请求时生成：

- `nonce` 使用 `Guid.NewGuid().ToString("N")`，每次请求生成新值，满足服务端 10 分钟内不可重复的要求；
- `timestamp` 将当前 UTC 时间转换到 `TimestampTimeZone` 后生成，格式为 `yyyy-MM-dd HH:mm:ss`；
- 默认时区使用类库创建的固定 UTC+08:00 `TimeZoneInfo`，不依赖 Windows 或 Linux 的系统时区 ID；
- 使用方可传入其他 `TimeZoneInfo` 覆盖默认值；
- 运行环境时钟必须保持同步，服务端只接受当前时间前后 5 分钟内的时间戳。

`KingDeeErpOptions` 由 `AddKingDeeErp(Action<KingDeeErpOptions>)` 配置，需要保持为适合 Options 模式的可写配置类。认证请求、响应和缓存值则使用不可变 `record`，避免在认证流程中被意外修改。

当前类库目标框架为 `net10.0`，原生支持 `record`、`init` 和 `System.Text.Json`，不需要 `IsExternalInit` 等兼容定义或额外的 JSON 包引用。

Token 提前重新认证时间和 HTTP 超时属于类库内部策略，首期采用合理默认值，不放入基础注册示例。只有出现真实的定制需求时，再考虑将其开放为配置。

注册阶段应验证：

- `Domain` 是绝对 HTTP 或 HTTPS URI；
- `Domain` 只表示环境根地址，不得包含 `/kapi` 或具体接口路径；内部统一拼接 `/kapi/...`；
- `Identity`、`AppId`、`AppSecret`、`Username` 和 `AccountId` 不为空；
- `TimestampTimeZone` 不为 `null`；
- 可选字符串若已配置，则不能是空白字符串；
- 认证配置错误应尽量在应用启动阶段暴露，而不是首次业务调用时暴露。

生产环境中的 `AppSecret` 应来自环境变量、密钥服务或其他安全配置源，不应提交到源码仓库。

## 7. 增强型 Token 认证流程

### 7.1 获取 access_token

增强型认证通过一个请求直接取得 `access_token`：

```http
POST /kapi/oauth2/getToken
Content-Type: application/json
```

内部请求 DTO：

```csharp
internal sealed record GetTokenRequest(
    string ClientId,
    string ClientSecret,
    string Username,
    string AccountId,
    string? Language,
    string Nonce,
    string Timestamp);
```

JSON 属性名显式映射为 `client_id`、`client_secret`、`username`、`accountId`、`language`、`nonce` 和 `timestamp`。

金蝶字段命名不统一，同时存在 `client_id`、`accountId`、`taxrate_number` 等形式。全局 JSON 配置不设置 `PropertyNamingPolicy`，所有协议 DTO 均使用 `[JsonPropertyName("...")]` 显式声明字段名。例如：

```csharp
[JsonPropertyName("taxrate_number")]
public string? TaxRateNumber { get; init; }
```

`PropertyNameCaseInsensitive=true` 只能兼容字母大小写差异，不能把 `TaxRateNumber` 映射为 `taxrate_number`。

响应使用通用包络和专用数据模型：

```csharp
internal sealed record KingDeeResponse<TData>(
    TData? Data,
    string? ErrorCode,
    string? Message,
    bool Status);

internal sealed record GetTokenData(
    string? AccessToken,
    string? TokenType,
    string? RefreshToken,
    string? Scope,
    long? ExpiresIn,
    string? IdToken,
    long? IdTokenExpiresIn,
    string? Language);
```

`expires_in` 是从响应时刻起计算的剩余有效毫秒数。Manager 在收到响应时计算：

```text
ExpiresAt = 当前 UTC 时间 + expires_in
```

协议示例将 `expires_in` 表现为 JSON 字符串，而参数表声明为 Int。内部反序列化应兼容数字和数字字符串，但该兼容细节不暴露到公共 API。

截至 R202504.002（金蝶 AI 苍穹 V7.0.8），`refreshToken` 接口已经下架。即使 `getToken` 响应仍可能包含 `refresh_token`，类库也不保存、不使用它。Token 接近过期时重新调用 `getToken` 获取新的 `access_token`。

`id_token` 仅在第三方应用启用 JWT Token 后返回。当前类库使用 `access_token` 调用 OpenAPI，不保存或使用 `id_token`。

### 7.2 验证 access_token

验证接口：

```http
POST /kapi/oauth2/verifyToken
Content-Type: application/json
```

请求包含 `client_id`、固定值 `access_token` 的 `token_type_hint`、当前 Token、`accountId`、新生成的 `nonce` 和 `timestamp`。响应中的 `active` 表示 Token 是否有效，`expires_in` 表示剩余有效毫秒数。

`verifyToken` 调用频率限制为每分钟 30 次，因此不在每次业务请求前调用，也不参与默认临期处理。正常请求只根据 Store 中的 `ExpiresAt` 本地判断；Token 剩余时间不超过 5 分钟时，直接调用 `getToken` 获取新 Token。

验证接口保留为内部诊断能力，仅在服务端于本地过期时间之前拒绝 Token 等异常场景按需使用：

- `active=true` 时可用 `expires_in` 校正 `ExpiresAt`；
- `active=false` 或错误码为 `612` 时，下一次认证直接调用 `getToken`；
- 验证接口发生瞬时网络错误时，不把它误判为 Token 无效。

当前版本不实现或公开 `withdrawToken`，需要主动撤回能力时再单独扩展。

### 7.3 认证响应校验

认证接口成功不能只依据 HTTP 2xx，至少应检查：

1. HTTP 状态码表示成功；
2. 外层 `status` 为 `true`；
3. 外层 `errorCode` 为 `"0"`；
4. `data.access_token` 非空；
5. `data.expires_in` 是有效正数。

校验失败时抛出 `KingDeeAuthenticationException`，可携带错误码和脱敏后的错误描述，但不得携带密钥或任何 Token。当前涉及的已知错误码包括 `401`（应用编码或密钥错误）、`603`（请求参数错误）和 `612`（Token 验证失败或已过期）。

## 8. Token 缓存与无感重新认证

`IKingDeeTokenStore` 只负责 Token 的读取和新增或更新，是明确的数据访问层。默认的 `InMemoryKingDeeTokenStore` 注册为 Singleton，并在内存中保存 Token；使用方可以替换为 Redis 实现。

认证、有效期判断和无感重新认证由内部 `KingDeeTokenManager` 负责。Manager 组合认证客户端和 `IKingDeeTokenStore`，并负责并发互斥。Store 不判断过期、不调用认证接口，也不管理认证流程。

增强型认证当前没有可用的续期接口。本文中的“重新认证”指再次调用 `/kapi/oauth2/getToken` 获取新的 `access_token`，不是延长原 Token 的有效期。响应中的 `refresh_token` 和 `id_token` 不写入 Store。

### 8.1 Token 值

存储中的值使用不可变 `record`：

```csharp
public sealed record KingDeeAccessToken
{
    public KingDeeAccessToken(string value, DateTimeOffset expiresAt)
    {
        Value = value;
        ExpiresAt = expiresAt;
    }

    public string Value { get; }

    public DateTimeOffset ExpiresAt { get; }

    public override string ToString() =>
        $"{nameof(KingDeeAccessToken)} {{ ExpiresAt = {ExpiresAt:O} }}";
}
```

由于自定义 Store 需要读写该类型，`KingDeeAccessToken` 必须是公共 API。C# `record` 默认生成的 `ToString()` 会输出所有公共属性，因此该类型必须显式覆写 `ToString()` 并隐藏 `Value`；日志中仍不应直接记录该对象。

当前一次 `AddKingDeeErp` 注册只对应一套认证配置，因此 Store 接口不暴露缓存键。默认 Store 只需保存一个 `access_token`；Redis Store 也可以使用自身固定且不泄漏敏感信息的 Key。

### 8.2 Store 接口

Store 接口完整定义 Token 数据访问：

```csharp
public interface IKingDeeTokenStore
{
    ValueTask<KingDeeAccessToken?> GetTokenAsync(
        CancellationToken cancellationToken = default);

    ValueTask AddOrUpdateTokenAsync(
        KingDeeAccessToken token,
        CancellationToken cancellationToken = default);
}
```

`GetTokenAsync` 只读取当前值，返回 `null` 表示不存在；它不负责判断是否接近过期，也不主动调用认证接口。`AddOrUpdateTokenAsync` 同时用于首次保存、替换新 Token 以及将被服务端拒绝的 Token 标记为过期。有效期判断、重新认证和防止旧请求覆盖新 Token 由内部 `KingDeeTokenManager` 在锁内完成。

不提供删除方法。服务端提前拒绝 Token 时，Manager 在认证锁内重新读取 Store，并比较当前 Token 值：

1. 当前值已经不同，说明其他请求已更新，直接使用新值；
2. 当前值仍是被拒绝的 Token，先用相同 Token 值和已过期的 `ExpiresAt` 执行 `AddOrUpdateTokenAsync`；
3. 调用 `getToken` 成功后，再次执行 `AddOrUpdateTokenAsync` 覆盖为新 Token；
4. 如果 `getToken` 失败，Store 中保留的是已过期标记，后续请求不会把被拒绝的 Token 当作有效 Token 返回。

`AddOrUpdateTokenAsync` 是单值 Store 的 upsert，不等同于 `ConcurrentDictionary.AddOrUpdate`。默认内存实现使用 `Interlocked.Exchange` 即可；Redis 实现使用普通 `SET` 并设置与 `ExpiresAt` 对应的绝对过期时间。将 Token 标记为过期时，Redis 可能立即清除已到期的 Key，这在存储结果上等价于不存在，但不需要在公共接口中提供独立删除操作。

该接口特意不传入 `appId`、用户或缓存键，因为当前只有一套认证配置。若未来支持同一进程中的多套配置，再以新的需求扩展，不提前污染当前 API。

### 8.3 内部并发控制

默认 Store 作为 Singleton，直接维护一个 Token 字段：

```csharp
internal sealed class InMemoryKingDeeTokenStore : IKingDeeTokenStore
{
    private KingDeeAccessToken? _token;
}
```

单个引用的读取和替换不需要 `ConcurrentDictionary`。实现可以使用 `Volatile.Read` 和 `Interlocked.Exchange` 明确表达线程安全的读取和 upsert。`ConcurrentDictionary` 适用于多个 Key，而当前 Store 只有一个 Token，使用它没有收益。

内部 `KingDeeTokenManager` 注册为 Singleton，并维护一把异步认证锁：

```csharp
private readonly SemaphoreSlim _authenticationLock = new(1, 1);
```

Store 的线程安全只能保证单次读取或保存不会破坏状态，不能让“读取 Token、调用 `getToken`、保存 Token”这一跨 `await` 流程原子执行。多个请求仍可能同时发现 Token 临期并重复认证，因此该流程仍需要 `SemaphoreSlim`。

也可以使用 `Lazy<Task<KingDeeAccessToken>>` 实现 single-flight，但失败任务清理、提前失效和下一轮重新认证状态转换更复杂。当前设计使用 `SemaphoreSlim` 更直接。

锁对象随 Singleton Token Manager 在应用生命周期内稳定复用。项目按单实例部署，不需要分布式锁。

首次读取 Token 不加锁，获得锁后必须二次读取并判断。这是异步版本的双重检查，兼顾有效 Token 的快速路径和临期时的单次重新认证：

```csharp
public async ValueTask<KingDeeAccessToken> GetValidTokenAsync(
    CancellationToken cancellationToken = default)
{
    var token = await _tokenStore.GetTokenAsync(cancellationToken);
    if (IsUsable(token))
    {
        return token;
    }

    await _authenticationLock.WaitAsync(cancellationToken);
    try
    {
        token = await _tokenStore.GetTokenAsync(cancellationToken);
        if (IsUsable(token))
        {
            return token;
        }

        var newToken = await AuthenticateAsync(cancellationToken);
        await _tokenStore.AddOrUpdateTokenAsync(
            newToken,
            cancellationToken);
        return newToken;
    }
    finally
    {
        _authenticationLock.Release();
    }
}
```

两个请求同时发现 Token 过期时，时序如下：

```text
请求 A：首次检查临期 -> 获得锁 -> 重新认证 -> 保存 Token -> 释放锁
请求 B：首次检查临期 -> 等待锁 -> 获得锁 -> 二次读取到新 Token -> 直接返回
```

因此不会发生两次串行重新认证。若遗漏锁内二次检查，请求 B 确实会在 A 完成后再次认证；这是实现时必须覆盖的并发测试。

不在首次判断前直接加锁，原因是绝大多数请求使用的 Token 都有效。若所有请求都先等待 `SemaphoreSlim`，所有业务请求会被无意义地串行经过锁，增加竞争和延迟。双重检查只让 Token 缺失或接近过期的请求进入锁。

该保证成立还依赖以下 DI 约束：

- `KingDeeTokenManager` 必须注册为 Singleton；
- 所有业务 Typed Client 和 `KingDeeAuthenticationHandler` 必须引用同一个 Singleton Manager；
- 不得在 Handler、业务 Client 或请求作用域中自行创建 Manager；
- `_authenticationLock` 必须是 Manager 的实例字段，不能在方法内临时创建；
- 锁必须覆盖二次读取、`getToken` 和 Store 写入的完整过程；
- 必须在 `finally` 中释放锁，认证异常和请求取消不能造成永久锁定。

### 8.4 无感重新认证流程

基础流程如下：

```text
业务请求到达
   |
   v
通过 Store.GetTokenAsync 读取 access_token
   |
   v
是否存在未接近过期的 Token？ -- 是 --> 直接使用
   |
   否
   v
等待 TokenManager._authenticationLock
   |
   v
再次从 Store 读取 Token -- 未临期 --> 使用其他请求已更新的 Token
   |
   否
   v
Token 剩余时间不超过 5 分钟 -> getToken -> Store.AddOrUpdateTokenAsync
```

实现要求：

- Store 是 `access_token` 状态的唯一持有者，Token Manager 不再保存另一份 Token；
- 获取认证锁后必须再次检查 Token，避免等待中的请求重复认证；
- `access_token` 剩余时间不超过 5 分钟时直接调用 `getToken`，不先调用 `verifyToken`；
- 不使用响应中的 `refresh_token`，因为对应刷新接口已下架；
- 重新认证失败时不得覆盖仍可能可用的旧 `access_token`；
- 内部锁等待和认证请求均应接受 `CancellationToken`；
- 不使用后台定时任务，请求前按需重新认证，避免无业务流量时持续登录。

正常业务请求根据 `access_token.ExpiresAt` 本地判断，不在每次请求前调用 `verifyToken`。

如果服务器在本地过期时间之前拒绝 `access_token`，Token Manager 应进入认证锁并再次读取 Store。只有当前值仍与被拒绝的 Token 相同时，才将其 upsert 为已过期状态；可按需调用 `verifyToken` 诊断，然后调用 `getToken` 覆盖为新 Token。查询类请求可在明确识别为认证失效后重新认证并重试一次；创建、修改和删除请求默认不自动重放，防止服务端已处理请求但客户端误判后造成重复业务数据。

### 8.5 默认注册与自定义实现

类库使用 `TryAddSingleton` 注册默认内存 Store。使用方需要 Redis 持久化时，只需替换 Token Store：

```csharp
services.AddSingleton<IKingDeeTokenStore, RedisKingDeeTokenStore>();

services.AddKingDeeErp(options =>
{
    // 认证配置
});
```

建议提供专用 Builder，避免依赖 DI 容器“最后注册生效”的隐式行为：

```csharp
services
    .AddKingDeeErp(options =>
    {
        // 认证配置
    })
    .UseTokenStore<RedisKingDeeTokenStore>();
```

自定义 Store 由使用方项目实现，类库本身不强制依赖某个 Redis 客户端包。自定义实现只负责 `access_token` 的读取和 upsert；有效期判断、重新认证和并发控制继续由类库内部 Token Manager 完成。Redis 条目的绝对过期时间应与 `ExpiresAt` 一致。由于当前是单实例部署，Redis 主要用于进程重启后复用未过期 Token；若没有该需求，默认内存 Store 即可。

### 8.6 Redis 与二级缓存

当前为单实例、单 Token 场景。如果选择 Redis Store，首期只访问 Redis，不在 `KingDeeTokenManager` 中增加一级内存缓存：

- Token 每次业务请求只读取一次，数据量极小；
- 二级缓存会产生两份 Token 状态，需要处理本地过期、Redis 更新和主动失效的一致性；
- Manager 自行缓存会破坏“Store 是 Token 状态唯一持有者”的职责边界；
- Token 有效期为 2 小时且可以自动重新认证，单实例通常直接使用内存 Store 即可。

推荐默认使用内存 Store。只有确实需要应用重启后复用尚未过期的 Token 时才使用 Redis Store，并直接读取 Redis。若未来监控证明 Redis 访问存在实际性能问题，二级缓存也应封装在自定义 Store 内部，由 Store 管理 L1 与 Redis 的一致性，不能在 Token Manager 中维护另一份缓存。

## 9. HttpClient 与 DI 生命周期

建议注册关系：

| 服务 | 建议生命周期 | 说明 |
| --- | --- | --- |
| `IKingDeeErpClient` | Typed Client | 对外业务客户端 |
| 认证 Named HttpClient | HttpClientFactory | 由 Token Manager 调用认证接口，不挂认证 Handler |
| `IKingDeeTokenStore` | Singleton | 读取及 upsert `access_token`；默认使用内存实现 |
| `KingDeeTokenManager` | Singleton | 判断有效期、编排重新认证和失效，并管理异步认证锁 |
| `KingDeeAuthenticationHandler` | Transient | 为业务请求附加公共认证头 |
| `KingDeeErpOptions` | Options | 保存注册阶段提供的配置 |

所有 HTTP 连接均由 `IHttpClientFactory` 管理。业务代码和认证代码均不得自行创建长期使用的裸 `HttpClient`。

`KingDeeTokenManager` 若持有认证客户端，不应直接在 Singleton 中捕获生命周期更短的 Typed Client。实现时可让 Manager 使用 `IHttpClientFactory` 创建命名客户端，或调整服务边界以确保依赖生命周期正确。自定义 Store 也应满足 Singleton 使用方式，不得依赖 Scoped 服务。

## 10. 公共请求头设计

根据认证资料和接口示例，底层请求需要支持以下 Header。示例只说明客户端应具备设置这些 Header 的能力，不据此推断所有业务接口具有完全相同的要求：

| Header | 必填性 | 来源 | 处理方式 |
| --- | --- | --- | --- |
| `Content-Type` | JSON 请求必填 | 固定值 | 请求内容设置为 `application/json` |
| `accesstoken` | 必填 | TokenManager | Handler 自动添加 |
| `x-acgw-identity` | 必填公共参数 | `Identity` 配置 | Handler 自动添加 |
| `x-acgw-appid` | 接口示例中非必填 | `AppId` 配置 | 由具体业务请求按需添加 |
| `Idempotency-Key` | 非必填 | 单次请求上下文 | 由业务方法按需要添加，不设为客户端默认头 |

### 10.1 Header 约束

- 当前资料明确使用 `accesstoken`，因此设计不使用 `Authorization: Bearer`。
- `x-acgw-identity` 是开放平台颁发的应用身份标识，与 `appId` 不是同一配置项。认证指南将其定义为 API 请求的必填公共参数，因此 Handler 默认添加。
- `x-acgw-appid` 来源于 `AppId`，但只在需要它的具体业务请求中添加，不从示例推导全局默认行为。
- `Idempotency-Key` 必须对一次逻辑请求唯一。同一逻辑请求发生安全重试时应复用原值，而不是产生新值。
- `Idempotency-Key` 不应配置为 `HttpClient.DefaultRequestHeaders`，否则可能在不同业务请求间错误复用。
- Header 名称应在内部集中定义，避免各业务客户端使用不同拼写。

首期由 Handler 固定发送 `accesstoken` 和 `x-acgw-identity`。`x-acgw-appid` 和 `Idempotency-Key` 由具体业务方法按接口协议添加，不设为客户端默认头。

## 11. 业务请求与响应处理

增强型认证接口和当前业务接口示例都使用相同的外层响应结构，可以统一建模：

```csharp
internal sealed record KingDeeResponse<TData>(
    TData? Data,
    string? ErrorCode,
    string? Message,
    bool Status);
```

例如以下响应只需要为 `data` 定义接口专属模型：

```json
{
  "data": {
    "failCount": "0",
    "result": [],
    "successCount": "0"
  },
  "errorCode": "",
  "message": null,
  "status": true
}
```

示意模型：

```csharp
internal sealed record BatchResultData<TResult>(
    string? FailCount,
    IReadOnlyList<TResult>? Result,
    string? SuccessCount);
```

完整响应类型就是：

```csharp
KingDeeResponse<BatchResultData<TResult>>
```

内部 `HttpClient` 扩展方法提供统一封包、发送和解包能力，不注册额外的 Client 服务：

```csharp
internal static Task<TData> PostKingDeeAsync<TRequest, TData>(
    this HttpClient httpClient,
    string requestUri,
    TRequest request,
    ILogger logger,
    IReadOnlyCollection<(string Name, string Value)>? customHeaders,
    CancellationToken cancellationToken)
```

统一解包规则：

1. HTTP 状态必须成功，否则抛出 `KingDeeApiException`；
2. 响应必须能够反序列化为 `KingDeeResponse<TData>`；
3. `status=false` 时使用 `errorCode` 和 `message` 构造 `KingDeeApiException`；
4. `status=true` 时返回 `data`；
5. 具体接口规定 `data` 必须存在时，`data=null` 视为协议错误；
6. 不使用 `errorCode == "0"` 作为业务成功的唯一依据，因为成功示例也可能返回 `""`；
7. `message` 允许为 `null` 或空字符串。

认证接口也复用该包络，但在通用解包后追加认证字段校验，例如 `access_token` 非空、`expires_in` 为正数。当前不实现主动撤回接口。

`KingDeeResponse<TData>` 和统一解包器属于内部协议实现，不直接暴露给使用方。公开业务方法返回解包后的强类型 `TData` 或业务结果类型，避免调用方重复处理 `status`、`errorCode` 和 `message`。

业务方法负责：

1. 验证必要的业务参数；
2. 构造接口要求的 JSON 请求体；
3. 按需设置 `Idempotency-Key`；
4. 通过业务 `HttpClient` 发送请求；
5. 同时校验 HTTP 状态和金蝶响应体状态；
6. 将成功响应转换为强类型模型；
7. 将失败响应转换为统一异常。

建议所有异步公共方法：

- 使用 `Async` 后缀；
- 接受 `CancellationToken`；
- 返回强类型响应，而不是将认证 DTO、`HttpResponseMessage` 或原始 JSON 暴露给使用方。

首期可保留一个内部通用发送方法，但不建议公开允许任意路径和任意 JSON 的万能客户端，以免公共 API 难以维护。

## 12. 业务接口示例的作用

物料查询和物料组织公共信息批量新增仅作为业务接口形态示例，不在本设计阶段定义对应方法、请求模型或响应模型，也不建立物料领域设计。

示例仅用于确认底层客户端需要具备以下通用能力：

- 发送 JSON `POST` 请求；
- 由认证 Handler 自动添加 `accesstoken` 和 `x-acgw-identity`；
- 允许具体业务方法按需添加 `x-acgw-appid` 和 `Idempotency-Key`；
- 支持不同形状的 `data` 请求和响应；
- 同时处理 HTTP 状态及响应中的 `status`、`errorCode`、`message`；
- 后续拿到明确要实现的业务接口时，再为该接口单独建立强类型 `record`。

示例中的具体字段、分页结构、返回明细、版本差异和数据格式不进入当前基础架构设计，也不列为当前项目的待确认问题。

## 13. 异常与日志

建议定义：

- `KingDeeAuthenticationException`：获取 Token 或重新认证失败；
- `KingDeeApiException`：业务 API 返回失败、响应格式错误或无法解析。

异常可包含：

- 请求路径；
- HTTP 状态码；
- 金蝶业务错误码；
- 脱敏后的错误描述；
- 响应中的追踪 ID，如果服务端提供。

日志可记录：

- 请求方法和相对路径；
- HTTP 状态码和耗时；
- Token 重新认证开始、成功或失败；
- 金蝶错误码和追踪 ID。

使用 `Microsoft.Extensions.Logging` 注入分类日志。通用 HTTP 客户端在 `Debug` 级别记录请求开始和成功，在 `Warning` 级别记录 HTTP、JSON、协议和业务失败。配置对象与内存 Token Store 不记录常规读写，避免噪音；后续认证阶段由 Token Manager 记录不含凭据的认证状态。

日志和异常禁止记录：

- `AppSecret`；
- `refresh_token`；
- `id_token`；
- `access_token`；
- 完整手机号、邮箱等用户标识；
- 包含上述敏感值的完整请求或响应正文。

## 14. 重试与幂等

首期重试策略应保持保守：

- Token 获取过程可对明确的瞬时网络故障进行有限重试；
- 查询请求可对明确的 Token 失效进行一次重新认证后重试；
- 创建、修改和删除请求不因超时或未知响应自动重放；
- 服务端明确支持 `Idempotency-Key` 且调用方提供稳定键时，才可为对应接口设计安全重试；
- HTTP 429 和 5xx 是否重试，应结合 `Retry-After`、接口幂等性和金蝶限流规则决定。

类库不应为每次重试生成新的 `Idempotency-Key`，否则服务端会将其视为新的业务请求。

## 15. 测试策略

实现阶段至少覆盖：

1. 配置缺失和非法 Domain 的注册验证；
2. 首次请求通过 `getToken` 获取 `access_token`；
3. 有效 Token 被重复使用；
4. `access_token` 剩余时间不超过 5 分钟时调用 `getToken`；
5. 多个并发请求只触发一次重新认证；
6. 认证响应外层或内层失败时抛出认证异常；
7. 业务请求包含正确的公共 Header；
8. 不同请求不会错误复用 `Idempotency-Key`；
9. 业务 HTTP 成功但响应 `status=false` 时抛出 API 异常；
10. 日志和异常不泄漏密钥及 Token；
11. 非幂等请求不会被默认自动重放；
12. 调用方取消时能取消锁等待和 HTTP 请求。

测试应使用可替换的 HTTP Message Handler 模拟金蝶响应，不依赖真实生产环境。真实环境验证单独作为集成测试，且凭据必须通过安全配置提供。

## 16. 实现边界

当前设计只覆盖 DI、HttpClient 管理、增强型 Token 认证、Token Store、无感重新认证、公共请求头和通用错误处理。`verifyToken` 仅保留为异常诊断能力，不进入默认临期流程；主动撤回暂不实现。具体物料、订单等业务接口不在当前实现范围内；后续明确要求实现某个接口时，再依据该接口的完整文档设计模型和行为。
