# FreeH Toon · 恋活人物三渲二

在《恋活！》自由 H 场景中，让人物的亮面、过渡色和阴影呈现三个清晰的明暗层次。按 **左 Ctrl + F7** 打开中文面板，实时调整描边、阴影和轮廓光。可随时关闭效果，对比原画面。

[下载 v1.2.0 安装包](https://github.com/VPDALPHD/Koikatu-FreeHToon/releases/download/v1.2.0/FreeHToon-v1.2.0.zip) · [所有版本](https://github.com/VPDALPHD/Koikatu-FreeHToon/releases) · [反馈问题](https://github.com/VPDALPHD/Koikatu-FreeHToon/issues)

## 安装与升级

适用于 Windows 上的原版 Koikatu 和 BepInEx 5。插件会在 Koikatu.exe 和 KoikatuVR.exe 加载。无需安装额外的光影包。

1. 退出游戏。确认游戏目录中已有 `BepInEx\core\BepInEx.dll`。
2. 下载上面的 ZIP，把压缩包里的 **BepInEx** 文件夹解压到与 Koikatu.exe 同一层的目录，允许合并文件夹。升级时替换原 DLL，确保 plugins 及其子目录只有一份 FreeHToon.dll。
3. 确认路径为 `BepInEx\plugins\FreeHToon.dll`。启动游戏，进入自由 H，按住左 Ctrl 再按 F7。默认开启效果。

从 v1.1.0 升级会沿用原有画面参数。旧版面板按键为 F9，新版默认使用左 Ctrl + F7，保留 F9 给截图插件。

## 调出想要的效果

点击面板顶部的开关可对比原画面。拖动标题栏移动面板，滑块范围均为 0 到 1。

| 面板选项 | 配置项 | 默认值 | 调整建议 |
| --- | --- | ---: | --- |
| 描边粗细 | LineWidth | 0.49 | 近景轮廓太粗时调低，设为 0 可弱化外轮廓 |
| 描边深度 | LineDepth | 1.00 | 调整线条深浅，描边很细时变化较小 |
| 阴影深度 | ShadowDepth | 0.39 | 提高可加深暗部，脸部过暗时调低 |
| 轮廓光 | Rim | 0.09 | 控制边缘亮光，发丝或衣服边缘过亮时调低 |

想突出色块，可以先把两项描边调到 0，阴影深度调到 0.94，轮廓光调到 0.08，再按场景光照微调。

停止拖动约半秒后自动保存。快捷键只控制面板显示，关闭面板后效果仍然保留。点击“恢复默认”会重置四个滑块。关闭效果或离开自由 H 后，插件会尝试恢复进入时的渲染参数。

## 修改快捷键

首次运行后退出游戏，打开 `BepInEx\config\local.kk.freehtoon.cfg`。找到以下设置，修改后重启游戏。

```ini
[Controls]
Panel = F7 + LeftControl
```

例如改为 `Panel = F6 + LeftShift` 即可用左 Shift + F6。请先检查其他插件的按键。想默认关闭效果，可将 `[Toon]` 下的 `Enabled` 设为 `false`。

## 常见问题

- **按键无反应**　让游戏窗口获得焦点，使用左侧 Ctrl。检查 BepInEx 日志里是否有 `FreeH Toon 1.2.0` 和 `Panel ready`。若日志显示 `Panel open = True`，请检查桌面镜像窗口。第三方 VR 插件可能无法在头显中显示 Unity 面板。
- **显示“等待自由 H 场景”**　插件只在识别到自由 H 时应用效果。角色编辑器、剧情和工作室不在作用范围内。加载完成后应出现 `Free H detected` 日志。
- **部分衣服没有轮廓光**　插件只调整支持 `_rimpower` 且未被其他插件占用属性块的网格。面板中的网格数仅统计轮廓光，显示 0 时色阶和描边仍可生效。
- **效果和别人不同**　插件调整人物共享的着色参数，使用相同参数的其他材质也可能受影响。地图光照、后处理、材质和其他光影插件都会影响最终画面。
- **卸载**　退出游戏，删除 `BepInEx\plugins\FreeHToon.dll`。保留配置可供重装使用，删除配置则下次从默认值开始。

## 从源码构建

在 Windows PowerShell 中进入仓库目录，将下方路径替换为自己的游戏目录。构建使用本机 .NET Framework C# 编译器和已安装的游戏程序集。

```powershell
.\build.ps1 -GameRoot 'D:\Games\Koikatu'
.\build.ps1 -GameRoot 'D:\Games\Koikatu' -VR
```

普通版输出为 `bin\Koikatu_Data\FreeHToon.dll`。第二条命令用于对照官方 VR 程序集编译。安装时只需一份 DLL。

可在 PowerShell 中运行模拟测试，无需启动游戏。

```powershell
& "$env:windir\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /out:test.exe FreeHToon.cs test.cs
.\test.exe
```

v1.2.0 已使用 BepInEx 5.4.22 和普通版、官方 VR 版程序集分别编译。模拟测试覆盖面板开关、自由 H 场景判断、三级色阶和退出恢复。模拟环境不渲染实际画面，第三方 VR 下的显示效果尚未实测。
