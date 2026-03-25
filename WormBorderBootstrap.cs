using System;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;

namespace WormBorderMod;

[ModInitializer(nameof(Init))]
public static class WormBorderBootstrap
{
    private static bool _initialized;
    private static Shader? _borderShader;

    public static void Init()
    {
        if (_initialized) return;
        _initialized = true;

        _borderShader = CreateBorderShader();

        var harmony = new Harmony("bon.worm_border");
        harmony.PatchAll(Assembly.GetExecutingAssembly());

        Log.Info("[WormBorder] Randomized worm border effects enabled!");
    }

    internal static Shader? BorderShader => _borderShader;

    private static Shader CreateBorderShader()
    {
        var shader = new Shader();
        shader.Code = ShaderCode;
        return shader;
    }

    internal const string ShaderCode = """
        shader_type canvas_item;

        uniform vec4 tint_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
        uniform float hue_shift : hint_range(0.0, 1.0) = 0.0;
        uniform float pulse_speed : hint_range(0.0, 8.0) = 0.0;
        uniform float pulse_intensity : hint_range(0.0, 0.6) = 0.0;
        uniform float glow_intensity : hint_range(0.0, 2.0) = 0.0;
        uniform float wave_speed : hint_range(0.0, 5.0) = 0.0;
        uniform float wave_amplitude : hint_range(0.0, 0.03) = 0.0;
        uniform bool rainbow_mode = false;
        uniform float rainbow_speed : hint_range(0.1, 2.0) = 0.5;
        uniform float time_offset = 0.0;

        vec3 rgb2hsv(vec3 c) {
            vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
            vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
            vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
            float d = q.x - min(q.w, q.y);
            float e = 1.0e-10;
            return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
        }

        vec3 hsv2rgb(vec3 c) {
            vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
            vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
            return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
        }

        void fragment() {
            float t = TIME + time_offset;
            vec2 uv = UV;

            // Wave distortion
            if (wave_amplitude > 0.001) {
                uv.x += sin(uv.y * 12.0 + t * wave_speed) * wave_amplitude;
                uv.y += cos(uv.x * 12.0 + t * wave_speed * 0.8) * wave_amplitude;
            }

            vec4 col = texture(TEXTURE, uv);

            // Hue shift or rainbow
            vec3 hsv = rgb2hsv(col.rgb);
            if (rainbow_mode) {
                hsv.x = fract(hsv.x + t * rainbow_speed + uv.x * 0.3 + uv.y * 0.2);
            } else if (hue_shift > 0.001) {
                hsv.x = fract(hsv.x + hue_shift);
            }
            col.rgb = hsv2rgb(hsv);

            // Tint
            col.rgb *= tint_color.rgb;

            // Pulse brightness
            if (pulse_intensity > 0.001) {
                float pulse = 1.0 + pulse_intensity * sin(t * pulse_speed * 6.28318);
                col.rgb *= pulse;
            }

            // Glow (additive brightness with subtle oscillation)
            if (glow_intensity > 0.001) {
                col.rgb += col.rgb * glow_intensity * (0.8 + 0.2 * sin(t * 2.0));
            }

            COLOR = col;
        }
        """;
}

/// <summary>
/// Visual effect presets for the worm border overlay.
/// Each card randomly gets one of these.
/// </summary>
internal static class BorderEffects
{
    public readonly record struct Preset(
        string Name,
        Color TintColor,
        float HueShift,
        float PulseSpeed,
        float PulseIntensity,
        float GlowIntensity,
        float WaveSpeed,
        float WaveAmplitude,
        bool RainbowMode,
        float RainbowSpeed
    );

    public static readonly Preset[] Presets =
    [
        // 0: Original — no shader, worm overlay plays as-is
        new("Original",
            new Color(1f, 1f, 1f), 0f, 0f, 0f, 0f, 0f, 0f, false, 0f),

        // 1: Crimson Blood — deep red with slow pulse
        new("Crimson Blood",
            new Color(1.2f, 0.3f, 0.2f), 0f, 1.5f, 0.25f, 0.3f, 0f, 0f, false, 0f),

        // 2: Frost — icy blue with gentle shimmer
        new("Frost",
            new Color(0.4f, 0.7f, 1.2f), 0.55f, 2f, 0.15f, 0.5f, 0f, 0f, false, 0f),

        // 3: Toxic — sickly green with wave distortion
        new("Toxic",
            new Color(0.3f, 1.1f, 0.2f), 0.33f, 1.8f, 0.2f, 0.2f, 1.5f, 0.01f, false, 0f),

        // 4: Shadow Void — dark purple with intense pulse
        new("Shadow Void",
            new Color(0.6f, 0.2f, 0.9f), 0.75f, 3f, 0.35f, 0.6f, 0f, 0f, false, 0f),

        // 5: Golden Ancient — warm gold shimmer
        new("Golden Ancient",
            new Color(1.3f, 1.0f, 0.4f), 0.12f, 1f, 0.15f, 0.4f, 0f, 0f, false, 0f),

        // 6: Rainbow Chaos — full rainbow cycle with wave
        new("Rainbow Chaos",
            new Color(1f, 1f, 1f), 0f, 0f, 0f, 0.3f, 1.5f, 0.012f, true, 0.4f),

        // 7: Ethereal Ghost — pale blue glow with drift
        new("Ethereal Ghost",
            new Color(0.7f, 0.8f, 1.3f), 0.6f, 2.5f, 0.4f, 0.8f, 0.8f, 0.006f, false, 0f),

        // 8: Inferno — fierce orange with fast flicker and distortion
        new("Inferno",
            new Color(1.4f, 0.5f, 0.1f), 0.05f, 4f, 0.3f, 0.5f, 2.5f, 0.015f, false, 0f),

        // 9: Nature — calm green with gentle sway
        new("Nature",
            new Color(0.4f, 0.9f, 0.3f), 0.28f, 0.8f, 0.1f, 0.15f, 0.6f, 0.008f, false, 0f),

        // 10: Arcane Energy — vivid magenta with strong pulse and wave
        new("Arcane Energy",
            new Color(0.9f, 0.3f, 1.2f), 0.8f, 3.5f, 0.3f, 0.7f, 2f, 0.012f, false, 0f),

        // 11: Cosmic — deep blue with slow rainbow undertone
        new("Cosmic",
            new Color(0.3f, 0.4f, 1.3f), 0.65f, 1.2f, 0.2f, 0.6f, 0.5f, 0.005f, true, 0.15f),

        // 12: Ember — smoldering orange with rapid flicker
        new("Ember",
            new Color(1.1f, 0.4f, 0.15f), 0.02f, 5f, 0.2f, 0.3f, 0f, 0f, false, 0f),

        // 13: Ocean Deep — serene blue with wave motion
        new("Ocean Deep",
            new Color(0.15f, 0.5f, 0.9f), 0.5f, 1.2f, 0.2f, 0.35f, 1.8f, 0.01f, false, 0f),

        // 14: Necrotic — sickly yellow-green with subtle crawl
        new("Necrotic",
            new Color(0.5f, 0.6f, 0.3f), 0.2f, 2f, 0.25f, 0.15f, 1f, 0.008f, false, 0f),

        // 15: Holy Light — brilliant warm white glow
        new("Holy Light",
            new Color(1.3f, 1.2f, 0.8f), 0.1f, 1.5f, 0.3f, 1.0f, 0f, 0f, false, 0f),
    ];

    public static ShaderMaterial CreateMaterial(Preset preset, float timeOffset)
    {
        var mat = new ShaderMaterial();
        mat.Shader = WormBorderBootstrap.BorderShader;
        mat.SetShaderParameter("tint_color", preset.TintColor);
        mat.SetShaderParameter("hue_shift", preset.HueShift);
        mat.SetShaderParameter("pulse_speed", preset.PulseSpeed);
        mat.SetShaderParameter("pulse_intensity", preset.PulseIntensity);
        mat.SetShaderParameter("glow_intensity", preset.GlowIntensity);
        mat.SetShaderParameter("wave_speed", preset.WaveSpeed);
        mat.SetShaderParameter("wave_amplitude", preset.WaveAmplitude);
        mat.SetShaderParameter("rainbow_mode", preset.RainbowMode);
        mat.SetShaderParameter("rainbow_speed", preset.RainbowSpeed);
        mat.SetShaderParameter("time_offset", timeOffset);
        return mat;
    }
}

/// <summary>
/// Postfix on NCard.ReloadOverlay() — add the worm overlay with a random shader effect per card.
/// Uses the NCard instance ID as seed so the same card always gets the same effect.
/// </summary>
[HarmonyPatch(typeof(NCard), "ReloadOverlay")]
internal static class NCardReloadOverlayPatch
{
    private const string WormOverlayName = "WormBorderOverlay";

    private static readonly string OverlayScenePath =
        SceneHelper.GetScenePath("cards/overlays/infection");

    static void Postfix(NCard __instance)
    {
        try
        {
            var overlayContainer = __instance.GetNode("%OverlayContainer");
            if (overlayContainer == null) return;

            // Remove previously added worm overlay
            var existing = overlayContainer.GetNodeOrNull(WormOverlayName);
            if (existing != null)
            {
                overlayContainer.RemoveChildSafely(existing);
                existing.QueueFreeSafely();
            }

            var scene = PreloadManager.Cache.GetScene(OverlayScenePath);
            if (scene == null) return;

            var overlay = scene.Instantiate<Control>(PackedScene.GenEditState.Disabled);
            overlay.Name = WormOverlayName;

            // Pick a random preset based on card instance ID (stable per card node lifetime)
            var seed = (int)__instance.GetInstanceId();
            var rng = new Random(seed);
            var presetIndex = rng.Next(BorderEffects.Presets.Length);
            var preset = BorderEffects.Presets[presetIndex];
            var timeOffset = (float)(rng.NextDouble() * 100.0); // desync animations between cards

            // Apply shader to all Sprite2D children (skip index 0 = Original)
            if (WormBorderBootstrap.BorderShader != null && presetIndex != 0)
            {
                foreach (var child in overlay.GetChildren())
                {
                    if (child is Sprite2D sprite)
                    {
                        sprite.Material = BorderEffects.CreateMaterial(preset, timeOffset);
                    }
                }
            }

            overlayContainer.AddChildSafely(overlay);
        }
        catch
        {
            // Silently ignore — card node might not be fully ready
        }
    }
}
