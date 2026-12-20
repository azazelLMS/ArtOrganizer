# ArtOrganizer（美术整理）— All-in-One Art Asset Manager

**ArtOrganizer（美术整理）** 是一款专为像素风与独立游戏美术资产打造的 **Windows 离线只读审片与管理工具**（WPF + WebView2 + .NET 10），零文件锁、零写入污染，支持同时浏览多套美术资产库、`图片说明.md` 文档与动图精灵表。

## 功能演示

![ArtOrganizer 功能演示](./assets/demo-preview.gif)

- ▶ [在线查看 1080p 高清演示视频（1920×1080 · 30fps · 46s · 含配音与音效）](./assets/ArtOrganizer-demo-1080p.mp4)

## 功能介绍

打开即用，不用建库、不改原文件，一站式搞定游戏美术与像素动画的**浏览、查错、播动图、找文件**：

| 功能 | 能帮你做什么 |
|---|---|
| **多目录联合显示与实时监听** | 顶栏勾选即可**同时显示多个资产库根目录**，支持「全部显示 / 仅看 / 添加目录」与无碰撞合并索引；任意目录新增/覆盖图片约 `0.4 秒` 自动刷新，不锁文件 |
| **Eagle 风格颜色筛选 & 以图搜色** | 筛选栏「颜色」弹出面板支持 **16 预设色 + HSV 取色 + HEX + 屏幕吸管 + 50%～95% 相似度滑块**；右侧检视面板展示 6 主色比例条，点色条一键筛同色、点色值复制 HEX |
| **网格画廊 + 极速筛选** | 按 `PNG / GIF / WebP / 仅动图 / JPG / 已登记` 与主色调 AND 叠加过滤，支持关键词模糊搜、色彩匹配度排序、子目录分组与卡片密度切换 |
| **动图原生播放 + 逐帧暂停** | 直接读文件头识别 **GIF（含非均匀帧时）** 与 **动画 WebP**（免装扩展）；单按 **`Ctrl`** 随时冻结当前帧细看 |
| **像素无糊放大 + 像素网格** | 严格 Nearest-Neighbor `1× / 2× / 4× / 8× / 适应` 缩放，支持高分屏 `DPR` 整数倍对齐与 `≥ 4×` 1px 网格线 |
| **智能去底 & 四色背景审片** | 一键切换**深蓝 / 棋盘格 / 亮白（专查紫边）/ 纯黑**；带纯色外底的母图可实时 Flood-Fill 去底不挖空、不改原图 |
| **Markdown 文档视图** | 直接渲染项目里的 `图片说明.md`，图文混排、悬停预览路径芯片、自动修复简写路径并提示历史断链 |
| **一键定位资源管理器** | 点击任意卡片或路径，调用 Windows 原生接口复用窗口精准高亮选中文件，拖进 Unity / Godot 只需一下 |
| **全离线 · 零环境负担** | 前端完全内嵌进 EXE，断网秒开；放一个空文件 `portable.flag` 即可变便携版，无 WebView2 自动降级浏览器 |

---

## 核心特性

- **100% 只读、零文件锁**：所有图片与文档均采用 `FileShare.ReadWrite | FileShare.Delete` 共享只读访问，绝不修改、移动或占用资产目录中的文件，方便与外部画图工具、游戏引擎（Unity / Godot）或自动化出图脚本并行工作。
- **多资产库联合显示与实时刷新**：支持同时勾选挂载多个资产库根目录共同浏览（无碰撞 `ProjectKey` 与资产 ID，联合总览分段渲染多库 `图片说明.md`）；内置多根目录 `400 ms` 防抖监听器，新增、覆盖或删除文件时自动同步视图，自动忽略 `.git`、`__pycache__`、`node_modules` 等缓存目录（可一键切换显示隐藏目录）。
- **Eagle 风格颜色筛选与主色调色板**：
  - **OKLab 色彩提取与持久化缓存**：采用 OKLab 色彩空间加权 K-Means++ 提取每张图最多 6 个主色及占比（自动忽略 `Alpha < 128` 透明底，≤256px 像素图整数步长采样避免混色，保护小面积高饱和点缀色），索引缓存在本地单文件 `color-index-v1.json` 中不污染资产目录；后台低并发渐进索引并优先处理当前浏览项目，WebP 缺少 WIC 解码器时由前端 Canvas 自动兜底回写。
  - **快选 + 精调 + 以图搜色**：支持 16 预设主色、HSV 取色区、色相条、HEX 输入、屏幕吸管（`EyeDropper`）及 `50%～95%` 相似度容差滑块，开启后自动按色彩匹配度排序并显示匹配度徽章（对黑白灰与高饱和色做防串色保护）；右侧检视面板展示按占比排列的主色条与色值芯片，**点色条筛同色、单击色值复制 HEX（双击筛同色）**。
- **纯字节头格式识别与动图解析**：不依赖文件扩展名，直接通过二进制魔数识别 `PNG`、`GIF`、`WEBP`（含动画 WebP `VP8X` / `ANMF` 帧数与帧时）、`JPG`，准确读取尺寸、色彩类型、帧数与时长，并能识别后缀伪装文件。
- **双模主视图（文档视图 + 网格画廊）**：
  - **文档视图**：离线渲染根目录及各子项目的 `图片说明.md`（支持 UTF-8 / UTF-8-SIG / GB18030 自动解码），内置路径芯片解析、大括号展开（如 `{left,mid,right}` 与笛卡尔组合）、整数范围展开（`1..6`）、后缀简写与无表头表格修复，悬停预览缩略图、断链安全提示不崩溃。
  - **网格画廊**：支持按格式 / 动图 / 已登记状态筛选，支持按名称、修改时间、像素尺寸、文件体积排序与子目录分组，无文档的历史项目同样自动扫描纳入。
- **像素级检视面板与全屏灯箱**：
  - 严格 `Nearest-Neighbor` 无模糊缩放（`适应` / `1×` / `2×` / `4×` / `8×` + 滚轮缩放 + 拖拽平移）、高分屏整数物理像素 `DPR` 对齐、`≥ 4×` 叠加 `1px` 像素网格。
  - **智能去底（柔 / 中 / 强）**：针对带纯色底的参考图/预览图自动执行四边 Flood-Fill 去底与轻量去紫边；原生透明图自动识别不误伤，可随时切回原图对比。
  - **动图逐帧定格**：单按 `Ctrl`（不误触 `Ctrl+F` 等组合键）即可暂停/继续当前播放帧，支持 `重播` 及四色舞台背景（深蓝 / 棋盘格 / 亮白查紫边 / 纯黑查发光）。
  - **一键定位与路径复制**：支持在 Windows 资源管理器中高亮选中文件、打开所在目录、默认程序打开，以及复制绝对路径 / 项目相对路径 / Markdown 引用。
- **WebView2 自动降级保护**：优先在原生无边框暗色窗体中以 WebView2 虚拟域（`https://app.local/`）离线运行；若本机缺少 WebView2 Runtime，自动回落至带鉴权令牌的 `127.0.0.1` 本地回环服务并在默认浏览器中打开。

---

## 架构概览

```text
MeishuGuanli.sln
├── src/MeishuGuanli/
│   ├── MainWindow.xaml(.cs)        # WPF 原生无边框窗口、DWM 暗色圆角适配、WebView2 宿主与窗口 RPC
│   ├── Assets/MeishuGuanli.ico     # 多分辨率应用图标（16/24/32/48/64/128/256 px RGBA）
│   ├── Core/
│   │   ├── AssetAppController.cs   # 应用主控制器与前后端 JSON-RPC 分发
│   │   ├── AssetScanner.cs         # 只读多目录联合扫描、忽略规则与项目聚合
│   │   ├── ColorPaletteExtractor.cs # OKLab K-Means++ 主色提取（去透明底、像素采样、点缀色保护）
│   │   ├── ColorIndexService.cs    # 色彩索引持久化缓存与后台优先级队列
│   │   ├── ImageHeaderReader.cs    # PNG / GIF / WebP / JPEG 纯字节头与动图帧解析
│   │   ├── MarkdownService.cs      # Markdig 渲染、路径芯片展开与断链安全处理
│   │   ├── ThumbnailService.cs     # 缩略图按需生成与缓存（小像素图与动图直通原图）
│   │   ├── FileWatcherService.cs   # 多根目录防抖目录监听
│   │   ├── FallbackHttpServer.cs   # 无 WebView2 环境下的本机回环降级服务
│   │   ├── AppSettingsStore.cs     # 多库配置与便携模式（portable.flag）存储
│   │   ├── ShellLauncher.cs        # 资源管理器高亮定位与外部链接打开
│   │   └── TextEncodingHelper.cs   # 零锁读取与 UTF-8 / GB18030 编码检测
│   └── wwwroot/                    # 内嵌单文件前端资源（index.html / styles.css / app.js）
└── tests/MeishuGuanli.Tests/       # xUnit 单元测试与只读回归测试
```

---

## 快速开始

### 方式一：直接下载 Release 单文件 EXE（推荐）

1. 前往本仓库的 **Releases** 页面下载 `MeishuGuanli.exe`（轻量单文件版，约 2.3 MB）。
2. **运行环境要求（Windows 10 / 11 x64）**：
   - [.NET 10.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)（轻量单文件版依赖系统已安装的 .NET 10 桌面运行时）。
   - **Microsoft Edge WebView2 Runtime**（Windows 11 默认内置；未安装时软件会自动启用本地浏览器降级模式，依然可用全部功能）。
3. 双击运行 `MeishuGuanli.exe`，在顶部命令栏点击 **「添加目录」** 选择任意本地美术资产文件夹即可开始浏览。

#### 配置与缓存存储（便携模式 `portable.flag`）

- **默认模式**：配置（`settings.json`）、缩略图缓存与 WebView2 用户数据保存在 `%LOCALAPPDATA%\MeishuGuanli\`，不会污染资产目录。
- **便携模式**：在 `MeishuGuanli.exe` 同目录下新建一个空文件 **`portable.flag`**，软件将自动把全部配置与缓存改存在 EXE 同级的 `Data\` 目录中，适合随 U 盘或云盘目录整体携带。

---

### 方式二：从源码构建与发布

前置环境：Windows 10 / 11 x64 + [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

```powershell
# 1. 克隆仓库
git clone https://github.com/<your-username>/ArtOrganizer.git
cd ArtOrganizer

# 2. 编译解决方案
dotnet build MeishuGuanli.sln

# 3. 运行单元测试
dotnet test MeishuGuanli.sln

# 4. 发布轻量单文件 EXE（依赖系统 .NET 10 Desktop Runtime）
dotnet publish src/MeishuGuanli/MeishuGuanli.csproj `
  -c Release -r win-x64 --no-self-contained `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:DebugType=none -p:DebugSymbols=false `
  -p:AllowedReferenceRelatedFileExtensions=none `
  -o dist
```

如需打包**无需预装 .NET 运行时的独立自包含单文件版**，可将 `--no-self-contained` 替换为 `--self-contained true`。

---

## 常用快捷键

| 快捷键 | 作用 |
|---|---|
| `Ctrl+F` 或 `/` | 聚焦搜索框（按文件名、路径、项目名或文档说明检索） |
| 单按 `Ctrl` | 暂停 / 继续当前动图（定格当前帧，不误触组合键） |
| `F5` | 手动刷新并重新扫描当前资产库 |
| `←` / `→` | 切换上一张 / 下一张图片 |
| `Esc` | 关闭全屏灯箱 / 收起弹出菜单 |
| `F` / `0` / `1` / `2` / `4` / `8` | 灯箱内一键切换适应或整数倍缩放 |
| `G` | 灯箱内开/关像素网格线 |

---

## 文档导航

- **[使用教学.md](./使用教学.md)**：三栏界面详解、像素去底与查紫边技巧、全屏灯箱与高频工作流指南。
- **[PLAN.md](./PLAN.md)**：架构设计说明、技术选型与功能规格。

---

## 更新日志

### v1.1.0（2026-12-20）
- **新增：Eagle 风格颜色筛选与主色调色板**
  - 筛选栏新增 **「颜色」** 按钮与选色弹出面板：支持 16 个预设主色、自定义 HSV 选色区、色相条、HEX 输入、屏幕吸管（`EyeDropper`）以及 `50%～95%` 实时相似度容差滑块。
  - 新增 **OKLab 加权 K-Means++ 色彩提取引擎**（最多 6 个主色及占比）：自动跳过 `Alpha < 128` 透明底像素、小尺寸像素图采用整数步长采样避免混色、保护小面积高饱和点缀色；缺少系统 WIC WebP 解码器时由前端 Canvas 自动兜底提取并回写缓存。
  - 新增 **持久化色彩缓存与后台渐进索引**：缓存键基于 `路径 + 修改时间 + 文件大小`，落盘至本地缓存目录（不写入资产目录）；启动扫描零阻塞，后台按当前浏览项目优先插队索引并实时推送进度。
  - 新增 **「按色彩匹配」排序与匹配度徽章**：开启颜色筛选时自动切换色彩匹配度排序（清除后恢复原排序），并对黑白灰与高饱和色做防串色保护；可与格式筛选、关键词搜索、目录树 AND 叠加。
  - 右侧检视面板新增 **「主色调」比例色条与色值芯片**：点色条一键以图搜色，单击色值芯片复制 HEX（双击筛同色）。
- **新增：多资产目录联合显示与并行监听**
  - 顶栏资产库选择器升级为**多选弹出面板**，勾选即可同时显示多个资产库根目录，支持「全部显示」「仅看」单目录及安全移除（不删除磁盘文件）。
  - 后端支持多根目录联合扫描与无碰撞项目键 / 资产 ID，左侧项目树按根目录分区展示，联合总览支持分段渲染多库 `图片说明.md`。
  - 文件监听器升级为多根目录并行监听（400ms 防抖），任意已挂载目录变更均自动增量刷新。
- **测试**：新增 `ColorIndexTests`（6 项）与 `MultiLibraryTests`，全量单元测试共 **31/31 通过**。

---

## 支持作者

如果 **ArtOrganizer（美术整理）** 帮到了你，欢迎请作者喝杯咖啡（微信扫一扫）：

<p align="left">
  <img src="./assets/sponsor-wechat.jpg" alt="微信赞赏" width="220" />
</p>
