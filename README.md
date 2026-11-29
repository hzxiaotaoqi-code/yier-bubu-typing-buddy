**简体中文** · [English](README.en.md) · [下载 Windows 版][releases]

# 一二布布 · 打字搭子

一二坐在屏幕角落，跟着你敲键盘、挪鼠标。想换成布布时，两只会互相摸摸头再交班。打字久了，另一只还会过来递一杯水。

<img src="assets/hero.png" alt="一二和布布在桌前互动，旁边摆着奶油色键盘和粉色鼠标" width="1080">

## 小熊会做什么？

| 动作 | 小熊的反应 |
| :--- | :--- |
| **敲键盘** | 双爪交替敲键。对应的常用键帽会下沉、亮起，键名短暂浮在上方。打得快了，小熊会皱起眉认真工作。 |
| **握鼠标** | 小熊轻轻偏头，爪子和鼠标一起移动。左键、右键、中键、侧键，以及纵向和横向滚动都有各自的反馈。 |
| **摸头换班** | 在右键菜单选另一只，小熊们会打招呼、轮流摸头，再交换座位。换班音效可以单独关掉。 |
| **递水休息** | 持续打字累计约五分钟，另一只会自动来递水，在位的小熊喝完再把杯子还回去。 |
| **日常陪伴** | 待机时会眨眨眼，空闲久了会打盹。双击小熊会冒出爱心。 |

## 实际动作

| 敲键盘 | 握鼠标 |
| :---: | :---: |
| <img src="assets/typing.gif" alt="一二交替敲键，键帽亮起并浮出键名" width="360"> | <img src="assets/mouse.gif" alt="小熊轻轻偏头，伸爪跟着鼠标移动" width="360"> |

| 摸头换班 | 递水与喝水 |
| :---: | :---: |
| <img src="assets/handoff.gif" alt="一二和布布轮流摸头，随后换到键盘前" width="360"> | <img src="assets/water.gif" alt="一只小熊给另一只递水，对方喝完后还杯" width="360"> |

图中动作由应用实际渲染，使用模拟键鼠输入演示。

## 快速开始

适用于 **64 位 Windows 10 和 11**。发布版是便携 ZIP，解压后即可运行。

1. 在 [Releases][releases] 下载 `typing-buddy-windows-x64-v1.3.0.zip` 并完整解压。
2. 双击 `一二布布.exe`。一二会出现在桌面右下角。
3. 像平时一样打字或移动鼠标。右键小熊或通知区域的小熊图标，可以切换角色和设置。

更新时，先从旧版右键菜单选择「退出」，再运行解压后的新版。

### 桌面操作

| 想做什么 | 怎么操作 |
| :--- | :--- |
| 挪位置或送爱心 | 按住小熊拖动。双击即可送爱心。 |
| 换角色 | 右键选「一二」或「布布」。 |
| 改大小 | 右键打开「大小」。在 100% 显示缩放下，窗口宽 112、160 或 224 像素，默认 160 像素。 |
| 专注或共享屏幕 | 从右键菜单开启「隐私模式」或选择「暂停键鼠同步」。 |
| 隐藏、恢复或退出 | 右键菜单可隐藏小熊或退出。隐藏后在通知区域图标的右键菜单里选择显示。 |

## 键鼠输入与隐私

程序在本机通过 Windows Raw Input 感知键鼠。普通模式会暂时用虚拟键码显示键名和键位，隐私模式只保留交替拍键和键盘边缘的亮光。程序不会保存按键历史，也不会读取剪贴板或输入法提交的文字。运行无需账户或联网。

## 从源码编译

在 64 位 Windows 的仓库根目录打开 PowerShell。脚本使用系统的 .NET Framework 编译器和 WPF 程序集。

```powershell
powershell -NoProfile -File .\build.ps1 -AssetDirectory .\assets -OutputPath .\一二布布.exe
```

运行内置自检，退出码为 `0` 表示通过。自检覆盖键鼠反馈、隐私模式、换班和递水关键帧、计时，以及窗口操作。

```powershell
$test = Start-Process -FilePath ".\一二布布.exe" -ArgumentList "--self-test" -Wait -PassThru
$test.ExitCode
```

| 文件 | 用途 |
| :--- | :--- |
| [BearArt.cs](BearArt.cs) · [DeskArt.cs](DeskArt.cs) | 小熊、桌面、键盘和鼠标的 WPF 矢量绘制 |
| [PetView.cs](PetView.cs) · [CompanionScenes.cs](CompanionScenes.cs) | 键鼠反馈、角色状态，以及换班和递水动作 |
| [NativeInput.cs](NativeInput.cs) · [PetWindow.cs](PetWindow.cs) | 本机键鼠监听、窗口和右键菜单 |
| [App.cs](App.cs) | 程序入口与内置自检 |

## 致谢

这是一个非官方同人项目。角色原作是黄小B的《一二和布布》，角色相关权利归相应权利人所有。项目动作用 WPF 矢量代码绘制，键鼠同步与交班玩法的灵感来自 Clack Clack。 [Clack Clack](https://github.com/Chingyim/Clack-Clack) · [角色造型参考](https://www.xiaohongshu.com/explore/69f2084a000000003502bb5f)

[releases]: https://github.com/hzxiaotaoqi-code/yier-bubu-typing-buddy/releases/latest
