# 美术管理 Windows EXE 软件架构与兼容性方案（PLAN）

> 文档状态：待确认（本轮仅调研与规划，未编写代码、未安装依赖、未修改 `D:\meishu max` 任何文件）  
> 工作区：`D:\mei shu guan li\`  
> 目标资产库（默认）：`D:\meishu max\`  
> 调研时间：2026-12-20

---

## 一、需求摘要与本机实测基线

### 1.1 主人核心需求
将原本由 `图片说明.md` / `图片位置清单.txt` 维护的文本美术管理方案搬到 **Windows EXE 桌面软件**中，核心诉求：
- 可视化浏览项目与说明文档，**清晰预览图片与像素动图**；
- **点击任意链接或文件路径，直接打开资源管理器并高亮定位到文件所在地址**；
- 与 `游戏动画` bot 持续产出的 `图片说明.md` 方案**无损兼容、零冲突**；
- **重点防兼容性问题**（中文/空格路径、多格式含动图 WebP、像素不糊、高分屏 DPI、并发占用锁等）。

### 1.2 本机环境与资产库实测基线（2026-12-20 实测）

| 调研维度 | 实测结果 | 对架构的关键影响 |
|---|---|---|
| **操作系统** | Windows 11 家庭版 中文版 64 位（Build 26300） | 原生支持现代桌面特性，但默认 `LongPathsEnabled = 0`（受 260 字符经典限制，需在 Manifest 显式开启 `longPathAware`） |
| **WebView2 Runtime** | **已预装** `159.0.4402.72`（`C:\Program Files (x86)\Microsoft\EdgeWebView\Application`） | 可直接使用系统级 Chromium 内核，无需随 EXE 打包 150 MB 浏览器 |
| **WIC WebP 解码器** | **未安装**（本机无 `Microsoft.WebpImageExtension`，WIC 解码器列表中无 WebP） | 纯 WPF `BitmapImage` / WinForms GDI+ **无法打开 `.webp`**，更无法播放动画 WebP |
| **.NET 工具链** | **已安装** `.NET 10 SDK 10.0.404` + `Microsoft.WindowsDesktop.App 10.0.15` + `Microsoft.AspNetCore.App 10.0.15` | 零新增环境安装即可编译发布原生 WPF / WinForms / ASP.NET 单文件 EXE |
| **Python 工具链** | `Python 3.15.2` + `Pillow 12.3.0` + `PyInstaller 6.22.3`（**无 PySide6/PyQt6**） | Python 3.15 过新，Qt/GUI C 扩展 wheel 与 PyInstaller 打包兼容及杀软误报风险高 |
| **其他工具链** | `Node v22.23.4` / `npm 10.9.9`（曾有缓存损坏）；**未安装 Rust (`rustc`) 与 Go (`go`)** | Electron 过重；Tauri 需额外装 Rust + MSVC 工具链，不划算 |
| **真实资产规模** | `D:\meishu max\` 实测 **637 张图片**：`.png` 589 张、`.gif` **35 个**、`.jpg` 7 张、`.webp` **6 个**（另有 `.mp4` 2、`.mkv` 1） | 远超旧 `图片位置清单.txt`（267 张），必须实时目录扫描，不能依赖过时清单 |
| **WebP 与 GIF 实测** | 全部 6 个 `.webp`（`red-knight\clips\clips\clip-00..05.webp`）均为 **400×400 动画 WebP（4–6 帧）**；GIF 含不均匀打击帧时（如 `150/200/95/130/145/160 ms`） | 渲染引擎必须同时原生支持 **动画 GIF（逐帧独立时延）** 与 **动画 WebP** |
| **路径与隐藏目录** | 含空格与中文路径（`D:\meishu max\`、`图片说明.md`）；当前最长路径 107 字符；存在 `.forge`、`.idle-raw.forge-cli-*`、`.jump-raw.forge-cli-*`、`__pycache__`、`游戏动画-长期记忆` | 必须统一采用非 URL 直拼的安全路径传递机制，并内置可配置的忽略目录规则 |
| **现有 Markdown 现状** | 6 份 `图片说明.md`（根目录 1 + 5 个子项目）+ 5 个未建说明的旧/测试目录；全部 UTF-8（混合 LF 与 CRLF）；存在简写路径语法、无表头表格与历史断链 | 解析器必须宽容处理非标准 Markdown 与简写路径，并对旧目录自动补全元信息 |

---

## 二、技术选型对比与推荐

### 2.1 候选方案横向对比

| 评估维度 | **方案 A（推荐）：.NET 10 WPF + WebView2**（离线静态前端内嵌 EXE） | 方案 B：纯 .NET 10 WPF + SkiaSharp（无 WebView2） | 方案 C：Python 3.15 + PySide6/Tk + PyInstaller | 方案 D：Electron / Tauri | 方案 E：.NET 10 本地 Web 服务 + 系统浏览器 |
|---|---|---|---|---|---|
| **本机工具链就绪度** | **100% 就绪**（.NET 10 + WebView2 已预装） | 需引入 SkiaSharp 原生 DLL | 缺 PySide6；3.15 wheel 风险高 | npm 曾损坏；缺 Rust（Tauri 不可建） | 100% 就绪 |
| **中文与空格路径兼容** | **优**（C# `Path` 原生处理 + ID/Token 传参，零 URL 乱码） | 优 | 中（Tk/PyInstaller 临时路径偶发编码问题） | 优 | 优 |
| **PNG / GIF / JPG / 动画 WebP 支持** | **全格式原生满分**（Chromium 原生播放动画 GIF & 动画 WebP，严格尊重逐帧帧时） | **差/高成本**（本机无 WIC WebP；需手写 GIF 帧合成 + libwebp 动图解码调度器） | 中（Tk 需手工 Pillow 拆帧定时刷新，大 GIF 易卡顿） | 全格式原生 | 全格式原生 |
| **像素风 Nearest-Neighbor 与背景切换** | **优**（CSS `image-rendering: pixelated` + `devicePixelRatio` 整数倍校准 + 任意背景） | 优（Skia `SKFilterMode.Nearest`） | 一般（Tkinter 高 DPI 易糊；PySide 尚可） | 优 | 优 |
| **Markdown 文档渲染体验** | **极佳**（GFM 表格、混排动图、路径芯片交互、点击高亮全部原生 DOM 能力） | **差**（WPF `FlowDocument` 表格宽滚动差、嵌动图卡顿、改造成本高 2–3 倍） | 差（Tk 无现代 Markdown 引擎；PySide 需重型 QWebEngine 体积暴涨） | 极佳 | 极佳 |
| **打包体积（单文件 EXE）** | **~3–5 MB**（依赖本机 .NET 10）或 **~75 MB**（全自包含零依赖） | ~25 MB（含 Skia 原生 DLL）或 ~95 MB（自包含） | 60–150 MB（含 Python 运行时 + Qt/Pillow） | Electron ~150+ MB；Tauri ~10 MB（无法本机编译） | ~3–5 MB |
| **冷启动速度** | **快（0.4–0.9 秒）** | 快（0.3–0.6 秒） | **慢（1.5–4 秒，需解压 `_MEI` 临时目录）** | 较慢（1–2.5 秒） | 快（依赖浏览器启动） |
| **桌面软件体验** | **独立原生窗口**、独立任务栏图标、快捷键、窗体状态记忆 | 独立原生窗口 | 独立窗口 | 独立窗口（高内存） | **弱**（混在浏览器标签页中，易受插件/缓存干扰） |
| **杀毒软件误报风险** | **极低**（标准 .NET PE 结构，无自解压壳） | 极低 | **高**（PyInstaller bootloader 经典高误报） | 低 | 极低 |

### 2.2 推荐架构结论

**强烈推荐方案 A：`.NET 10 WPF + WebView2`（全离线内嵌前端）+ 方案 E 作为无 WebView2 环境的自动降级兜底**。

核心架构设计图：

```
┌───────────────────────────────────────────────────────────────────────┐
│  MeishuGuanli.exe (.NET 10 WPF 原生外壳, Per-Monitor V2 DPI Aware)      │
│                                                                       │
│  ┌──────────────────────────────┐  postMessage / Invoke (JSON RPC)    │
│  │  C# 核心服务层 (零锁只读)      │ ◄─────────────────────────────────┐ │
│  │  • AssetScanner (目录实时扫描) │                                   │ │
│  │  • ImageHeaderReader (毫秒元数据)│                                  │ │
│  │  • MarkdownEngine (Markdig+扩展)│                                  │ │
│  │  • FileWatcherService (防抖监听)│                                  │ │
│  │  • ShellLauncher (SHOpenFolder)│                                   │ │
│  │  • AppStateStore (%LOCALAPPDATA%)│                                 │ │
│  └──────────────┬───────────────┘                                     │ │
│                 │ WebResourceRequested (虚拟域名 https://app.local/)   │ │
│                 │ • /ui/*     → 读取 EXE 内嵌静态前端资源 (零外部文件)   │ │
│                 │ • /asset/*  → FileShare.ReadWrite|Delete 内存流直出  │ │
│                 ▼                                                     │ │
│  ┌──────────────────────────────────────────────────────────────────┐ │ │
│  │  WebView2 视图层 (本机已预装 Edge WebView2 159.0.4402.72)         ├─┘ │
│  │  • 左侧项目树 + 中间文档/画廊双视图 + 右侧像素无糊预览面板          │   │
│  │  • 原生播放 GIF & 动画 WebP，CSS pixelated + DPR 整数倍物理对齐    │   │
│  └──────────────────────────────────────────────────────────────────┘   │
└───────────────────────────────────────────────────────────────────────┘
        │ (只读访问，绝不修改/不锁文件)              │ (读写私有缓存与配置)
        ▼                                          ▼
  D:\meishu max\ (及未来 D:\bao li 等)      %LOCALAPPDATA%\MeishuGuanli\
```

**为什么这套架构能做到「兼容性最好 + 开发维护最稳」？**
1. **彻底解决 WebP / 动图 / 像素渲染三大硬骨头**：Chromium 原生同时支持 `.png` / `.gif`（精确帧时）/ `.jpg` / 静态与动画 `.webp` / `.mp4`，无需在无 WIC 解码器的系统上硬拼第三方 C++ 解码链。
2. **自定义虚拟域内存流服务，彻底杜绝文件锁与路径编码问题**：
   - 不使用 `file:///` 协议（避免空格/中文路径、跨域限制和文件句柄锁定），而是拦截虚拟域名 `https://asset.local/raw?key=<assetId>&v=<mtimeTicks>`；
   - C# 后端使用 `FileShare.ReadWrite | FileShare.Delete` 一次性异步读入内存流返回，**打开 637 张图也绝不占用任何磁盘文件锁**，`游戏动画` bot 随时覆盖写图零冲突。
3. **100% 离线零外部依赖**：前端 HTML/CSS/JS 使用原生轻量 Vanilla JS（或零构建 ES Modules）直接打包为 `.NET EmbeddedResource`，**不依赖本机 npm / Node.js，不加载任何公网 CDN**，断网也能秒开。
4. **双分发模式随时切换**：同一套代码，默认可打包为 **3–5 MB 轻量单文件 EXE**（复用本机 .NET 10 Desktop Runtime），如需要发给其他无 .NET 电脑也可一键 `dotnet publish -p:SelfContained=true` 产出全自包含单文件 EXE。
5. **WebView2 缺失零崩溃兜底**：启动前调用 `CoreWebView2Environment.GetAvailableBrowserVersionString()` 检测；若未来迁移到未装 WebView2 的旧 Win10，自动提示并提供「使用本机默认浏览器打开内置本地服务（`127.0.0.1` 随机端口 + 一次性 Token）」降级模式，共用完全相同的后端与前端 UI。

---

## 三、与 `游戏动画` 文本方案的双向兼容协议

本协议确保软件与 `游戏动画` bot **和平共处、双向可读、绝不互相破坏**。

### 3.1 数据所有权与只读边界（核心红线）
- **资产目录（`D:\meishu max\` 等）由 `游戏动画` bot 主导写入**：软件 MVP 阶段对其保持**100% 只读**，不自动创建、不自动修改、不自动格式化任何 `图片说明.md` 或 `图片位置清单.txt`，也不在资产目录内生成 `.db` / `.cache` 等隐藏垃圾文件。
- **软件私有数据统一隔离存放**：配置（已添加的资产库列表、忽略规则、窗口位置）、缩略图磁盘缓存、本地收藏/标签/备注全部存放在 `%LOCALAPPDATA%\MeishuGuanli\`（支持在 EXE 同目录放置空文件 `portable.flag` 切换便携模式）。

### 3.2 文档编码与格式兼容策略
1. **编码自动探测链**：读取 `.md` / `.txt` 时，先以严格 UTF-8（自动兼容带 BOM 的 `UTF-8-SIG` 与无 BOM UTF-8）解码；若抛出无效字节异常，自动回退 `GB18030`（超集兼容 `GBK`），彻底避免中文乱码。
2. **换行符统一归一化**：读取后内部统一按 `\n` 解析，同时兼容 `deep-blue-map\图片说明.md`（LF）与 `player-crystal\图片说明.md`（CRLF）。
3. **说明文档定位约定**：
   - 子项目说明文件优先查找 `图片说明.md`，兼容历史命名回退查找 `图片说明.txt`（实测根目录总表第 4、12 行仍写有 `图片说明.txt` 字样）。
   - 根目录 `D:\meishu max\图片说明.md` 采用纯文本对齐格式（如 `red-knight-wheel\  单轮沾血齿轮腿追兵...`）：软件专门解析这种 `<目录名>\ <描述>` 行，将其作为左侧项目列表的副标题摘要（尤其是那些尚未建立子目录 `图片说明.md` 的旧项目！）。

### 3.3 `图片说明.md` 内所有路径与链接的宽容解析协议
基于对现有 6 份 `图片说明.md` 的逐行实测，解析器（后端 `Markdig` 管线 + 自定义路径识别后处理器）须同时支持以下 **6 类真实写法**：

| 写法类型 | 实测真实例子 | 解析与交互行为 |
|---|---|---|
| **1. 标准 Markdown 图片** | `![](preview/baoli-scene-final-x4.png)`、`![](sprites/roll-move/animation.gif)`、`![蓄力版母图](raw/shoot-charge-raw.png)` | 按 `.md` 所在目录拼接相对路径（自动 URL-decode 中文与 `%20` 空格），走虚拟域内嵌渲染（像素清晰模式 + 动图原生播放）；点击图片直接打开右侧放大预览，右上角浮现「定位文件」按钮 |
| **2. 标准 Markdown 链接** | `[文本](相对路径)` 或 `https://...` | 本地相对路径转为应用内预览/定位操作；外部 `http/https` 链接（如 `https://github.com/theamusing/perfectPixel`）调用系统默认浏览器打开，不在 WebView2 内跳走 |
| **3. 反引号内联代码路径**（表格与列表主力格式） | `` `sprites/roll-move/wheel-roll-strip-76x56.png` ``、`` `process/apply_perfect_pixel.py` `` | 检测是否命中当前项目内的真实文件/目录：若为图片则渲染为带缩略预览悬浮提示的可点击芯片（单击右侧预览，点定位图标开资源管理器）；若为 `.py`/`.txt`/`.mp4` 等非图片文件，点击定位或默认程序打开 |
| **4. 简写展开路径**（实测高频） | 花括号 `` `kit/platform-{left,mid,right}-raw.png` ``；数字区间 `` `sprites/attack-slash/attack-slash-1..6.png` ``；后缀简写 `` `preview/all-on-map-scythe-x4.png` / `-480x270.png` `` | 解析器按优先级支持花括号展开、整数区间展开、同单元格前驱路径前缀继承；展开后对实际存在的文件全部生成可点击定位芯片 |
| **5. 子目录路径** | `` `sprites/walk/` ``、`` `variants/ice/` `` | 单击切换到画廊视图并过滤到该子目录；提供一键打开该文件夹图标 |
| **6. 绝对路径与历史断链** | `` `D:\bao li\game\Assets\Resources\Art\Player\shoot-instant.png` ``（实测已删除）、`` `D:\meishu max\small-mob\` `` | 存在则正常跳转/定位；若磁盘不存在，渲染为灰色虚线「文件已移动或不存在（历史记录）」标签，绝不报错或破图崩溃 |

> **实测特例容错**：`red-knight-v3\图片说明.md` 第 81–83 行存在**无表头 Markdown 表格**（紧跟图片后直接写 `| 文件 | 尺寸 | ... |` 缺少 `|---|---|` 分隔行）。预处理阶段检测到孤立管道表格块时，自动补齐空表头分隔行，确保表格整洁渲染且单元格内路径全部可点击。

### 3.4 无 `图片说明.md` 旧目录的自动补全机制
针对尚未建立 `图片说明.md` 的 5 个旧/测试目录（`red-knight`、`red-knight-v2`、`small-mob`、`gemini-web-test`、`pursuer-v4`）以及未来刚生成还没来得及写文档的新目录：
1. **默认忽略目录过滤**：默认跳过 `游戏动画-长期记忆`、`__pycache__`、`.git`、`node_modules` 及所有点开头隐藏/缓存目录（实测命中 `.forge`、`.idle-raw.forge-cli-*`、`.jump-raw.forge-cli-*`），界面提供开关可按需临时查看。
2. **毫秒级纯字节头元信息解析**（无需全图解码）：
   - `PNG`：读取前 24 字节 `IHDR` 块获取精准 `Width × Height` 与色彩类型（RGBA/RGB/Indexed）；
   - `GIF`：读取逻辑屏幕描述符获取宽高，扫描 Graphic Control Extension 统计帧数与总时长/是否动图；
   - `JPEG`：扫描 `SOF0/SOF2` 标记段获取宽高；
   - `WebP`：解析 RIFF 容器 `VP8` / `VP8L` / `VP8X`（检测 `ANIM` 标志位与 `ANMF` 帧数）准确区分静态与动画 WebP。
   - **性能预期**：637 张图全量扫描 + 字节头元数据读取仅需 **< 150 ms**，内存占用极低。
3. **自动合成目录摘要卡**：在顶部展示根目录 `图片说明.md` 中该项目的简介 + 自动统计的图片总数、按格式分布、按子目录分组快捷入口，并直接进入网格画廊视图。
4. **文档描述反查关联**：若某张图片在项目 `图片说明.md` 的表格或列表中被提及，后台建立 `相对路径 → 说明文本/尺寸备注/QA标签` 的映射表，在画廊与右侧详情面板中**自动展示它在文档里的用途说明**！

### 3.5 文件变更监听与零锁死并发保障
- **增量监听**：对当前激活的根目录启用 `FileSystemWatcher`（`IncludeSubdirectories = true`，`InternalBufferSize = 65536` 防止一次导出几十帧导致事件丢失），过滤忽略目录后经 **400 ms 防抖合并**触发局部增量刷新（不重置用户当前查看的滚动位置与右侧预览状态）。
- **手动强制刷新**：顶部提供「刷新」按钮与 `F5` 快捷键，作为 `FileSystemWatcher` 的绝对兜底。
- **读写零锁死重试机制**：所有磁盘读取采用 `FileShare.ReadWrite | FileShare.Delete`；若恰好撞上 bot 正在写入/替换同一文件（`IOException`），执行指数短退避（50ms → 150ms → 300ms）重试，绝不中断写入方进程。

### 3.6 文件定位与系统打开协议
用户点击任意文件链接、路径芯片或预览面板操作按钮时，提供 4 项动作：
1. **打开所在位置并高亮选中（默认核心动作）**：
   - **主路径**：调用 Windows 原生 Shell API `SHOpenFolderAndSelectItems`（通过 `ILCreateFromPathW` 传入标准 Unicode 绝对路径）。优势：100% 无视空格/中文/逗号/`&`/`%` 转义陷阱，且**能复用已打开的同一个资源管理器窗口**，不会每点一次就弹出一个新窗口！
   - **兜底路径**：若 Shell API 返回异常，自动回退执行 `explorer.exe /select,"<完整绝对路径>"`（使用 `ProcessStartInfo` 精确转义双引号）。
2. **打开所在文件夹**：直接打开文件父目录（若目标是目录则直接打开该目录）。
3. **默认程序打开**：调用 `ShellExecute`（`UseShellExecute = true`）交由系统关联程序打开（如画图、Aseprite、视频播放器、编辑器等）。
4. **复制路径**：一键复制绝对路径，下拉可扩展「复制相对路径」「复制 Markdown `![](...)`」。

---

## 四、功能范围规划（MVP vs 后续增强）

### 4.1 Phase 1 — MVP（核心闭环，直接替代并全面超越文本方案）

| 区域 | 核心功能 | 细节说明 |
|---|---|---|
| **顶部工具栏** | 资产库切换、全局搜索、快速筛选、刷新 | • 根目录切换下拉（默认 `D:\meishu max\`，支持添加/切换其他目录如 `D:\bao li\`）<br>• 实时搜索：按文件名、子路径、项目名、`图片说明.md` 用途说明模糊检索<br>• 筛选标签：全部 / 仅 PNG / 仅 GIF / 仅 WebP / 仅动图 / 仅 JPG / 仅文档登记图<br>• 手动刷新（F5）+ 忽略隐藏目录开关 |
| **左侧导航栏** | 项目目录树 | • 「根目录总览」（展示 `D:\meishu max\图片说明.md` 总索引与全库统计）<br>• 各项目文件夹节点：显示项目名、图片数徽章、`有说明` / `自动索引` 标记、展开查看子目录树<br>• 右键菜单：在资源管理器中打开该项目目录 |
| **中间主视图** | **文档视图** / **网格画廊视图** 双模切换 | • **文档视图**：高保真渲染 `图片说明.md`，所有内嵌图支持像素清晰显示+动图播放+点击放大，所有表格/列表里的文件路径自动变成可点击定位芯片；无文档项目自动提示并一键切画廊<br>• **网格画廊视图**：虚拟滚动卡片网格，支持 600–5000+ 张图流畅滚动；卡片显示缩略图（小图像素清晰放大、动图角标 `GIF`/`WEBP 动`）、文件名、尺寸 `W×H`、右上角快捷「定位文件」按钮；支持按子目录分组与排序（名称/修改时间/尺寸/大小） |
| **右侧详情预览面板**（支持拖拽调宽 & 全屏灯箱） | 像素风专业预览 + 元信息 + 快捷操作 | • **像素无糊缩放**：`1×` / `2×` / `4×` / `8×` / `适应窗口`，滚轮缩放 + 左键拖拽平移，严格 Nearest-Neighbor（`image-rendering: pixelated` + DPR 校准），缩放 ≥ 4× 可选显示 1px 像素网格线<br>• **背景色一键切换**：深蓝 `#0e2146`（匹配 `bao li` 地图底色）/ 灰白透明棋盘格 / 亮白 `#f5f7fa`（专查品红与紫边残影）/ 纯黑 `#000000`<br>• **动图播放**：GIF 与动画 WebP 原生流畅播放，支持点击重置播放<br>• **元信息卡**：真实宽高（如 `76×56`、`480×270`）、文件体积、格式与动图帧数、修改时间、完整绝对路径、自动反查的 `图片说明.md` 描述摘要<br>• **一键操作区**：`定位文件`（主按钮）、`打开文件夹`、`默认程序打开`、`复制路径` |

### 4.2 Phase 2 — 像素美术质检增强（后续迭代）
- **精灵条带（Sprite Sheet）在线切片预演**：自动识别 `*-strip-92x64.png`、`*-48x32.png`、`*-32.png` 等命名规则或允许手动填入单帧宽高/帧数，直接把横向条带切成实时循环动画播放，支持自定义帧时（ms）、倍速、逐帧步进，并叠加脚底基线（`foot_y`）与 Pivot 十字参考线。
- **品红残边 / 贴边自动质检**：在前端 Canvas 对当前透明图一键扫描品红邻近色像素（复现 `residual_magenta_px` 高亮）与四边触边检测（`touch_edge` 红框提示）。
- **双图 A/B 同步对比**：支持选中两张图并排/卷帘同步缩放拖拽（对比旧版 vs Perfect Pixel 版、16 色 vs 18 色）。
- **关联视频内嵌播放**：直接在预览面板播放少量对比 `.mp4`（如 `all-pursuer-walk-animations.mp4`）。

### 4.3 Phase 3 — 可选管理与导出能力（按需开启）
- **本地标签 / 星标收藏 / 个人备注**：存于 `%LOCALAPPDATA%` 轻量 JSON，不侵入资产目录；支持按收藏/状态（如「已接入游戏」「待重画」「弃用留档」）筛选。
- **一键导出/刷新清单**：显式操作触发导出更新 `图片位置清单.txt`（写入前自动备份旧版），或为尚未建文档的旧目录生成标准 `图片说明.md` 草稿供 `游戏动画` bot 与主人审阅。

---

## 五、已知兼容性风险清单与规避措施

| # | 风险类别 | 具体风险场景（含本机实测证据） | 工程规避措施 |
|---|---|---|---|
| 1 | **字符编码与换行符** | 不同脚本写入的 `.md` / `.txt` 可能混用 UTF-8、UTF-8-SIG、GBK；实测已有 LF 与 CRLF 混存 | 统一实现编码探测读取器（严格 UTF-8/BOM → GB18030 兜底）；解析时统一换行符，零硬编码假定 |
| 2 | **中文路径、含空格路径与特殊字符** | `D:\meishu max\`、`D:\mei shu guan li\`、`图片说明.md`、未来可能出现 `#`、`%`、`&`、括号、逗号等文件名 | 1) 前后端通信不直接拼接 `file://` URL，全部走索引 `assetId` / Base64URL 键映射<br>2) Markdown 解析时先 `Uri.UnescapeDataString` 再规范化路径<br>3) 打开资源管理器优先使用原生 Unicode API `SHOpenFolderAndSelectItems`，彻底绕开命令行转义坑 |
| 3 | **Windows 长路径（MAX_PATH 260 字符）** | 实测本机 `LongPathsEnabled = 0`，当前最长 107 字符，深层项目或导出目录存在触及 260 字符风险 | 在应用 `app.manifest` 显式声明 `<longPathAware>true</longPathAware>`；.NET 10 IO 原生支持超长路径，超过 250 字符时对 Shell 打开调用自动做 `\\?\` 兼容判断与提示 |
| 4 | **WebP 与动画 WebP 解码** | 实测 `red-knight\clips\clips\clip-00..05.webp` 均为 **4–6 帧动画 WebP**，且本机 **无 WIC WebP 解码器** | 采用 WebView2 Chromium 原生解码渲染；后端元数据扫描手写 RIFF/VP8X/ANIM 字节头解析器，不依赖 Windows WIC 或 GDI+ |
| 5 | **GIF 动图帧率与非均匀帧时** | 实测 `red-knight-wheel` 等动画 GIF 具有非均匀节奏帧时（如 `150/200/95/130/145/160 ms`），老旧控件常误用固定帧率或卡帧 | 由 WebView2 Blink 引擎原生按 GIF 每帧 Graphic Control Extension 精确驱动；元数据解析器提取每帧真实时延展示平均/区间 FPS |
| 6 | **高分屏 DPI 缩放与像素发虚** | Windows 125% / 150% / 200% 缩放下，CSS `1px` 对应非整数物理像素，易导致 32×32 小精灵出现像素格粗细不均或模糊 | 1) `app.manifest` 声明 `PerMonitorV2` DPI 感知<br>2) 预览画布读取 `window.devicePixelRatio`，提供「物理整数倍（如 1×/2×/4× 除以 DPR 取真物理像素对齐）」模式 + `image-rendering: pixelated` |
| 7 | **并发文件占用锁** | 软件浏览缩略图或预览大图时，`游戏动画` bot 的 Python 脚本可能同时覆盖生成新图或写 `图片说明.md`，常规文件流会导致 `PermissionError` | 1) 全链路只读打开且强制 `FileShare.ReadWrite \| FileShare.Delete`，读入内存流后立即关闭句柄<br>2) 遇瞬时写锁执行 3 次短退避重试<br>3) `FileSystemWatcher` 400 ms 防抖后再增量重载 |
| 8 | **杀毒软件 / Windows Defender 误报** | PyInstaller 单文件 EXE 因自解压 bootloader 频繁被 Windows Defender / 国产杀软误杀拦截 | 摒弃 PyInstaller，采用微软官方 `.NET 10` 标准工具链编译；优先使用干净的框架依赖单文件发布（无第三方壳） |
| 9 | **Python 3.15 Wheel 与打包风险** | 本机 Python 为极新的 `3.15.2`，未装 PySide6/PyQt6，GUI C 扩展编译及 PyInstaller hooks 兼容性极不可控 | 架构选型直接选用本机已验证就绪的 `.NET 10 SDK 10.0.404`，完全规避 Python 3.15 打包雷区 |
| 10 | **WebView2 运行时缺失或初始化失败** | 若将来拷贝到老旧 Win10 无 WebView2，或 EXE 所在目录无写入权限（默认 `EBWebView` 缓存建在 EXE 旁会失败） | 1) 强制将 `CoreWebView2Environment` 的 `UserDataFolder` 设为 `%LOCALAPPDATA%\MeishuGuanli\WebView2`，与 EXE 所在路径完全解耦（同时解决 `D:\mei shu guan li` 空格目录缓存隐患）<br>2) 启动检测 WebView2 可用性：若缺失则友好提示并提供「自动降级至本机默认浏览器打开内置本地页面」 |
| 11 | **非标准 Markdown 与历史断链** | 实测存在花括号 `{left,mid,right}`、区间 `1..6`、省略前缀 `/ -480x270.png`、无表头表格、已删除的外部路径 | 构建宽容预处理器与路径展开器；任何缺失文件安全降级为灰色断链标记，零白屏、零未捕获异常 |
| 12 | **大图与大数量内存膨胀** | 实测含 `2496×1664`、`2048×2048`、`1920×1080` 大图与 637 张图，画廊全加载原图会占爆内存 | 画廊视图采用 **虚拟滚动（Virtual Scroll）+ 懒加载缩略图端点**（大图缩略图按需生成并缓存于 `%LOCALAPPDATA%`；宽/高 ≤ 256px 的像素小图直接原图输出防二次压缩糊边） |

---

## 六、拟议工程结构与实施里程碑（待批准后启动）

> 以下目录仅作规划展示，当前工作区 `D:\mei shu guan li\` 除本 `PLAN.md` 外保持干净。

```text
D:\mei shu guan li\
├── PLAN.md                              # 本方案文档
├── MeishuGuanli.sln                     # .NET 10 解决方案（批准后创建）
├── src\
│   └── MeishuGuanli\
│       ├── MeishuGuanli.csproj          # net10.0-windows, UseWPF, EmbeddedResource
│       ├── app.manifest                 # PerMonitorV2 DPI + longPathAware
│       ├── App.xaml / MainWindow.xaml   # WPF 原生宿主窗口 + WebView2 容器
│       ├── Core\
│       │   ├── AssetScanner.cs          # 实时目录扫描 + 忽略规则 + 增量更新
│       │   ├── ImageHeaderReader.cs     # 纯字节头解析 PNG/GIF/JPG/WebP 宽高与帧数
│       │   ├── MarkdownService.cs       # Markdig + 路径芯片/简写展开/根目录摘要解析
│       │   ├── FileWatcherService.cs    # FileSystemWatcher + 400ms 防抖
│       │   ├── VirtualAssetServer.cs    # WebResourceRequested 内存流直出 + 缩略图缓存
│       │   ├── FallbackHttpServer.cs    # 无 WebView2 时的本地浏览器降级服务
│       │   ├── ShellLauncher.cs         # SHOpenFolderAndSelectItems + explorer 兜底
│       │   └── AppSettingsStore.cs      # %LOCALAPPDATA% 配置/多库/收藏持久化
│       └── wwwroot\                     # 零构建离线前端（编译为 EmbeddedResource）
│           ├── index.html
│           ├── styles.css               # 深色主题 + pixelated + 棋盘格/深蓝/亮白背景
│           └── app.js                   # 目录树、文档视图、虚拟画廊、像素缩放预览器
└── tests\
    └── MeishuGuanli.Tests\              # 路径解析、简写展开、字节头解码、编码兜底单元测试
```

### 实施与验收步骤（批准后执行）
1. **骨架搭建与基础通信**：初始化 `.NET 10 WPF + WebView2` 项目，配置 `app.manifest`、`UserDataFolder` 与 `WebResourceRequested` 零锁资源管道。
2. **核心引擎与单元测试**：完成扫描器、纯字节头解析（覆盖 PNG/GIF/JPG/动画 WebP）、宽容 Markdown 解析器与 `SHOpenFolderAndSelectItems` 定位器，并在真实 `D:\meishu max\` 637 张图上做只读回归测试。
3. **UI 与像素预览器实现**：完成左侧树 + 文档/画廊双视图 + 右侧 Nearest-Neighbor 像素预览/背景切换/搜索筛选。
4. **真实资产全量兼容验收**：
   - 核验全部 637 张图（含 35 个 GIF、6 个动画 WebP、589 个 PNG、7 个 JPG）加载无报错、动图流畅、无糊边；
   - 核验 6 份 `图片说明.md` 渲染完整，表格内路径、花括号/区间简写、根目录总表链接点击均能精准高亮定位资源管理器；
   - 核验 5 个无文档旧目录自动补全浏览正常；
   - 核验模拟 `游戏动画` bot 同时写入/覆盖图片时零锁死、400 ms 自动刷新无崩溃；
   - 打包单文件 EXE，在独立目录双击冷启动验证。

---

## 七、需要主人拍板的 4 个决策问题

请在进入开发前确认以下 4 项（括号内为推荐默认值，如无异议可直接回复「按推荐方案执行」）：

1. **【决策 1】技术路线与 EXE 打包形态**
   - 确认采用 **`.NET 10 WPF + WebView2`** 方案；
   - 发布形态选择：
     - **A（推荐）**：轻量单文件 EXE（约 **3–5 MB**，复用本机已装的 .NET 10 + Windows 11 自带 WebView2，秒开、体积最小）；
     - **B**：全自包含单文件 EXE（约 **75 MB**，拷到没装 .NET 的其他 Windows 电脑也能直接双击运行）；
     - **C**：构建脚本同时支持 A 和 B，日常用 A，需要拷给别人时一键出 B。

2. **【决策 2】默认资产目录与排除规则**
   - 默认打开 `D:\meishu max\`，是否希望同时在界面预置 **`D:\bao li\`**（或其美术子目录）作为第二个可一键切换的库，还是仅默认 `D:\meishu max\` 并提供「+ 添加目录」按钮自行添加？
   - 默认忽略 `游戏动画-长期记忆`、`.forge`、`.idle-raw.forge-cli-*`、`.jump-raw.forge-cli-*`、`__pycache__`、`.git` 等非美术/缓存目录（界面保留「显示隐藏目录」开关），是否同意？

3. **【决策 3】对 `图片说明.md` / `图片位置清单.txt` 的读写边界**
   - **A（推荐）**：MVP 保持对 `D:\meishu max\` **严格只读**（完全由 `游戏动画` bot 维护 Markdown，软件绝不改坏或冲突），个人收藏/缓存存在 `%LOCALAPPDATA%`；
   - **B**：希望在软件里能直接在线编辑保存 `图片说明.md`，或提供「一键刷新导出 `图片位置清单.txt`」按钮。

4. **【决策 4】像素质检进阶功能是否放进 MVP**
   - MVP 已标配：文档/画廊双视图 + Nearest-Neighbor 整数倍像素缩放 + GIF/动画 WebP 播放 + 深蓝/棋盘格/亮白背景切换 + 点击链接直接打开定位文件；
   - 「**精灵条带（Sprite Sheet）在线切片动画播放**」和「**品红残边自动高亮检测**」是放到 **Phase 2**（先快速交付稳定的 MVP 试用），还是希望在 **Phase 1（MVP）** 一并实现？
