# Orbit Bloom 0.7 · 翻译小花

![Flower](bloom.png) ![Translate](pink.png) ![Language wheel](languages.png) ![Translation](preview.png)

An optional Windows add-on for AAAlienOrbit 0.7.7. Shake three times while holding the head. Click the small flower by the head to pick a language with the wheel. Click the flower by a text field to translate. Online translation uses MyMemory. Click the translation to replace the original or click the source to cancel. No automatic sending.

## 0.7 更新

语言轮连续滑动，支持中途反向、悬停放大和循环选择。去掉语言条描边和粉花花心。青花被头部或歌单盖住时自动调整窗口顺序，不抢输入焦点。

## 安装

退出 Orbit 和旧版翻译工具，将 StartBloom.cmd、StartBloom.pyw 及 Bloom 文件夹放到 main.py 旁边，覆盖旧版补充包。双击 StartBloom.cmd。普通 Start.cmd 不加载小花。适用 Windows 11 x64 和原版 Python 运行环境。源码包可用 Bloom/Build.cmd 编译。若只用源码更新旧版，务必先重新编译。二进制文件未签名。

## 划词翻译 · Reading mode

Drag the blue flower to the upper-right part of the head to translate selected text into Simplified Chinese. Drag it down to return to writing mode. The wheel sets the source language in reading mode.

1. 从右下角把青色花朵拖到外星人右上额头，松手别上。点击花朵，用滚轮指定原文语言（默认英语）。
2. 鼠标按住拖选文字，然后松开。此模式只通过 Windows UI Automation 读取选区，不修改原文，也不会模拟复制。
3. 可选择仅翻译本次，或允许当前前台窗口内自动提交选区给 MyMemory。后者可能涵盖同一浏览器窗口的其他标签页，切换窗口或摘花会清除授权。请勿划选隐私内容。
4. 译文浮在鼠标附近，点击关闭。向下拖回右下角恢复中文输入翻译。
5. 每次最多 2000 个 UTF-16 代码单元，分段请求会消耗更多服务额度。需要应用提供 TextPattern 选区。图片、部分 PDF、自绘界面和游戏可能无法识别。未提供文字识别或 OCR。

## 操作

- 按住外星人，两秒内左右来回三次，每段移动至少 19 个逻辑像素。无需松手，继续摇也只触发一次。松开再摇三次收回。进程随宿主预启动，收起时不检测输入框。
- 左击头部右下角的小花。滚动语言列表或花朵，正中间的语言立即生效。默认英语。再点花收起，或直接点击某一项。
- 右键只关闭浮层。收回小花请再次摇晃。语言轮沿用歌条的透明渐变与悬停放大，不调用系统模糊。
- 完成中文输入法选字后点击输入框旁边的小花。首次可选择「翻译并开启本次一键翻译」。启用后，点花会将系统控件内容与复制到的文字核对，匹配时直接提交在线翻译。无法核对时仍会展示原文确认。收起小花会重置一键翻译授权。
- 上行是原文，点击取消。下行是译文，点击替换。右键卡片也可取消。程序不会按发送键。
- 请先在记事本用无隐私的短句测试。程序模拟 Ctrl+A、Ctrl+C 读取普通输入框，原文可能保持选中。点击译文时重新核对后模拟 Ctrl+V。

## 隐私与限制

- 点花并授权一键翻译后或点击在线翻译时，原文通过 HTTPS GET 发往 MyMemory，适用其[服务条款](https://mymemory.translated.net/terms-and-conditions)。单次上限 500 UTF-8 字节，约 166 个汉字。不要输入私密内容、密码、验证码或密钥。
- 插件不写入聊天记录。普通模式尝试恢复剪贴板纯文字，不能保留格式。系统剪贴板历史或同步可能保留文本。
- 自动识别基于 Windows UI Automation，排除标记为密码的控件及部分终端。网页有可能全选整页，请先检查原文。遇到输入框识别错误请取消。翻译期间不要使用剪贴板或切换焦点。
- 并非所有应用都支持自动替换。自绘控件、游戏、管理员权限窗口和部分浏览器页面可能不兼容。预览图是本地示例，尚未完成真实聊天客户端与在线服务联调。
- 分享 GitHub 源码时保留完整目录结构，建议发布源码并把带 exe 的压缩包作为 Release 附件。二进制未签名。





