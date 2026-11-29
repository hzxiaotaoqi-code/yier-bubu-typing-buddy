[简体中文](README.md) · **English** · [Download for Windows][releases]

# Yier & Bubu · Typing Buddy

Yier sits in the corner of your screen and follows along as you type or move the mouse. When Bubu takes over, the two trade gentle head pats. After a long stretch of typing, one brings the other a cup of water.

<img src="assets/hero.png" alt="Yier and Bubu together at a desk with a cream keyboard and a pink mouse" width="1080">

## What can the bears do?

| Action | What you’ll see |
| :--- | :--- |
| **Type along** | Alternating paws tap the keys. Common keys depress and light up, with a brief label above them. Fast typing gives the bear a focused little frown. |
| **Follow the mouse** | The bear gently turns its head and moves its paw with the mouse. Left, right, middle, and side buttons have distinct feedback, along with vertical and horizontal scrolling. |
| **Trade shifts** | Choose the other bear from the right-click menu. They say hello, take turns patting each other’s heads, then swap seats. The handoff sound has its own toggle. |
| **Bring water** | After about five minutes of sustained typing, the other bear brings a cup. The bear at the desk drinks and passes it back. |
| **Keep you company** | The bears blink while waiting and doze when idle. Double-click a bear for floating hearts. |

## See the actions

| Typing | Mouse movement |
| :---: | :---: |
| <img src="assets/typing.gif" alt="Yier taps with alternating paws as keycaps light up and display their labels" width="360"> | <img src="assets/mouse.gif" alt="The bear turns slightly and moves its paw along with the mouse" width="360"> |

| A head-pat handoff | A water break |
| :---: | :---: |
| <img src="assets/handoff.gif" alt="Yier and Bubu pat each other's heads before swapping seats" width="360"> | <img src="assets/water.gif" alt="One bear offers a cup, and the other drinks and returns it" width="360"> |

The app renders these animations using simulated keyboard and mouse input for the demos.

## Get started

Runs on **64-bit Windows 10 and 11**. The release is a portable ZIP you can run after extracting it.

1. Download `typing-buddy-windows-x64-v1.3.0.zip` from [Releases][releases] and extract the entire archive.
2. Double-click `一二布布.exe`. Yier appears in the lower-right corner of the desktop.
3. Type or move your mouse as usual. Right-click the bear or its notification-area icon to switch characters and change settings.

To update, exit the previous version from its right-click menu before launching the newly extracted copy.

### Desktop controls

| To do this | Use this control |
| :--- | :--- |
| Move the bear or send a heart | Drag the bear to move it. Double-click for hearts. |
| Switch bears | Right-click and choose 一二 (Yier) or 布布 (Bubu). |
| Change the size | Open 大小 (Size) in the menu. At 100% display scaling, the window is 112, 160, or 224 pixels wide. The default is 160. |
| Focus or share your screen | Enable 隐私模式 (Privacy mode) or choose 暂停键鼠同步 (Pause input sync). |
| Hide, restore, or quit | Use the right-click menu to hide the bear or quit. To restore a hidden bear, use its notification-area icon. |

## Input and privacy

Windows Raw Input provides keyboard and mouse events locally. In regular mode, virtual-key codes briefly drive key labels and keycap highlights. Privacy mode keeps the alternating paw taps and the glow at the edge of the keyboard while hiding the exact keys and labels. The app does not save keystroke history or read clipboard contents or committed IME text. It runs offline without an account.

## Build from source

Open PowerShell in the repository root on 64-bit Windows. The build script uses the system .NET Framework compiler and WPF assemblies.

```powershell
powershell -NoProfile -File .\build.ps1 -AssetDirectory .\assets -OutputPath .\一二布布.exe
```

Run the built-in self-test. Exit code `0` means it passed. The checks cover keyboard and mouse feedback, privacy mode, keyframes for the handoff and water break, timing, and window controls.

```powershell
$test = Start-Process -FilePath ".\一二布布.exe" -ArgumentList "--self-test" -Wait -PassThru
$test.ExitCode
```

| File | Purpose |
| :--- | :--- |
| [BearArt.cs](BearArt.cs) · [DeskArt.cs](DeskArt.cs) | WPF vector artwork for the bears, desk, keyboard, and mouse |
| [PetView.cs](PetView.cs) · [CompanionScenes.cs](CompanionScenes.cs) | Input feedback, character state, handoff, and water-break animation |
| [NativeInput.cs](NativeInput.cs) · [PetWindow.cs](PetWindow.cs) | Local input, the desktop window, and the right-click menu |
| [App.cs](App.cs) | App entry point and built-in self-test |

## Credits

This is an unofficial fan project. The original Yier and Bubu characters are by 黄小B, and character rights remain with their respective owners. The motions are drawn in WPF vector code. Clack Clack inspired the input sync and shift handoff. [Clack Clack](https://github.com/Chingyim/Clack-Clack) · [Character reference](https://www.xiaohongshu.com/explore/69f2084a000000003502bb5f)

[releases]: https://github.com/hzxiaotaoqi-code/yier-bubu-typing-buddy/releases/latest
