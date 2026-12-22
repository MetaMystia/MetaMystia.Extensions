# MetaMystia.Extensions.Give

[English](README.en.md)

在 MetaMystia 控制台调整食材、酒水和料理的数量。

## 运行要求

- 游戏：与所用 MetaMystia 版本兼容
- BepInEx：6 IL2CPP
- MetaMystia：`0.32.0` 或更高

## 安装

将 `MetaMystia.Extensions.Give-v1.0.0.dll` 放入 `BepInEx/plugins/`。

## 命令

```text
/give add [类别] <名称或ID> [数量]   增加数量，默认增加 1
/give set [类别] <名称或ID> <数量>   设置数量，0 表示清空
/give list <类别>                  查看物品列表
```

类别为 `ingredient`（食材）、`beverage`（酒水）和 `food`（料理）。使用 ID 时必须指定类别；名称中有空格时使用双引号；名称中含双引号时使用类别和 ID。省略类别且名称重复时，控制台会列出候选物品。

自动补全显示物品名称，选中后填入类别和 ID。物品列表显示名称和 ID，输入框为空时按左右方向键翻页。开始输入或关闭控制台后退出列表浏览。

## 行为

- 每次调整后，控制台显示调整前后的数量；增加数量时沿用游戏的获得提示。
- 数量超过游戏库存上限时按上限处理；无限库存物品不能调整。
- 联机时修改执行者当前的仓库。后续操作仍由游戏和 MetaMystia 按原有流程处理。

[返回项目首页](../../README.md)
