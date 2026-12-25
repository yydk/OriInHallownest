# 一起改造奥日×空洞

这个项目是一次抛砖引玉。欢迎拿它试试不同的手感、路线和战斗设计。项目原创代码按 [MIT 许可](LICENSE) 分享。请同时查看[第三方与原作内容说明](THIRD_PARTY.md)。

## 先改一个玩法

1. 用 [0.9.21 安装器](https://github.com/yydk/OriInHallownest/releases/tag/v0.9.21) 完成安装。游戏需要在 Steam 本机安装，安装器会从中准备美术和声音资源及程序集引用。确保游戏已关闭。
2. 下载或克隆本仓库。修改 `src/Mod` 中的 C# 代码。入口是 [Entry.cs](src/Mod/Entry.cs)，由 [Practice.cs](src/Mod/Practice.cs) 的 `PublicRuntime.Install` 注册游戏组件。存档槽处理见 [Profiles102.cs](src/Mod/Profiles102.cs)。
3. 在 Windows PowerShell 或 PowerShell 7 中进入仓库根目录，把下面路径改成自己的 `Game` 目录，运行编译脚本。

```powershell
.\Build-Mod.ps1 -GameDirectory 'D:\Games\OriHallownest-0.9.21\Game'
```

脚本调用 Windows .NET Framework 自带的 64 位 C# 编译器，按 [引用清单](src/references.txt) 从给定的游戏副本读取程序集。结果写入仓库 `out` 下的新目录，包含 `OriInHallownest.dll` 和与之对应的两份校验记录。编译不会修改传入的游戏。

4. 准备一份独立的开发用 `Game` 副本，使用简短英文路径。测试用副本保留空的 `OriSaves` 和 `OriLogs`，请避免携带个人进度。将脚本输出目录内的内容按相对路径覆盖到**开发副本**，从副本的 `Play.exe` 启动。启动器会核对本次编译生成的 `launch.tsv`。
5. 每次修改后重新编译。官方安装器会把改过的 DLL 识别为与发布版不同，请把日常安装和开发副本分开。分享改动时可提供源码或补丁，不要打包整个游戏副本。

单纯微调手感也可以先备份 MOD 文件夹里的 `tuning.txt`，再分别调整 `MovementScale`、`SwordGapMs` 或 `TurnInertia`。默认值为 0.90、60 和 0.75。

## 源码地图

| 目录 | 内容 |
| --- | --- |
| [Mod](src/Mod) | 面向 Unity 6 与现代 Modding API 的 0.9.21 游戏逻辑、输入、存档、战斗和菜单 |
| [Setup](src/Setup) | Steam 检测与路径回退、上游组件校验、独立安装、启动器。`Launcher.cs` 是单独的程序入口 |
| [Extract](src/Extract) | 动作、音效、材质、图标等本机转换逻辑，资源索引、校验值和打包脚本 |
| [Renderer](src/Renderer) | Direct3D 11 渲染桥及角色、特效处理 |

`Build-Mod.ps1` 的构建目标是玩家最常改的 MOD DLL。完整安装器还使用发行时准备的便携运行环境、原生渲染组件、预处理的特效编排、纹理资源索引和安装清单。仓库未收入完整打包环境、第三方二进制文件、两款游戏的资源或个人存档。单独下载 GitHub 的源码压缩包无法直接游玩。

## 反馈

欢迎给出路线、难度、复现步骤和改动前后的效果。反馈启动或存档问题时请附游戏与接口版本，提供日志前移除个人路径。

## 白宫存档

[初始存档](saves/WhitePalace/bench.json)由 1.5.12620 的新游戏数据生成，使用 `OriFull1` 格式和普通剧情世界。编译安装器时将它作为 `WhitePalace` 资源嵌入。只在新副本通过检查后将其写入第 4 槽。不要把可变化的槽位加入 `installation.tsv` 或 `launch.tsv`，以免阻止玩家继续存档、换槽或删除存档。修改预置存档后须同步更新 `Install.cs` 中的校验值和发布附件。
