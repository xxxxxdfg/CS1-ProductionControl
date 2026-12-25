# Production & Consumption Control · 1.0

<img src="cover.jpg" alt="Production &amp; Consumption Control" width="360">

Adjust how quickly shops use their stock and how much your industries produce. For example, try setting low-density commercial consumption to 75% while keeping industrial output at 100%.

### 15 independent controls
- Six commercial specializations, including tourism, leisure and organic shops.
- Generic industry, farming, forestry, ore and oil.
- Industries DLC extractors, processors and unique factories.
- IT Cluster goods. Delivery still uses the game's direct transfer without spawning delivery trucks.

Open Options and adjust each slider from 0% to 500% in steps of 5%. Defaults are 100%. Settings apply to all saves. Input supply, storage and rounding still affect actual output. DLC controls only affect buildings you have.

Cargo station gates and truck movement are untouched. Disable the old combined FastCargoGate build and avoid stacking mods that change the same production formulas. Try changes on a copy of your city first.

Cities: Skylines 1 · English and Simplified Chinese · Enable in Content Manager and restart. Use one copy only.
Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402).
[Source code on GitHub](https://github.com/xxxxxdfg/CS1-ProductionControl)

---
## 简体中文
分别调节商店的库存消耗速度和工业产量。例如，把低密度商业消耗调到 75%，工业产量仍保持 100%。

### 15 个独立选项
- 六类商业，包括旅游、休闲和有机商业。
- 普通工业、农业、林业、矿业和石油工业。
- 工业 DLC 的采掘设施、加工设施和独特工厂。
- 信息技术办公区的商品产量。沿用游戏直接交货机制，不额外派送货车。

在游戏选项中以 5% 为步长调节 0%～500%，默认全部为 100%，设置对所有存档生效。实际产量仍受原料、库存和取整影响。没有对应 DLC 的建筑时，相应设置不会产生效果。

不改变货车行驶和货运站进出逻辑。请停用旧版合并包 FastCargoGate，避免同时启用改写相同生产公式的模组。建议先用存档副本试调。

适用于《都市：天际线》一代，界面跟随游戏语言显示英文或简体中文。在内容管理器启用后重启游戏。请勿同时安装多个版本。
需要订阅并启用 [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402)。
[GitHub 源代码](https://github.com/xxxxxdfg/CS1-ProductionControl)

## Build

Run the following in PowerShell on Windows with the .NET Framework 4 compiler. Point Managed at the unmodified game assemblies. Use the Harmony Workshop library and the CitiesHarmony.API helper from the CitiesHarmony.API package. The build writes the mod to `dist/`. Game assemblies and third-party binaries are excluded from this repository.

```powershell
.\build.ps1 -Managed "PATH_TO_GAME\Cities_Data\Managed" -Harmony "PATH_TO_HARMONY\CitiesHarmony.Harmony.dll" -HarmonyApi "PATH_TO_API\CitiesHarmony.API.dll"
```

`Check.cs` is an offline test entry point. Compile it as `CheckMono.exe` with the built mod and game references and use a separate game Mono fixture. Do not put the test executable in a live Mods directory.
