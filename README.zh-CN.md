# SkillShelf 技能管理器

[English](README.md) · Windows 64 位 · .NET Framework 4.8 · MIT

![技能库示例](docs/preview.png)

[Windows 免安装版发布页](https://github.com/shaherongke-cloud/SkillShelf/releases) · [反馈问题](https://github.com/shaherongke-cloud/SkillShelf/issues/new)

## 用示例试一次离线比较

解压 Windows 压缩包，双击 **Demo.cmd**，选中 release-notes。将技能备份到程序目录以外的位置，再点「比较 ZIP」选择刚保存的文件。所有文件都应显示 `=`。即使没有网络，也能用这个方法检查本地修改。

| 标记 | 含义 |
| --- | --- |
| `=` | 内容相同 |
| `~` | 内容有变化 |
| `+` | 仅压缩包中有 |
| `-` | 仅本地有 |

## 日常使用

双击 Demo.cmd 体验随附的示例。演示模式只把 examples 当作技能库，在其中安装的内容会保留。双击 SkillShelf.exe 进入个人技能库。源码用户先运行 build.cmd，运行 test.cmd 可执行本地测试。

- 左上角切换 Codex、Agents 共享目录和 Claude Code。输入目录名筛选，右侧查看 SKILL.md 原文。
- 选中技能后点「备份 ZIP」，保存到技能目录外的新文件。备份包含隐藏文件，跳过 .git 目录。请勿公开可能包含密钥或隐私的备份。
- 点「从 ZIP 安装」可还原备份。也可以点「从 GitHub 安装」，粘贴公开仓库主页地址，例如 https://github.com/openai/skills 。在下拉框选择技能，核对文件和说明，再确认目标目录名。已有目录不会被覆盖。仅安装可信来源，脚本内容请另行审阅。
- 选中本地技能，点「比较 GitHub」，输入仓库主页地址并选择对应技能。逐字节比较只标出差异，不判断新旧，也不会自动修改文件。

## 范围与限制

扫描用户目录下 .codex\skills、.agents\skills 和 .claude\skills 的直接子目录，跳过点开头的目录及链接。设置 CODEX_HOME 后会使用该目录下的 skills。暂不扫描项目目录和插件缓存。

仅在手动使用 GitHub 功能时从 codeload.github.com 下载默认分支 ZIP。压缩包上限 32 MiB、10000 项；所选技能解压后上限 32 MiB、1000 个文件，SKILL.md 上限 512 KiB。仓库过大可单独打包技能后导入。备份保留文件内容，不保留空目录与权限。

反馈问题时请附 Windows 版本、复现步骤、预期结果和实际结果，截图请先遮盖个人路径。
