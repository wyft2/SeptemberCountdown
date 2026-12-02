# 九月倒计时

Windows 桌面倒计时，v2.3 重新设计了检查更新体验：检查结果和下载进度都使用软件内独立弹窗，下载完成后自动打开安装包，不再跳转浏览器；同时修复纯透明模式的位置记忆。保留 v2.1 的 3D 体积星云、9 种星云随机过渡、独立设置窗口和彻底无边框纯透明模式。

## v2.3 更新内容

- **独立更新弹窗**：发现新版本、已是最新版本、检查失败都不再使用 Windows 自带 MessageBox，统一使用深色玻璃风格的软件内弹窗。
- **软件内下载更新**：点击“确定更新”后直接在当前软件内下载安装包，显示下载进度、速度和已下载大小；下载完成后自动打开安装包。
- **下载失败处理**：可在弹窗内重试，不跳转浏览器。
- **位置记忆修复**：纯透明模式使用自适应紧凑尺寸时，关闭前的位置现在会正确保存和恢复。
- **新图标与安装界面**：更换为星环/星芒图标，不再使用数字 9；安装包使用独立设计的安装界面。

## 下载与安装

运行安装包即可安装，不需要管理员权限；更新时运行新安装包覆盖安装。

请到 [Releases](https://github.com/wyft2/SeptemberCountdown/releases/latest) 下载最新的 Windows 版本。

国内网络如果访问 GitHub Releases 困难，可以使用 gh-proxy 代理下载安装包：

- [SeptemberCountdown_v2.3.0_Setup.exe](https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.3.0/SeptemberCountdown_v2.3.0_Setup.exe)

## 检查更新

程序会从本仓库读取 `version.json`：

```json
{
  "version": "2.3.0",
  "url": "https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.3.0/SeptemberCountdown_v2.3.0_Setup.exe",
  "page": "https://github.com/wyft2/SeptemberCountdown/releases/latest",
  "notes": "九月倒计时 v2.3.0：独立更新弹窗、软件内下载进度、自动打开安装包，并修复位置记忆。"
}
```

国内网络下，程序会自动尝试 GitHub、jsDelivr、Fastly、gh-proxy 国内代理、Gitee 和 GitHub Pages；也可以在设置里填写自定义更新源。

## 作者

- [@wyft2](https://github.com/wyft2)
- [烧脑时刻](https://wyft2.github.io/Echo-Layer-Page-7/)
