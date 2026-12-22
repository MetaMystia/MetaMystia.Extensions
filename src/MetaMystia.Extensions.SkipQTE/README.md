# MetaMystia.Extensions.SkipQTE

[English](README.en.md)

营业时跳过烹饪音游，并持续获得立即完食、耐心不减和投掷上菜增益。

## 运行要求

- 游戏：`RELEASE 4.4.0e`
- BepInEx：6 IL2CPP
- MetaMystia：`0.31.3` 或更高

## 安装

将 `MetaMystia.Extensions.SkipQTE-v1.1.0.dll` 放入 `BepInEx/plugins/`。

## 命令

```text
/skipqte       切换启用状态
/skipqte on    启用
/skipqte off   关闭
```

设置自动保存，重启游戏后仍然生效。

## 行为

- 烹饪触发音游时直接按成功处理，后续奖励和烹饪流程由游戏及MetaMystia处理。
- 营业期间持续获得三个增益；游戏禁止新增增益时，增益会在限制解除后恢复。
- 游戏版本不匹配时模块停用并显示提示。
- 连接联机服务时仍会跳过自己的烹饪音游，但持续增益停用；断开连接后恢复，控制台会显示提示。

[返回项目首页](../../README.md)
