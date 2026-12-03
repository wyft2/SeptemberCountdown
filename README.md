# 九月倒计时

Windows 桌面倒计时。v2.4 起全软件只保留纯透明效果，移除液态玻璃和显示效果设置；星空时间使用 Pinyon Script 逐字手写出现；启动改为图标描绘动画；设置界面加入侧边栏和“关于”页。

## v2.4 更新内容

- **只保留纯透明**：移除液态玻璃效果和显示效果设置，窗口使用真正的无边框纯透明模式。
- **位置记忆修复**：纯透明窗口在完成布局后恢复上次位置，关闭时可靠保存。
- **Pinyon Script 系统时间**：星空模式时间改用 Pinyon Script，逐字描写出现；字体随安装包安装到当前用户字体目录，便携版首次启动也会自动安装。
- **图标启动动画**：启动时先描绘软件图标的圆角框、星环和星芒，再淡入倒计时。
- **设置侧边栏**：时间与目标 / 数字效果 / 配色 / 星空模式 / 窗口行为 / 关于。
- **关于页**：版本号、检查更新、蓝色 Github 仓库入口、自定义更新源。
- **彩蛋保留**：移除作者主页和烧脑时刻；作者仓库入口移到“关于”。
- **更新源**：移除 Echo-Layer-Page-7，不再加入该入口。

## 下载与安装

运行安装包即可安装，不需要管理员权限；更新时运行新安装包覆盖安装。

请到 [Releases](https://github.com/wyft2/SeptemberCountdown/releases/latest) 下载最新的 Windows 版本。

国内网络如果访问 GitHub Releases 困难，可以使用 gh-proxy 代理下载安装包：

- [SeptemberCountdown_v2.4.0_Setup.exe](https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.4.0/SeptemberCountdown_v2.4.0_Setup.exe)

## 检查更新

程序会从本仓库读取 `version.json`：

```json
{
  "version": "2.4.0",
  "url": "https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.4.0/SeptemberCountdown_v2.4.0_Setup.exe",
  "page": "https://github.com/wyft2/SeptemberCountdown/releases/latest",
  "notes": "九月倒计时 v2.4.0：只保留纯透明、Pinyon Script 手写时间、图标启动动画、设置侧边栏与关于页。"
}
```

国内网络下，程序会自动尝试 GitHub、jsDelivr、Fastly、gh-proxy 国内代理、Gitee 和 GitHub Pages；也可以在设置里填写自定义更新源。

## 作者

- [@wyft2](https://github.com/wyft2)
