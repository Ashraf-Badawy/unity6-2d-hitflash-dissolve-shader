# Unity 6 2D Hit-Flash, Pixel Dissolve Shader & Combat Juice Controller (MIT)

Free, zero-dependency **Unity 6 LTS** (URP 2D & Built-in 2D) shader and C# combat juice toolkit by **PixelForgeFX** (100% Handmade, Zero AI).

## Features
- `Shaders/BossHitFlashDissolve.shader`: Crisp pixel-grid white/colored Hit-Flash + glowing edge Pixel Dissolve shader for 2D sprites.
- `Scripts/BossCombatJuiceController.cs` (`PixelForgeFX.CombatVFX` namespace): Drop-in **Hit-Stop** (`Time.timeScale` freeze frames) and damped **Camera Shake** in a single `TriggerImpactJuice()` call.

## Quick Setup (Unity 6)
1. Copy `Shaders/` and `Scripts/` into your Unity `Assets/` folder.
2. Create a new Material using `PixelForgeFX/2D_Boss_HitFlash_Dissolve` and assign it to any `SpriteRenderer`.
3. Attach `BossCombatJuiceController` to your Combat Manager and call `TriggerImpactJuice(0.25f, 0.18f, 0.055f)` on hits or boss slams.

## Need the Full 24 Boss Spells, Combat Combos & 20 Mastered WAV SFX?
Upgrade to the complete **2D RPG Boss Spells, Combat VFX, Shaders & Audio Pro Suite**:
- **Gumroad (25% OFF with code `BOSS25`):** https://ashrafian510.gumroad.com/l/reqbdp
- **Epic Games Fab Storefront (Unity 6 LTS Packages & Bundles):** https://www.fab.com/sellers/PixelForgeFX
- **itch.io Ultimate 15-Pack Mega Bundle ($4.99 — 66% OFF):** https://itch.io/s/242194/ultimate-indie-dev-mega-bundle-15-packs-vfx-ui-sfx

## License
MIT License — free for personal and commercial games.
