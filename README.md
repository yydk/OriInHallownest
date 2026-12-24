# 小精灵 · Ori in Hallownest

以奥日的身姿探索初代《空洞骑士》。用精灵之刃迎击敌人，借一枚飞来的孢子猛击起跳，或在长椅上换一身颜色，再回到圣巢的雨中。

**[下载 Windows 版](https://github.com/yydk/OriInHallownest/releases/latest)**　·　[报告问题](https://github.com/yydk/OriInHallownest/issues)

这是免费、非官方的中文 MOD。下载发布页 Assets 里的 `OriInHallownest-0.9.13-Windows-x64.zip`。GitHub 自动生成的 Source code 压缩包仅含仓库文档。

## 第一次安装

需要自己安装 Windows 64 位初代《空洞骑士》和版本匹配的 Modding API。奥日运行资源已随包提供，无需在电脑上另装或启动《奥日与精灵意志》。推荐使用独立的游戏副本，先单独启用这个 MOD。

| 项目 | 当前支持情况 |
| --- | --- |
| 本体最低版本 | 1.5.78.11833，已在此版本配合 [Modding API 77](https://github.com/hk-modding/api/releases/tag/1.5.78.11833-77) 测试 |
| 更新版本 | [1.5.12620](https://steamdb.info/patchnotes/22525154/) 和 [API 78 预发布版](https://github.com/hk-modding/api/releases/tag/1.5.12620-78) 尚未验证。请勿把 API 77 的文件覆盖到新版游戏上 |
| 画面 | Windows x64、Direct3D 11。完整光效需要 Shader Model 5、至少 4 个同时渲染目标和 ARGBHalf 支持 |
| 其他平台 | 尚未验证 Linux、Steam Deck 和 macOS |

1. 退出游戏。找到含 `hollow_knight.exe` 的游戏文件夹。在 Steam 库右键游戏，选「管理 → 浏览本地文件」即可找到它。
2. 已装匹配的 Modding API 就跳到下一步。第一次装 MOD 可用 [Lumafly](https://github.com/TheMulhima/Lumafly) 选择游戏目录并安装、启用匹配的 API。使用独立副本时确认工具选中了副本。先启动一次，确认 API 已加载，再退出游戏。
3. 解压下载好的 ZIP。把整个 **OriInHallownest** 文件夹复制到游戏的 `hollow_knight_Data\Managed\Mods\` 中。保留里面的 `portable.flag` 和所有资源。
4. 正常打开游戏，标题下方出现「小精灵」就安装成功了。选「开始游戏 → 新游戏 → 模式」。已有「小精灵」存档的玩家可以直接继续。

正确的文件位置如下。

```text
hollow_knight_Data
└─ Managed
   └─ Mods
      └─ OriInHallownest
         ├─ OriInHallownest.dll
         ├─ portable.flag
         ├─ Moon45.native
         ├─ ori.bin
         └─ 其余随包文件
```

没有副标题时先退出游戏，检查 API 是否加载、文件夹是否多套一层、下载的是否为 Windows 运行包。请先确认存档页上方显示「小精灵 · 选择存档」，再开始游戏。

## 选择旅程

| 模式 | 起点 |
| --- | --- |
| 简单 | 全能力，初始 10 生命、5 能量，碎片沿途收集 |
| 普通 | 目前与简单模式相同，单独的数值平衡尚未加入 |
| 困难 | 成长旅程，击败初遇的大黄蜂后找回二段跳、猛击和冲刺。王后驿站给羽毛，帝王之翼给三段跳碎片 |

三个选项都从故事开头出发，均可复活。使用原作的模式选择界面，钢魂与寻神者的特殊规则保持关闭。

## 操作

按 **Esc → 选项 → 奥日操作设置** 或在自由行动时按 **F12** 切换预设和改键。「辅助瞄准」可以在选项里单独关闭。鼠标移动或右摇杆可以手动瞄准。

| 动作 | 键鼠 | 方向键 | Xbox 手柄 |
| --- | --- | --- | --- |
| 移动、跳跃 | WASD、空格 | 方向键、Z | 左摇杆、A |
| 三个技能 | 左键、E、R | X、A、S | X、Y、B |
| 猛击、冲刺、滑翔 | 右键、Ctrl、Shift | D、C、F | LT、RT、RB |
| 技能轮盘 | 按住 Q | 按住 Q | 按住 LB |
| 梦之钉 | G | W | 按下右摇杆 |
| 物品栏、地图 | I、Tab | I、Tab | 十字键左、右 |

按住轮盘键，选中技能后按要绑定的技能键。坐在长椅上打开物品栏，翻页可换碎片和颜色。

## 存档、更新与卸载

- 四个槽供「小精灵」单独使用。首次游玩请开新档，原版存档不会出现在这里，MOD 进度也不会写回原版。尚不支持导入原版进度或跨设备自动同步。
- **进度和复活位置分开记录。** 拿到物品、打开近路或击败首领后，等事件完成，就可以从暂停菜单正常退出。下次继续时，已经获得的物品和完成的事件仍然有效。
- 坐长椅会更新复活位置。继续游戏或死亡后通常回到最近的长椅，部分剧情会改用指定位置。比如打完收藏家再退出，重进后会回到复活点，收藏家仍然已被击败。
- 结束游玩时，请从暂停菜单退出并等待主菜单出现。强制结束进程可能丢失尚未写盘的进度。清空某个槽会把该槽移入 `Archived`，方便误操作后找回。
- 按 Win + R，输入 `%LOCALAPPDATA%\OriInHallownest\Saves` 即可找到独立存档。迁移到另一台电脑时，在游戏关闭期间备份整个 Saves 文件夹。
- 更新前先退出游戏，保留自定义的 `controls93.cfg`、`aim94.cfg` 和 `tuning.txt`，再用新版完整替换 `Mods\OriInHallownest` 中的运行文件。0.9.13 同时更新了渲染器和资源包，单独更换 DLL 会导致演出异常。
- 卸载只需在游戏关闭时删除 `Mods\OriInHallownest` 文件夹。再次启动即可看到原版存档。Modding API 和其他模组仍会保留。重新装回此 MOD 后，原来的独立槽可以继续使用。

## 反馈

请描述游戏与 API 版本、所在区域、所选模式、操作方式和触发步骤。如果附日志，请先移除个人路径和账号信息。无需上传私人存档。

本项目免费提供。仓库用于发布运行包、安装说明和问题跟踪。包中不含《空洞骑士》游戏本体及 Modding API。游戏名称及相关素材归各自权利人所有。
