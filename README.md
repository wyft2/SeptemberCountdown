# 九月倒计时

Windows 桌面无边框液态玻璃倒计时，v2.0 改为安装包安装；支持数字流光（颜色渐变）、数字流沙（五种配色）、八套配色、星空模式（随机星云与系统时间）、启动描边动画，以及检查更新。

## 下载与安装

运行安装包即可安装，不需要管理员权限；更新时运行新安装包覆盖安装。


请到 [Releases](https://github.com/wyft2/SeptemberCountdown/releases/latest) 下载最新的 Windows 版本。

国内网络如果访问 GitHub Releases 困难，可以使用 gh-proxy 代理下载安装包：

- [SeptemberCountdown_v2.0.0_Setup.exe](https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.0.0/SeptemberCountdown_v2.0.0_Setup.exe)

## 检查更新

程序会从本仓库读取 `version.json`：

```json
{
  "version": "2.0.0",
  "url": "https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.0.0/SeptemberCountdown_v2.0.0_Setup.exe",
  "page": "https://github.com/wyft2/SeptemberCountdown/releases/latest",
  "notes": "更新说明"
}
```

国内网络下，程序会自动尝试 GitHub、jsDelivr、Fastly、gh-proxy 国内代理、Gitee 和 GitHub Pages；也可以在设置里填写自定义更新源。

## 作者

- [@wyft2](https://github.com/wyft2)
- [烧脑时刻](https://wyft2.github.io/Echo-Layer-Page-7/)
