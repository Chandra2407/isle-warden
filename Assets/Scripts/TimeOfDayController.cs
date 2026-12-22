using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TimeOfDayController : MonoBehaviour
{
    [SerializeField] private Light sun;
    [SerializeField] private Volume globalVolume;
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private int currentIndex;

    public event Action<int> OnTimeOfDayChanged;

    private Preset[] presets;
    private Material runtimeSkybox;

    private ColorAdjustments colorAdjustments;
    private WhiteBalance whiteBalance;
    private SplitToning splitToning;
    private Bloom bloom;
    private Vignette vignette;

    public int PresetCount
    {
        get
        {
            EnsurePresets();
            return presets.Length;
        }
    }

    public int CurrentIndex
    {
        get { return currentIndex; }
    }

    public string GetPresetName(int index)
    {
        EnsurePresets();
        return presets[Mathf.Clamp(index, 0, presets.Length - 1)].displayName;
    }

    private void Awake()
    {
        EnsurePresets();
        CacheVolumeOverrides();

        if (skyboxMaterial != null)
        {
            runtimeSkybox = new Material(skyboxMaterial);
            RenderSettings.skybox = runtimeSkybox;
        }
    }

    private void Start()
    {
        ApplyPreset(currentIndex);
    }

    public void ApplyPreset(int index)
    {
        EnsurePresets();
        if (presets == null || presets.Length == 0)
            return;

        index = Mathf.Clamp(index, 0, presets.Length - 1);
        currentIndex = index;
        Preset p = presets[index];

        if (sun != null)
        {
            sun.color = p.sunColor;
            sun.intensity = p.sunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = p.sunShadowStrength;
            sun.transform.rotation = Quaternion.Euler(p.sunEuler);
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = p.ambientSky;
        RenderSettings.ambientEquatorColor = p.ambientEquator;
        RenderSettings.ambientGroundColor = p.ambientGround;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = p.fogColor;
        RenderSettings.fogStartDistance = p.fogStart;
        RenderSettings.fogEndDistance = p.fogEnd;

        if (runtimeSkybox != null)
        {
            runtimeSkybox.SetColor("_SkyTint", p.skyTint);
            runtimeSkybox.SetColor("_GroundColor", p.skyGround);
            runtimeSkybox.SetFloat("_Exposure", p.skyExposure);
        }

        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.Override(p.postExposure);
            colorAdjustments.contrast.Override(p.contrast);
            colorAdjustments.saturation.Override(p.saturation);
            colorAdjustments.colorFilter.Override(p.colorFilter);
        }

        if (whiteBalance != null)
        {
            whiteBalance.temperature.Override(p.temperature);
            whiteBalance.tint.Override(p.tint);
        }

        if (splitToning != null)
        {
            splitToning.shadows.Override(p.splitShadows);
            splitToning.highlights.Override(p.splitHighlights);
            splitToning.balance.Override(p.splitBalance);
        }

        if (bloom != null)
        {
            bloom.threshold.Override(p.bloomThreshold);
            bloom.intensity.Override(p.bloomIntensity);
            bloom.scatter.Override(p.bloomScatter);
        }

        if (vignette != null)
        {
            vignette.intensity.Override(p.vignetteIntensity);
            vignette.smoothness.Override(p.vignetteSmoothness);
            vignette.color.Override(p.vignetteColor);
        }

        if (OnTimeOfDayChanged != null)
            OnTimeOfDayChanged(index);
    }

    private void CacheVolumeOverrides()
    {
        if (globalVolume == null)
            return;

        VolumeProfile profile = globalVolume.profile;
        if (profile == null)
            return;

        if (!profile.TryGet(out colorAdjustments))
            colorAdjustments = profile.Add<ColorAdjustments>(true);

        if (!profile.TryGet(out whiteBalance))
            whiteBalance = profile.Add<WhiteBalance>(true);

        if (!profile.TryGet(out splitToning))
            splitToning = profile.Add<SplitToning>(true);

        if (!profile.TryGet(out bloom))
            bloom = profile.Add<Bloom>(true);

        if (!profile.TryGet(out vignette))
            vignette = profile.Add<Vignette>(true);
    }

    private void EnsurePresets()
    {
        if (presets != null && presets.Length > 0)
            return;

        presets = BuildPresets();
    }

    private static Preset[] BuildPresets()
    {
        return new Preset[]
        {
            new Preset
            {
                displayName = "Day",
                sunColor = new Color(1.00f, 0.80f, 0.56f),
                sunIntensity = 3.10f,
                sunEuler = new Vector3(32f, 52f, 0f),
                sunShadowStrength = 0.78f,
                ambientSky = new Color(0.44f, 0.60f, 0.74f),
                ambientEquator = new Color(0.30f, 0.44f, 0.46f),
                ambientGround = new Color(0.15f, 0.18f, 0.18f),
                fogColor = new Color(0.24f, 0.44f, 0.48f),
                fogStart = 34f,
                fogEnd = 78f,
                skyTint = new Color(0.42f, 0.62f, 0.78f),
                skyGround = new Color(0.14f, 0.24f, 0.24f),
                skyExposure = 1.25f,
                postExposure = 0.42f,
                contrast = 13f,
                saturation = 16f,
                colorFilter = new Color(1.00f, 0.97f, 0.92f),
                temperature = 10f,
                tint = -2f,
                splitShadows = new Color(0.32f, 0.56f, 0.72f),
                splitHighlights = new Color(1.00f, 0.76f, 0.46f),
                splitBalance = -14f,
                bloomThreshold = 0.95f,
                bloomIntensity = 0.50f,
                bloomScatter = 0.60f,
                vignetteIntensity = 0.31f,
                vignetteSmoothness = 0.36f,
                vignetteColor = new Color(0.02f, 0.04f, 0.05f)
            },
            new Preset
            {
                displayName = "Noon",
                sunColor = new Color(1.00f, 0.95f, 0.84f),
                sunIntensity = 2.35f,
                sunEuler = new Vector3(58f, 44f, 0f),
                sunShadowStrength = 0.72f,
                ambientSky = new Color(0.42f, 0.56f, 0.70f),
                ambientEquator = new Color(0.27f, 0.40f, 0.40f),
                ambientGround = new Color(0.12f, 0.15f, 0.15f),
                fogColor = new Color(0.34f, 0.50f, 0.57f),
                fogStart = 42f,
                fogEnd = 100f,
                skyTint = new Color(0.50f, 0.68f, 0.84f),
                skyGround = new Color(0.18f, 0.28f, 0.28f),
                skyExposure = 1.30f,
                postExposure = 0.34f,
                contrast = 10f,
                saturation = 14f,
                colorFilter = new Color(1.00f, 0.98f, 0.95f),
                temperature = 2f,
                tint = 0f,
                splitShadows = new Color(0.42f, 0.58f, 0.72f),
                splitHighlights = new Color(0.95f, 0.86f, 0.68f),
                splitBalance = -6f,
                bloomThreshold = 1.05f,
                bloomIntensity = 0.28f,
                bloomScatter = 0.50f,
                vignetteIntensity = 0.20f,
                vignetteSmoothness = 0.28f,
                vignetteColor = new Color(0.02f, 0.04f, 0.05f)
            },
            new Preset
            {
                displayName = "Afternoon",
                sunColor = new Color(1.00f, 0.66f, 0.36f),
                sunIntensity = 2.85f,
                sunEuler = new Vector3(26f, 46f, 0f),
                sunShadowStrength = 0.82f,
                ambientSky = new Color(0.36f, 0.48f, 0.64f),
                ambientEquator = new Color(0.24f, 0.34f, 0.38f),
                ambientGround = new Color(0.11f, 0.13f, 0.15f),
                fogColor = new Color(0.26f, 0.36f, 0.44f),
                fogStart = 36f,
                fogEnd = 84f,
                skyTint = new Color(0.72f, 0.48f, 0.40f),
                skyGround = new Color(0.16f, 0.15f, 0.20f),
                skyExposure = 1.00f,
                postExposure = 0.36f,
                contrast = 14f,
                saturation = 18f,
                colorFilter = new Color(1.00f, 0.96f, 0.90f),
                temperature = 12f,
                tint = -2f,
                splitShadows = new Color(0.34f, 0.54f, 0.70f),
                splitHighlights = new Color(1.00f, 0.72f, 0.42f),
                splitBalance = -12f,
                bloomThreshold = 0.92f,
                bloomIntensity = 0.65f,
                bloomScatter = 0.62f,
                vignetteIntensity = 0.32f,
                vignetteSmoothness = 0.36f,
                vignetteColor = new Color(0.02f, 0.03f, 0.05f)
            },
            new Preset
            {
                displayName = "Night",
                sunColor = new Color(0.50f, 0.66f, 1.00f),
                sunIntensity = 0.75f,
                sunEuler = new Vector3(52f, 44f, 0f),
                sunShadowStrength = 0.65f,
                ambientSky = new Color(0.16f, 0.25f, 0.42f),
                ambientEquator = new Color(0.11f, 0.18f, 0.28f),
                ambientGround = new Color(0.05f, 0.07f, 0.10f),
                fogColor = new Color(0.05f, 0.09f, 0.15f),
                fogStart = 30f,
                fogEnd = 72f,
                skyTint = new Color(0.08f, 0.12f, 0.22f),
                skyGround = new Color(0.03f, 0.04f, 0.06f),
                skyExposure = 0.60f,
                postExposure = 0.46f,
                contrast = 12f,
                saturation = 8f,
                colorFilter = new Color(0.90f, 0.95f, 1.00f),
                temperature = -14f,
                tint = 0f,
                splitShadows = new Color(0.28f, 0.46f, 0.74f),
                splitHighlights = new Color(0.60f, 0.70f, 0.90f),
                splitBalance = 0f,
                bloomThreshold = 0.72f,
                bloomIntensity = 0.85f,
                bloomScatter = 0.70f,
                vignetteIntensity = 0.38f,
                vignetteSmoothness = 0.40f,
                vignetteColor = new Color(0.01f, 0.02f, 0.04f)
            },
            new Preset
            {
                displayName = "Early Morning",
                sunColor = new Color(1.00f, 0.76f, 0.64f),
                sunIntensity = 2.05f,
                sunEuler = new Vector3(21f, 42f, 0f),
                sunShadowStrength = 0.72f,
                ambientSky = new Color(0.42f, 0.52f, 0.70f),
                ambientEquator = new Color(0.29f, 0.38f, 0.44f),
                ambientGround = new Color(0.12f, 0.15f, 0.17f),
                fogColor = new Color(0.42f, 0.54f, 0.62f),
                fogStart = 32f,
                fogEnd = 76f,
                skyTint = new Color(0.66f, 0.54f, 0.66f),
                skyGround = new Color(0.16f, 0.22f, 0.26f),
                skyExposure = 1.00f,
                postExposure = 0.33f,
                contrast = 10f,
                saturation = 16f,
                colorFilter = new Color(1.00f, 0.97f, 0.94f),
                temperature = 5f,
                tint = 3f,
                splitShadows = new Color(0.36f, 0.52f, 0.74f),
                splitHighlights = new Color(1.00f, 0.80f, 0.62f),
                splitBalance = -6f,
                bloomThreshold = 0.90f,
                bloomIntensity = 0.60f,
                bloomScatter = 0.60f,
                vignetteIntensity = 0.24f,
                vignetteSmoothness = 0.32f,
                vignetteColor = new Color(0.02f, 0.03f, 0.05f)
            }
        };
    }

    private sealed class Preset
    {
        public string displayName;
        public Color sunColor;
        public float sunIntensity;
        public Vector3 sunEuler;
        public float sunShadowStrength;
        public Color ambientSky;
        public Color ambientEquator;
        public Color ambientGround;
        public Color fogColor;
        public float fogStart;
        public float fogEnd;
        public Color skyTint;
        public Color skyGround;
        public float skyExposure;
        public float postExposure;
        public float contrast;
        public float saturation;
        public Color colorFilter;
        public float temperature;
        public float tint;
        public Color splitShadows;
        public Color splitHighlights;
        public float splitBalance;
        public float bloomThreshold;
        public float bloomIntensity;
        public float bloomScatter;
        public float vignetteIntensity;
        public float vignetteSmoothness;
        public Color vignetteColor;
    }
}
