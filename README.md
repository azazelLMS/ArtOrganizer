# ArtOrganizer（美术整理）

**别再忍受 Windows 看像素图发糊、翻文件夹翻到头大，也不必为了看个图先导半天库了。**

**ArtOrganizer** 是一个**免费、离线、零文件锁**的 Windows 图片与像素动画管理器——双击打开，选你的文件夹，**0.4 秒实时同步，绝不改原图、不占空间、不塞垃圾文件**。

> **[立即下载最新版（Releases）→](https://github.com/azazelLMS/ArtOrganizer/releases)**　｜　独立版双击即用（`62.6 MB`）　·　轻量版仅 **`1.9 MB`**

## 一眼看完它有多好用（实机标注截屏）

### 1. 按颜色找图：点一下，同色素材全出来

![按颜色筛选与主色调色板](./assets/guide-01-color-filter.png)

### 2. 一键查找相关角色：散在各文件夹也能全捞出来

![一键查找相关角色图片](./assets/guide-02-related-character.png)

### 3. 左边分类清爽，粉底一键变透明、亮白查紫边

![左侧分类下拉菜单与智能去底](./assets/guide-03-smart-remove-bg.png)

### 4. GIF / 动画 WebP 直接播，按 Ctrl 定住加网格细看

![动图定格与像素网格放大](./assets/guide-04-pixel-grid-freeze.png)

## 和 Windows 预览 / Eagle 比，强在哪？

| 痛点场景 | Windows 自带预览 | Eagle 等传统素材库 | **ArtOrganizer** |
|---|---|---|---|
| **要不要导库？** | 不用 | 要导入复制，占双倍硬盘 | **不用！直接读原文件夹** |
| **会不会锁住文件？** | 偶尔卡保存 | 独立库管理 | **100% 只读零锁，画图/引擎并行** |
| **像素图 & 动图** | 放大发糊、动图难细看 | 无像素网格/定格审片 | **硬边缘放大 + 单按 `Ctrl` 定格** |
| **按颜色 / 找同角色** | 不支持 | 仅支持按颜色 | **按颜色 + 一键找同角色（含换色）** |
| **价格与联网** | 免费 | 付费买断 | **免费 · 断网秒开 · 可做便携版** |

## 真正省时间的 6 个亮点

- **按颜色找图，快到像作弊**
  筛选栏里「颜色」按钮单独放在顺手的位置。点红出红、点蓝出蓝，还能用取色盘、输色号、屏幕吸管直接吸，拖一下滑块就能调「要多像」。看图时右边自动拆出这张图的主色条——**点一下色条直接搜同色素材，点色号就复制**。

- **散在十几个文件夹的同一个角色，一键全捞出来**
  哪怕文件全叫 `frame-01.png`、`animation.gif` 也没关系。点一下 **「找相关角色」**（或直接按 **`R`**），它会同时看**配色、轮廓形状和名字特征**，把跨目录、跨版本的同角色图一次性抓出来。朝向反了、精灵表和单帧长得不一样都不怕，还能切 **「含换色变体」** 连红/蓝换皮一起找。

- **像素图放大不发糊，去粉底、查紫边一步到位**
  `1× / 2× / 4× / 8×` 全是干净利落的硬边缘，放大 4 倍以上自动叠像素网格。底色一键切**深蓝 / 棋盘格 / 亮白（专治紫边毛刺）/ 纯黑**。遇到带粉底、纯色底的参考图，打开 **「智能去底」** 当场把底变透明对比看——**磁盘原图纹丝不动**。

- **GIF 和动画 WebP 直接播，按一下 `Ctrl` 定住慢慢看**
  不用再开浏览器或 PS 翻帧。播得太快？单按一下 **`Ctrl`** 就停在当前帧，想重播点一下就行。

- **多个文件夹勾上一起看，有新图自动冒出来**
  顶部点开目录列表就能同时勾选多个素材库。你那边画图、开 Unity / Godot 或者跑脚本自动出图，这边约 **0.4 秒**自动刷出来，不卡不锁，还能按**格式 / 排序 / 分组 / 卡片大小 / 底色**分类下拉，清爽不占地。

- **看中哪张，一下定位到文件**
  点一下「定位文件」，Windows 资源管理器直接弹出并高亮选中它，拖进引擎就一下。软件本身完全离线，EXE 旁放个空文件 `portable.flag` 就能拷进 U 盘随身带走。

> **[→ 点这里去 Releases 下载试试（免费，不需要注册）](https://github.com/azazelLMS/ArtOrganizer/releases)**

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
│   │   ├── CharacterFeatureExtractor.cs # 前景去底、精灵表切片与镜像不变 HOG/剪影特征提取
│   │   ├── VisualIndexService.cs   # 视觉特征持久化缓存与后台优先级队列
│   │   ├── RelatedCharacterMatcher.cs # 四维融合相关角色匹配与可解释标签引擎
│   │   ├── ColorPaletteExtractor.cs # OKLab K-Means++ 主色提取（去透明底、像素采样、点缀色保护）
│   │   ├── ColorIndexService.cs    # 色彩索引持久化缓存与后台优先级队列
│   │   ├── ImageHeaderReader.cs    # PNG / GIF / WebP / JPEG 纯字节头与动图帧解析
│   │   ├── ThumbnailService.cs     # 缩略图按需生成与缓存（小像素图与动图直通原图）
│   │   ├── FileWatcherService.cs   # 多根目录防抖目录监听
│   │   ├── FallbackHttpServer.cs   # 无 WebView2 环境下的本机回环降级服务
│   │   ├── AppSettingsStore.cs     # 多库配置与便携模式（portable.flag）存储
│   │   ├── ShellLauncher.cs        # 资源管理器高亮定位与外部链接打开
│   │   └── TextEncodingHelper.cs   # 零锁读取与文件读取重试
│   └── wwwroot/                    # 内嵌单文件前端资源（index.html / styles.css / app.js）
└── tests/MeishuGuanli.Tests/       # xUnit 单元测试与只读回归测试
```

---

## 怎么用？

### 直接下载 EXE（推荐）

去本仓库右侧的 **Releases** 页面下载就行（Windows 10 / 11 64 位）：

- **独立免环境版**（约 `62.6 MB`）：啥都不用装，双击直接开。
- **轻量单文件版**（约 `1.9 MB`）：体积超小，前提是电脑里装了 [.NET 10.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)。

打开后点顶部的 **「添加目录」**，选你平时放素材的文件夹就能直接用了。

### 自己从源码打包

需要 Windows 10 / 11 x64 + [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)：

```powershell
# 1. 克隆仓库
git clone https://github.com/azazelLMS/ArtOrganizer.git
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

想打**免装 .NET 的独立版**，把 `--no-self-contained` 换成 `--self-contained true -p:EnableCompressionInSingleFile=true` 就行。

---

## 常用快捷键

| 按键 | 作用 |
|---|---|
| `Ctrl+F` 或 `/` | 搜文件名、路径或项目名 |
| `R` | 为当前选中的图片一键找相关角色 |
| 单按 `Ctrl` | 停住 / 继续播动图 |
| `F5` | 手动刷新目录 |
| `←` / `→` | 切上一张 / 下一张 |
| `Esc` | 关全屏灯箱 / 收起弹窗 |
| `F` / `0` / `1` / `2` / `4` / `8` | 灯箱里切适应或整数倍放大 |
| `G` | 灯箱里开 / 关像素网格 |

---

## 最近改动

- **新增「一键查找相关角色图片」**：结合配色、轮廓形状和命名特征，支持 4 种模式（综合推荐 / 仅视觉相似 / 含换色变体 / 严格同套）和跨目录筛选，卡片上直接标注相关度和原因。
- **筛选栏整理清爽了**：格式、排序、分组、卡片大小、底色全部统一成整齐的下拉菜单放到左侧，颜色筛选单独留出来。
- **彻底做减法**：去掉了之前累赘的「已登记」「文档视图」和「根目录总览」，打开软件直接进画廊看图，也顺手移除了 `Markdig` 依赖，轻量版瘦身到约 `1.9 MB`。
- **已有功能**：Eagle 风格颜色筛选、主色调色条以图搜色、多目录勾选联合看 + 实时刷新、纯字节头识别动图（GIF / 动画 WebP）、智能去底、亮白查紫边、像素网格、一键定位资源管理器。

---

## 支持作者

如果 **ArtOrganizer（美术整理）** 帮到了你，欢迎请作者喝杯咖啡（微信扫一扫）：

<p align="left">
  <img src="./assets/sponsor-wechat.jpg" alt="微信赞赏" width="220" />
</p>
