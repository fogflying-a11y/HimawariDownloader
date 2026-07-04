# Himawari Downloader

## 简介

Himawari Downloader 是一个独立工具，用于从 Cloudinary 缓存中批量下载 Himawari 卫星瓦片，并按时间顺序拼接成 JPG 图片序列，呈现地球自转动态。

同时支持查看和管理 Cloudinary 上的缓存资源，可批量删除释放存储空间。

## 与 EarthLiveSharp 的关系

```
EarthLiveSharp (CDN 模式)
        │
        │  请求瓦片图片
        ▼
   Cloudinary (fetch 缓存)
        │
        │  首次请求时缓存
        ▼
  himawari.asia (原始卫星数据)
```

1. **EarthLiveSharp** 以 CDN 模式运行时，会请求 `https://res.cloudinary.com/{cloud_name}/image/fetch/...`
2. **Cloudinary** 首次收到请求后，从 `himawari.asia` 抓取并缓存瓦片
3. 后续请求直接从 Cloudinary CDN 返回，速度更快
4. **Himawari Downloader** 通过 Cloudinary Admin API 列出这些缓存资源，批量下载并拼接

## 功能

### 下载拼接
- 通过 Admin API 获取 Cloudinary 上所有已缓存的 Himawari 瓦片
- 按日期分组，按 10 分钟时间粒度排序（00:00 ~ 23:50）
- 选择日期后批量下载，自动拼接为 550×N 的完整卫星图
- 输出命名：`HH_mm.jpg`（如 `00_00.jpg`, `14_50.jpg`）
- 支持 JPG 质量可调（10%~100%）

### 资源管理
- 查看 Cloudinary 上缓存的资源列表
- 按日期浏览，显示每组瓦片完整性
- 批量删除选中的缓存资源，释放 Cloudinary 存储空间

## 配置要求

### Cloudinary 账号
从 Cloudinary Dashboard 获取：
- **Cloud Name**：如 `abc123xyz`
- **API Key**：如 `4**********98`
- **API Secret**：如 `ab*************************z`

### 使用步骤

1. 打开程序，填写 Cloud Name、API Key、API Secret
2. 点击「加载资源列表」
3. 左侧选择日期，右侧勾选要下载的时间戳
4. 设置输出路径和 JPG 质量
5. 点击「下载并拼接选中项」

### 输出示例

```
E:\images\
└── 2026-06-28\
    ├── 00_00.jpg   ← 00:00 UTC
    ├── 00_10.jpg   ← 00:10 UTC
    ├── 00_20.jpg   ← 00:20 UTC
    │   ...
    ├── 23_40.jpg   ← 23:40 UTC
    └── 23_50.jpg   ← 23:50 UTC
```

将这一天的 JPG 序列用任何视频编辑工具（如 FFmpeg）合成为动画，即可看到地球自转过程。

## 管理 Cloudinary 缓存

### 为什么需要清理缓存

Cloudinary fetch 模式缓存的资源会占用存储空间和流量配额。长时间运行 EarthLiveSharp 会积累大量历史瓦片缓存。

### 清理步骤

1. 打开 Himawari Downloader
2. 加载资源列表
3. 选择要清理的日期
4. 勾选对应时间戳（或点击「全选」）
5. 点击「删除选中」
6. 确认删除

删除后 Cloudinary 上的缓存被清除，但下次 EarthLiveSharp 请求相同瓦片时会重新缓存。

### 注意事项

- 删除操作不可撤销
- 只删除 Cloudinary 上的缓存，不影响 himawari.asia 原始数据
- 本地已下载的 JPG 文件不会被删除

## 技术说明

- 瓦片尺寸：550×550 像素
- 网格配置：4×4（2200×2200）
- 时间粒度：10 分钟
- 一天理论最大 144 张完整图片
- 输出格式：JPG（默认质量 90%）

## 独立项目

本程序与 EarthLiveSharp 完全独立，不共享代码，不影响 EarthLiveSharp 的任何功能。
