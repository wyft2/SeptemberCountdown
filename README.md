# 九月倒计时

Windows 桌面倒计时。v2.5 设置界面改为星空风格，并实现真正的分类分页；星空日期和时间都使用 Pinyon Script；星云开关关闭后不再显示星云；新增“星尘呼吸”效果。

## v2.5 更新内容

- **设置换成星空 UI**：深空渐变、星云光晕、呼吸星点和顶部星轨光带；面板为半透明玻璃质感。
- **真正的分类分页**：侧边栏只显示当前分类的设置，不再把其他分类一起滚动显示；导航文字全部居中。
- **星云开关修复**：关闭“星云”后只显示星点和深空背景，不再显示星云、银河带或银河环。
- **Pinyon Script 日期**：星空模式右上角的日期也使用 Pinyon Script，星期仍使用中文无衬线字体保证可读。
- **星尘呼吸**：新增数字周围漂浮星尘和三颗缓慢环绕的微光，替代固定渐变的单调感；可在“数字效果”中关闭。
- **字体安装**：Pinyon Script 随安装包安装到当前用户字体目录，更新时也会安装；便携版首次启动会自动安装。
- **保留 v2.4 改动**：纯透明、位置记忆、图标启动动画、独立更新弹窗、软件内下载、关于页 Github 入口等。

## 下载与安装

运行安装包即可安装，不需要管理员权限；更新时运行新安装包覆盖安装。

请到 [Releases](https://github.com/wyft2/SeptemberCountdown/releases/latest) 下载最新的 Windows 版本。

国内网络如果访问 GitHub Releases 困难，可以使用 gh-proxy 代理下载安装包：

- [SeptemberCountdown_v2.5.0_Setup.exe](https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.5.0/SeptemberCountdown_v2.5.0_Setup.exe)

## 检查更新

程序会从本仓库读取 `version.json`：

```json
{
  "version": "2.5.0",
  "url": "https://gh-proxy.com/https://github.com/wyft2/SeptemberCountdown/releases/download/v2.5.0/SeptemberCountdown_v2.5.0_Setup.exe",
  "page": "https://github.com/wyft2/SeptemberCountdown/releases/latest",
  "notes": "九月倒计时 v2.5.0：星空设置 UI、分类分页、星云开关修复、Pinyon Script 日期和星尘呼吸效果。"
}
```

国内网络下，程序会自动尝试 GitHub、jsDelivr、Fastly、gh-proxy 国内代理、Gitee 和 GitHub Pages；也可以在设置里填写自定义更新源。

## 作者

- [@wyft2](https://github.com/wyft2)
