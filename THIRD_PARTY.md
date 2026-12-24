# 第三方组件与原作内容

[MIT 许可](LICENSE) 适用于本仓库由项目作者拥有权利的原创代码。游戏名称、角色、素材、原作数据、第三方接口与工具分别归原权利人，其使用条件各自适用。作者对这些内容不作额外授权。奥日×空洞是非官方免费社区项目，与游戏开发商及发行商没有隶属关系。

## 原作与本机提取

- [Hollow Knight](https://store.steampowered.com/app/367520/) 为 Team Cherry 的游戏。安装器只在独立副本中进行安装。
- [Ori and the Will of the Wisps](https://store.steampowered.com/app/1057090/) 由 Moon Studios 开发。玩家须自行安装 Steam 游戏。转换器在本机读取角色、动画、音效、素材、着色器和贴图。预处理的特效编排与拾取特效用于适配显示。
- 资源映射参考了 [Ori 社区接口项目](https://github.com/ori-community/wotw-rando-client) 的字段与枚举。本项目没有包含完整的随机化游戏客户端。

## 可选的离线依赖

发布页保留下面两份上游项目公开发布的原始 ZIP，文件名和 SHA-256 均与对应发布一致。它们分别遵循上游许可。联网安装时从上游取得，安装器会优先检查同目录的同名文件。

| 包 | 上游与对应源码 | SHA-256 |
| --- | --- | --- |
| moddingapi.v78.windows.zip | [Modding API 78 发布页](https://github.com/hk-modding/api/releases/tag/1.5.12620-78) · [代码](https://github.com/hk-modding/api/tree/1.5.12620-78) · [许可](notices/API.txt) | `2215288bdff23f2cd5df4df1af81da09238c67bef4318ea61bc132523d19b4f0` |
| vgmstream-win64.zip | [vgmstream r2168 发布页](https://github.com/vgmstream/vgmstream/releases/tag/r2168) · [代码与构建说明](https://github.com/vgmstream/vgmstream/tree/r2168) · [许可](notices/vgmstream.txt) | `692d45070852a35c1fa42726aa3c9de528e44eec925d37d99b1074256b99a229` |

vgmstream 原包另含动态链接的编解码库，相关项目包括 [FFmpeg](https://ffmpeg.org/)、[Xiph.Org](https://www.xiph.org/) 和 [mpg123](https://www.mpg123.de/)。各组件许可及对应依赖请参阅上游分发与构建信息。

## 随安装器提供的工具

转换使用 [Python](https://www.python.org/)、[NumPy](https://numpy.org/)、[UnityPy](https://github.com/K0lb3/UnityPy)、[Pillow](https://python-pillow.org/)、[Node.js](https://nodejs.org/)、[three.js](https://threejs.org/) 与贴图、压缩格式支持库。所附运行环境与库的许可文本保存在安装后的 `Game\ThirdParty.txt` 内。
