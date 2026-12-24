<p align="center">
  <img src="Bloom/bloom.png" width="32" alt="Blue flower">
  <img src="Bloom/pink.png" width="32" alt="Pink flower">
</p>

<h1 align="center">AAAlienBloom</h1>

<p align="center">
  <strong><a href="https://github.com/ADLXZ/AAAlienOrbit">AAAlienOrbit</a> 桌面播放器的可选翻译补充包</strong><br>
  An optional translation add-on for the <a href="https://github.com/ADLXZ/AAAlienOrbit">AAAlienOrbit</a> desktop player.
</p>

<p align="center">Windows 11 · Bloom 0.7 · AAAlienOrbit 0.7.7</p>
<p align="center"><a href="#中文">中文</a> · <a href="#english">English</a></p>

## 中文

按住小外星人左右摇三次，青色小花就会掉下来。把它别在外星人头上，试试划词翻译。

**Bloom 需要播放器才能运行。** 请先[下载并运行 AAAlienOrbit](https://github.com/ADLXZ/AAAlienOrbit)，确认播放器正常后再安装。只想听歌的话，保留原版播放器就好。

| 小花在哪里 | 可以做什么 |
| --- | --- |
| 脑袋右下角 | 写中文，点输入框旁的粉花翻译。点译文替换，点原文取消，消息由你自己发送。 |
| 脑袋右上角 | 把青花拖到右上方别好，鼠标划选外文段落即可查看中文译文。拖回右下角恢复输入翻译。 |
| 两种模式都可以 | 点青花展开语言滚轮。中间最大的一项生效，默认英语。再摇三个来回收起小花。 |

<p align="center">
  <img src="Bloom/languages.png" alt="语言滚轮" width="134">
  &nbsp;&nbsp;
  <img src="Bloom/preview.png" alt="翻译卡片" width="314">
</p>

### 安装

1. 退出播放器。点击本仓库的 **Code → Download ZIP** 并解压。
2. 将 **Bloom 文件夹、StartBloom.cmd 和 StartBloom.pyw** 复制到播放器的 main.py 旁边。保留播放器原有的 README 和其他文件。
3. 双击 **StartBloom.cmd**。源码版首次启动会用 Windows 自带的 .NET Framework C# 编译器构建插件。更新源码版时先运行 Bloom 里的 Build.cmd 重新编译。
4. 若只想使用播放器，双击原来的 **Start.cmd**。卸载时退出程序，移除第 2 步复制的三项即可。

### 隐私与兼容性

翻译会将原文发送到 [MyMemory](https://mymemory.translated.net/terms-and-conditions)。连续划词授权覆盖当前窗口，可能包括同一浏览器窗口内的其他标签页。请勿翻译敏感信息。输入翻译会使用系统剪贴板，可能影响格式或留下剪贴板历史。部分自绘输入框、游戏和 PDF 不支持文字选区。

详见[使用说明](Bloom/README.md)。

## English

Shake the alien three times to reveal a blue flower. Pin it above the alien’s right eye to switch from writing to reading.

**Bloom requires [AAAlienOrbit](https://github.com/ADLXZ/AAAlienOrbit).** Install and test the player first. The player works independently without Bloom.

- **Write** — Click the pink flower near a supported input field to translate Chinese. Click the translation to replace the original, or the original to cancel. You send the message yourself.
- **Read** — Drag the blue flower to the upper right of the alien’s head. Select text to translate it into Simplified Chinese. Drag the flower back down to return to writing mode.
- **Choose a language** — Click the blue flower and scroll. The center item is active. English is the default.

### Installation

Exit the player and extract this repository. Copy only the **Bloom** folder, **StartBloom.cmd** and **StartBloom.pyw** next to the player’s main.py. Leave the player’s own README in place.

Run **StartBloom.cmd**. The first launch builds the add-on using the Windows .NET Framework compiler. Run **Bloom/Build.cmd** after updating from source. Use the original **Start.cmd** for music only.

### Privacy

Translations send text to [MyMemory](https://mymemory.translated.net/terms-and-conditions). Automatic selection translation can include other tabs in the same browser window. Avoid sensitive text. Writing mode uses the clipboard. Support depends on the app's Windows accessibility features.
