# Single Save Path (原版与 Mod 共用存档)

A minimal, zero-file-I/O mod for **Slay the Spire 2 (v0.115.0+)** that unifies vanilla and modded save paths so unlocks, progression, and run history stay shared whether mods are enabled or disabled.

一个极简、零本地文件读写的《杀戮尖塔2》（`v0.115.0+`）Mod：让开不开 Mod 都直接读写原版存档目录，不再生成隔离的 `modded/` 存档文件夹。

## 工作原理 / How It Works

* 仅使用标准静态 Harmony Patch，**零文件 I/O、零网络请求、不修改游戏玩法**（`affects_gameplay: false`）。
* 拦截 `UserDataPathProvider.IsRunningModded`（getter 与 setter），使其始终为 `false`，从而让游戏始终读写原版存档目录。
* 跳过首次开 Mod 时的 `ModManager.CopyUnmoddedSaveFilesIfNeeded`，避免创建多余的 `modded/` 副本目录和初次复制弹窗。
* **不篡改** `ModManager.IsRunningModded()`，保留游戏正常的 Mod 状态标识、联机兼容与崩溃上报过滤。

## 使用须知 / Important Notes

1. **先备份存档**：启用本 Mod 前，建议先备份 `%APPDATA%\SlayTheSpire2\steam\<你的SteamID>\` 整个目录。
2. **如果你之前已经在 `modded/` 里玩了很久**：
   * 启用本 Mod 后游戏会读取原版 `profile1`，你不会丢档，只是此前在 `modded\profile1` 的进度不会自动覆盖过来。
   * 如需把 `modded` 进度迁回原版：完全退出游戏 → 备份原版 `profile1` → 将 `modded\profile1\` 里的内容覆盖进 `profile1\`。
3. **仅推荐搭配 UI / 便利性（QoL）类 Mod**：如果你同时装了新增角色/卡牌/遗物的内容 Mod，请勿在打到一半的局里直接切回原版，卸载内容 Mod 也可能导致相关存档或历史记录读档报错。

## 编译 / Build

需要 `.NET 9.0+ SDK`（已验证 `.NET 10 SDK` 编译 `net9.0` 目标）：

```powershell
dotnet build -c Release -p:Sts2GameDir="D:\Program Files\Steam\steamapps\common\Slay the Spire 2"
```

编译产物位于 `bin\Release\`（包含 `SingleSavePath.dll` 与 `SingleSavePath.json`），复制到游戏目录的 `mods\SingleSavePath\` 即可本地加载。
