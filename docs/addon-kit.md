# MetaMystia.Extensions.AddonKit

AddonKit 是扩展模块的共享源码库，不单独分发。模块通过项目属性启用需要的能力，仅将对应源码和资源编入自己的 DLL。

## 功能标志

| 标志 | 功能 |
| --- | --- |
| `AddonKitCommands` | 注册 MetaMystia 控制台命令，提供补全与方向键导航 |
| `AddonKitProjectLink` | 注册项目链接命令 |
| `AddonKitConsole` | 控制台候选插入、按键重复和列表翻页 |

例如：

```xml
<PropertyGroup>
  <AddonKitCommands>true</AddonKitCommands>
  <AddonKitConsole>true</AddonKitConsole>
</PropertyGroup>
```

功能模块默认编入 MetaMystia 依赖检查、缺少依赖提示、游戏语言、本地化、状态计数和启动统计，这些是所有模块的基础能力。项目链接自动启用命令注册。命令注册、状态和缺少依赖提示使用进程内共享状态，按当前方式构建的多个模块各自编入源码时不会重复建立同类状态。基础能力要求 MetaMystia `0.32.0` 或更高版本。

## 依赖检查

```csharp
if (!MetaMystiaIntegration.EnsureAvailable(
        this,
        MyPluginInfo.PLUGIN_NAME,
        new SemanticVersioning.Version(0, 32, 0)))
{
    return;
}
```

不传版本时使用 AddonKit 的最低要求 `0.32.0`。

检查失败时：

- 写入 BepInEx 错误日志；
- 显示游戏内提示层；
- 返回 `false`，调用方必须停止注册 Hook。

## 命令桥

```csharp
var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
CommandRegistrationBridge.Install(
    harmony,
    root => MyCommands.Register(root, this));
```

桥接层向 MetaMystia 的 `GeneralCommands.Register` 安装一次 postfix。后续模块注册的回调共享同一个命令树。

命令注册函数必须自行保证幂等，避免命令树被重建时出现重复命令。

具有可省略参数的命令可以注册 `OptionalArgumentCompletion`，让命令名和参数补全、回车默认行为及终止候选的空格保持一致。

## 项目链接

```csharp
CommandRegistrationBridge.InstallProjectLink(harmony);
```

桥接层会在 MetaMystia 现有 `/link` 命令下注册 `MetaMystia.Extensions` 子命令，多个模块共享同一次注册。玩家可通过以下命令打开项目仓库：

```text
/link MetaMystia.Extensions
```

## 扩展状态

```csharp
MetaMystiaExtensionStatus.Register(harmony, "MyModule");
```

加载成功的模块注册名称后会复用同一个 MetaMystia 状态栏补丁。左下角状态会在资源包数量后追加扩展数量，例如：

```text
MetaMystia v0.29.5 loaded with 1 rex pack, 1 extension
```

该能力要求 MetaMystia `0.26.7` 或更高版本；使用它的模块必须据此声明最低版本。

## 使用统计

```csharp
AddonTelemetry.ReportRun(harmony, "MyModule", MyPluginInfo.PLUGIN_VERSION, Log);
```

首次进入主场景时，复用 MetaMystia 的统计客户端，为每个已加载模块上报一次 `Run` 事件。事件类别为 `Extensions.<模块名>`，详情为模块版本，并遵循 MetaMystia 的启动统计开关。

## 本地化

```csharp
private static readonly LocalizationCatalog<MyText> Catalog =
    new(() => GameLanguage.Current);

LocalizationLoader.LoadEmbedded(
    Catalog,
    Assembly.GetExecutingAssembly(),
    "MyPlugin.Locales.");
```

`enum` 成员名必须与 JSON 键一致。文本使用 `{0}`、`{1}` 占位符。

## UI 字体

缺少依赖提示会从系统中选择可显示中日韩文本的字体；找不到候选字体时使用 Unity 当前 GUI 字体。

多个模块同时缺少依赖时，会复用同一个提示面板并按模块列出最低版本。

## 版本要求

AddonKit 当前最低要求 MetaMystia `0.32.0`。它依赖：

- `MetaMystia.ConsoleSystem.Commands.GeneralCommands`
- System.CommandLine `2.0.0-beta4.22272.1`
- BepInEx 6 IL2CPP

功能模块如使用更新的 MetaMystia API，应单独声明更高最低版本。
