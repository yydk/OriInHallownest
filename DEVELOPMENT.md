# 一起改造奥日×空洞

这个项目是一次抛砖引玉。欢迎拿它试试不同的手感、路线和战斗设计。项目原创代码按 [MIT 许可](LICENSE) 分享。请同时查看[第三方与原作内容说明](THIRD_PARTY.md)。

## 先改一个玩法

1. 用 [0.9.31 安装器](https://github.com/yydk/OriInHallownest/releases/tag/v0.9.31) 完成安装。游戏需要在 Steam 本机安装，安装器会从中准备美术和声音资源及程序集引用。确保游戏已关闭。
2. 下载或克隆本仓库。修改 `src/Mod` 中的 C# 代码。入口是 [Entry.cs](src/Mod/Entry.cs)，由 [Practice.cs](src/Mod/Practice.cs) 的 `PublicRuntime.Install` 注册游戏组件。存档槽处理见 [Profiles102.cs](src/Mod/Profiles102.cs)。
3. 在 Windows PowerShell 或 PowerShell 7 中进入仓库根目录，把下面路径改成自己的 `Game` 目录，运行编译脚本。

```powershell
.\Build-Mod.ps1 -GameDirectory 'D:\Games\OriHallownest-0.9.31\Game'
```

脚本调用 Windows .NET Framework 自带的 64 位 C# 编译器，按 [引用清单](src/references.txt) 从给定的游戏副本读取程序集。结果写入仓库 `out` 下的新目录，包含 `OriInHallownest.dll` 和与之对应的两份校验记录。编译不会修改传入的游戏。

4. 准备一份独立的开发用 `Game` 副本，使用简短英文路径。测试用副本保留空的 `OriSaves` 和 `OriLogs`，请避免携带个人进度。将脚本输出目录内的内容按相对路径覆盖到**开发副本**，从副本的 `Play.exe` 启动。启动器会核对本次编译生成的 `launch.tsv`。
5. 每次修改后重新编译。官方安装器会把改过的 DLL 识别为与发布版不同，请把日常安装和开发副本分开。分享改动时可提供源码或补丁，不要打包整个游戏副本。

微调兼容入口的手感，可以先备份 MOD 文件夹里的 `tuning.txt`，再分别调整 `MovementScale`、`SwordGapMs` 或 `TurnInertia`。默认值为 0.90、60 和 0.75。

## 源码地图

| 目录 | 内容 |
| --- | --- |
| [Mod](src/Mod) | 面向 Unity 6 与现代 Modding API 的 0.9.31 游戏逻辑、输入、存档、战斗和菜单 |
| [Setup](src/Setup) | Steam 检测与路径回退、上游组件校验、独立安装、启动器。`Launcher.cs` 是单独的程序入口 |
| [Update](src/Update) | 独立升级程序、标准发行文件的校验值与更新范围 |
| [Extract](src/Extract) | 动作、音效、材质、图标等本机转换逻辑，资源索引、校验值和打包脚本 |
| [Settings](src/Settings) | 双入口调参工具与配置读写 |
| [Renderer](src/Renderer) | Direct3D 11 渲染桥及角色、特效处理 |

`Build-Mod.ps1` 的构建目标是玩家最常改的 MOD DLL。完整安装器还使用发行时准备的便携运行环境、原生渲染组件、预处理的特效编排、纹理资源索引和安装清单。仓库未收入完整打包环境、第三方二进制文件、两款游戏的资源或个人存档。单独下载 GitHub 的源码压缩包无法直接游玩。

## 反馈

欢迎给出路线、难度、复现步骤和改动前后的效果。反馈启动或存档问题时请附游戏与接口版本，提供日志前移除个人路径。

## 白宫存档

[初始存档](saves/WhitePalace/bench.json)由 1.5.12620 的新游戏数据生成，使用 `OriFull1` 格式和普通剧情世界。编译安装器时将它作为 `WhitePalace` 资源嵌入。只在新副本通过检查后将其写入第 4 槽。不要把可变化的槽位加入 `installation.tsv` 或 `launch.tsv`，以免阻止玩家继续存档、换槽或删除存档。修改预置存档后须同步更新 `Install.cs` 中的校验值和发布附件。

## 显示和升级

`MotionView125.cs` 在绘制角色和武器时使用插值位置。`MotionAxes125.cs` 限制两轴合计的额外显示偏移，传送、过场等情形沿用原位置。攻击、碰撞和移动使用原坐标。

升级器只接受已知一键版。新安装使用 `Ori Hall 0931`，原地升级沿用首次安装时的 Unity 配置名。升级包以 Windows x64 GUI 程序编译 `src/Update` 中所有 C# 文件与 `src/Extract/Backwards.cs`，嵌入两个入口、MOD 和调参工具，资源名分别为 `play`、`motion`、`mod` 和 `editor`。0.9.31 还要引用 `System.IO.Compression.dll` 并嵌入 `reader`，见下文。重新构建会改变二进制校验值，测试自行编译的分支时请同步维护 `Catalog.cs`。`--check "完整的 Game 路径"` 只校验，`--apply "完整的 Game 路径"` 对确认过的独立目录执行升级。程序退出码为 0 表示成功或已是当前版。

升级在原目录备份待替换的文件，记录新增的入口或调参工具，先核对启动清单和安装记录，再同步两份记录。校验不通过时停止，替换过程发生异常时尝试还原。升级不分发预置档，不遍历或写入存档内容。不要把自编译 DLL 和正式升级包混用。

## 0.9.22 安装器修正

生成本体清单时以 Steam Windows 文件清单为准。当前基线有 1,785 个文件，其中 1,783 个参与运行校验。排除旧版留在游戏目录的 `hollow_knight_Data\Config.ini`，不要读取、复制或补写玩家的历史设置。`Plugins\Steamworks.NET.txt` 和 `StreamingAssets\StreamingAssets.txt` 属于可选文本，存在时可随副本保留，缺少时继续安装。读取以往的安装记录时也跳过这三项，不改写旧记录。保留可执行文件、游戏程序集、资源、接口、独立存档和启动清单的原有检查。

## 0.9.23 手柄输入

手柄和键鼠仍使用同一份操作配置。手柄在背包、商店和操作设置中按物理方向导航，回到跑图后恢复玩家的按键映射。测试时可检查握住开包键、切页、关包后继续按住按键，以及改键后重新打开背包。猛击抓取和发射方向分开判断。升级时保留首次安装使用的 Unity 配置名，启动清单和安装记录仍须通过校验。

## 0.9.24 双入口

两次编译 src/Setup/Launcher.cs。常规编译生成 Play.exe，加 /define:MOTION 生成完全奥日手感还原测试版.exe，后者给游戏进程传入 -ori-motion137。两者共用启动锁、MOD、控制配置与存档目录。启动参数不写入存档。FeelMode137 负责选择参数，ClassicMotor137 保留兼容手感的跳跃和冲刺，两个入口共用武器、轮盘和投射物判定。

成长档在原有 equipment 中扩展一个可选布尔字段 earlyDouble137。旧档缺少字段时默认关闭。正常保存时只让还原测试版成长档将它置为真。不要将其映射为原生 hasDoubleJump 或 hornet1Defeated，前者控制帝王之翼，后者控制大黄蜂奖励。吸力的碎片编号为 39，成长路线根据 hasWalljump 判定持有，不修改已有配装。

## 0.9.25 参数工具与时间控制

`src/Mod/Parameters138.cs` 由游戏和调参工具共用。两个入口的配置放在同一个 `tuning.txt`。不加前缀的字段供兼容手感使用，`Ori.` 前缀供还原测试版使用。未设置项分别取本入口的默认值。伤害配置使用同一份 `DamageOptions81`。F5 重新读取两类配置，解析失败时保留相应的上一次有效设置。

从仓库根目录在 Windows PowerShell 编译独立工具，输出到当前目录。可在工具内选择已安装的 0.9.31 副本。

```powershell
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /optimize+ /platform:x64 /target:winexe /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll '/out:奥日参数调整.exe' src\Settings\Editor.cs src\Settings\Profile.cs src\Mod\Parameters138.cs src\Mod\DamageOptions81.cs src\Mod\KitValues.cs
```

瞄准、轮盘、商店和独立设置页使用游戏的 `TimeManager.CreateTimeControl`，关闭时释放本次申请的控制实例。测试时应覆盖减速期间进入瞄准、减速先结束、松开或取消、失焦，以及退出时其他暂停仍生效的情况。每次退出后全局速度应与当前其他时间因子一致。

## 0.9.26 动作与本机提取

两个入口共用动作调度。兼容入口的跑图差异集中在移动、跳跃、冲刺、炮弹跳、光剑选招和回弹规则。还原入口仍用 `-ori-motion137` 选择。

完整安装器和升级器都需要编入 [Backwards.cs](src/Extract/Backwards.cs)。该文件从玩家本机的 `sharedassets1.assets`、`resources.assets` 和已提取的 `ori.bin` 读取四段后撤冲刺动画，在本机生成 `run144.bin`。四个源片段与最终文件均有独立校验。新文件随安装收据登记为 `generate`，并纳入启动时校验。0.9.19 至 0.9.25 原地升级时先提取并核对，再替换程序文件。无需自行分发生成文件。

## 0.9.27 空中跳与猛击

[发射逻辑](src/Mod/Bash.cs) 在炮弹跳进入飞行时清除已消耗的空中跳跃次数。二段跳的解锁条件和三段跳碎片仍由移动逻辑判断。瞄准期间取消不触发刷新。冲刺和炮弹跳本身的次数各自独立。

[猛击判定](src/Mod/BashRules71.cs) 区分育母幼体的待命、追击和回收状态。敌方幼体只有在 Control 状态机进入 Chase 后才能作为猛击目标。发光子宫召唤的幼体保持原有行为。

从 0.9.26 升级时，升级器核对已登记的后撤冲刺动作和两个入口、调参工具的版本，保留已验证的 run144.bin。重复执行升级器会验证当前安装。两个入口继续读取同一份四槽存档。

## 0.9.28 血量 MOD 更新

[EnemyHUD80.cs](src/Mod/EnemyHUD80.cs) 从现有的 HealthManager 追踪血量、场景可见性和多首领排布。[OriBars152.cs](src/Mod/OriBars152.cs) 使用一个 RGBA 图集和四张遮罩实现空槽、主条与受伤层。小怪的主条与受伤层分别约用 0.05 秒和 0.20 秒追上当前血量。首领受伤后按游戏时间停留 0.5 秒，再以每秒半条回落。首领光晕可在没有叠加着色器时使用普通 UI 通道。

[meters.py](src/Extract/meters.py) 从玩家本机的 `enemyHealthBar` 和 `genericBossHealthBar` 提取图层、遮罩和粒子帧。首领主条的扰动采用六个采样相位。完整安装的 `generate.py` 和升级器调用同一份脚本，产物 `ori-bars152.bin` 作为 `generate` 登记在安装记录中，两个入口均在启动前检查它。只从 0.9.27 的 DLL 换成新版 DLL 会缺少图集，请先安装或升级。

完整安装器的提取工具中同步更新 `generate.py`、`expected.json` 和 `meters.py`。升级器将其中的 Python 3.12 x64 嵌入式运行时、原 `DLLs` 与 `Lib` 目录、许可证、`reader.py`、`meters.py`、`expected.json` 按原相对路径打包为 ZIP，作为 `reader` 嵌入。工作目录为独立临时目录，运行 `python.exe -B -X utf8 meters.py "<游戏目录>\oriwotw_Data"`。校验图集大小和 SHA-256 后才进行程序文件备份和替换。升级包无需 Node、音效工具或提取后的原作素材。请勿提交提取产物。

## 0.9.29 分级预加载和下劈触墙重置

[AudioWarm155.cs](src/Mod/AudioWarm155.cs) 与 [OriAudio.cs](src/Mod/OriAudio.cs) 在两个入口共用。后台工作只读取索引、样本和转换 PCM。Unity 主线程按帧创建音频片段，优先准备 10 种常用动作，再根据当前地面、可用技能和装备重新安排。每次预加载计划最多包含 40 MiB 浮点 PCM，单个样本不超过 2 MiB。只释放已经移出计划且从未播放的预加载项，已播放的音效仍按原缓存策略管理。未就绪的样本可在首次播放时按需读取。

[WallLanding155.cs](src/Mod/WallLanding155.cs) 只在完全还原入口处理地形侧面接触。角色碰撞体新接触左墙或右墙时，恢复一次光剑下劈的首次回弹。若出招过程中触墙，本次下劈可使用这次机会。单独刷新下劈状态，保持其他招式和空中能力原有的刷新条件。回归时检查持续贴墙、离墙再接触、换侧、撞顶和落地，也检查兼容入口原有连续下劈。

## 0.9.30 猛击、动作衔接和独立安装

[Kit.cs](src/Mod/Kit.cs) 用按下沿打开约 0.50 秒的游戏时间窗口。松键不撤销，持续按住不续期，捕获成功时消耗。暂停、失焦和退出可操作状态会清理等待。[Bash.cs](src/Mod/Bash.cs) 从锁定时起算约 0.30 秒的起手，使用不受游戏暂停影响的界面时间。起手完成后按当前按键状态发射或继续瞄准。炮弹跳单独使用物理计时。测试时区分无目标短按、延迟入圈、超时仍按住、起手内松键和起手后松键。

[输入顺序](src/Mod/InputOrder142.cs)与[连段](src/Mod/Combo144.cs)区分连段启动和独立蓄力。取上一轮已完成的攻击窗口，按进入瞄准的时机开始衰减。空中近战把动画位移的采样与提交分开，空中上剑的抬升事件每次只消费一次。[横锤](src/Mod/Hammer.cs)分开处理地面起手、攻击过渡、空中续击和重力。猛击与炮弹跳在发射时写入初速，后续物理步处理重力和衰减。下砸进入实际下落、炮弹跳和猛击统一触发空中行动刷新，发射炮弹跳仍消耗自身次数。

[施法状态](src/Mod/SpellState133.cs)分别维护槽位、已付费事件、动画采样和跳跃权限。回归覆盖火球瞄准前后按跳、光矛交还控制、哨位换出后只生成一次，以及同一空中动画在连续换招时的时间延续。

[安装器](src/Setup/Install.cs)按清单创建独立副本。已存在的第三方 MOD 或接口痕迹不会单独阻止安装。已由匹配并校验过的接口包提供的程序集从包中安装，保留本体必要文件、版本、组件和独立目标目录检查。回归时比较原目录内容，检查副本未夹带外部 MOD，并核验启动清单和安装记录。

[升级器](src/Update/Profile.cs) 支持 0.9.19 至 0.9.30 一键版。0.9.28 至 0.9.30 保留已验证的 `ori-bars152.bin` 和 `run144.bin`，无需重新提取。0.9.26、0.9.27 补齐血条，更早版本还会补齐后撤冲刺。`--check` 只检查安装目录，确认更新或执行 `--apply` 后才会按需要从本机提取。重复升级当前版本时仅校验。启动清单共 11 项，存档格式及位置保持不变。

## 0.9.31 灵锤、炮弹跳与地刺

[Hammer.cs](src/Mod/Hammer.cs) 在有效的横锤退出时更新空中使用记录，同一连段衔接时保留武器重力乘数。反向重新出第一式会重启该乘数。站地下锤按锤头下方的地形区分命中与落空，使用各自的恢复窗口。脚下接触另外在炮弹跳离地前采样。

[Combo144.cs](src/Mod/Combo144.cs) 把近战连招的发射请求和独立蓄力分开。打开轮盘只保留活跃武器已有的有效炮弹跳请求。换走炮后，连招仍须满足替换窗口、发射资格和资源条件才可重新进入瞄准。未绑定时暂停普通瞄准更新，重新装备、换招、失焦或切场景分别处理。没有新增技巧按键。兼容入口沿用 [Bash.cs](src/Mod/Bash.cs) 的 TravelLaunch104，完全还原入口保留原作的起速和方向加成。

[Motion71.cs](src/Mod/Motion71.cs) 按初代 NailSlash 的下劈判定检查碰撞层和被击中物体上的 NonBouncer.active。无法反弹的地刺不会消耗本次光剑的刷新机会，同时碰到合法目标仍能借力。需要骨钉事件的机关仍走原有交互。
