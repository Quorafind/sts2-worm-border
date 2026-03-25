# Worm Border - Ancient Frame for All Cards

A cosmetic mod for **Slay the Spire 2** that applies the Ancient (worm/infection) border overlay to every card, with randomized shader effects per card.

## Features

- Applies the in-game worm border overlay to all cards
- 16 visual presets: Crimson Blood, Frost, Toxic, Shadow Void, Golden Ancient, Rainbow Chaos, Ethereal Ghost, Inferno, Nature, Arcane Energy, Cosmic, Ember, Ocean Deep, Necrotic, Holy Light, and the Original unmodified overlay
- Each card gets a random preset (stable per card instance)
- Custom GLSL shader with hue shift, pulse, glow, wave distortion, and rainbow modes
- Per-card animation desync so cards don't pulse in unison
- Does not affect gameplay

## Install

Copy `WormBorder.dll`, `WormBorder.json`, and `WormBorder.pck` to `<STS2>/mods/WormBorder/`.

## Build from Source

Requires .NET 9.0 SDK.

**Option A** — Inside the STS2 game directory (recommended):

```
# Clone into <STS2>/mods_src/
cd "path/to/Slay the Spire 2/mods_src"
git clone https://github.com/Boninall/sts2-worm-border WormBorder
cd WormBorder
powershell -ExecutionPolicy Bypass -File build.ps1
```

**Option B** — Standalone (anywhere on disk):

```powershell
$env:STS2_GAME_DIR = "D:\path\to\Slay the Spire 2"
powershell -ExecutionPolicy Bypass -File build.ps1

# Or pass the game path directly to dotnet:
dotnet build -c Release -p:STS2GameDir="D:\path\to\Slay the Spire 2"
```

---

# Worm Border - 远古边框

一个 **Slay the Spire 2** 的纯装饰性 Mod，为所有卡牌添加远古（虫/感染）边框，并为每张卡牌随机分配不同的着色器特效。

## 功能

- 为所有卡牌覆盖游戏内的虫边框
- 16 种视觉预设：猩红之血、寒霜、剧毒、暗影虚空、金色远古、彩虹混沌、空灵幽魂、炼狱、自然、奥术能量、宇宙、余烬、深海、死灵、圣光，以及原始无修改的覆盖层
- 每张卡牌获得随机但稳定的预设
- 自定义 GLSL 着色器，包含色相偏移、脉冲、辉光、波浪扭曲和彩虹模式
- 卡牌间动画错开，避免同步脉冲
- 不影响游戏玩法

## 安装

将 `WormBorder.dll`、`WormBorder.json` 和 `WormBorder.pck` 复制到 `<STS2>/mods/WormBorder/`。

## 从源码构建

需要 .NET 9.0 SDK。

**方式 A** — 放在 STS2 游戏目录内（推荐）：

```
cd "Slay the Spire 2 路径/mods_src"
git clone https://github.com/Boninall/sts2-worm-border WormBorder
cd WormBorder
powershell -ExecutionPolicy Bypass -File build.ps1
```

**方式 B** — 独立构建（任意位置）：

```powershell
$env:STS2_GAME_DIR = "D:\path\to\Slay the Spire 2"
powershell -ExecutionPolicy Bypass -File build.ps1
```
