using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Transición de atardecer nublado a noche cerrada durante la misión.
/// Interpola: Directional Light, luz ambiente, niebla, exposición del skybox
/// y overrides del Global Volume (URP).
///
/// Uso: agregar a un objeto vacío, asignar la Directional Light activa y el Global Volume.
/// </summary>
public class CicloAtardecerNoche : MonoBehaviour
{
    [System.Serializable]
    public class Estado
    {
        [Header("Luz direccional")]
        public float rotacionX = 15f;
        public Color colorLuz = Hex("9A9784");
        public float intensidadLuz = 0.4f;

        [Header("Luz ambiente (Trilight)")]
        public Color ambienteCielo = Hex("8A8F78");
        public Color ambienteHorizonte = Hex("6B705C");
        public Color ambienteSuelo = Hex("3C3E34");

        [Header("Niebla")]
        public Color nieblaColor = Hex("8A8F78");
        public float nieblaDensidad = 0.025f;

        [Header("Skybox")]
        public float exposicionSkybox = 0.9f;

        [Header("Post-procesado")]
        public float postExposure = -0.2f;
        public float saturacion = -35f;
        public float vignette = 0.25f;
    }

    [Header("Referencias")]
    [SerializeField] private Light luzDireccional;
    [SerializeField] private Volume globalVolume;

    [Header("Tiempo")]
    [Tooltip("Cuánto tarda en pasar de tarde a noche (en segundos).")]
    [SerializeField] private float duracionSegundos = 600f;
    [SerializeField] private bool autoAvanzar = true;
    [Range(0f, 1f)]
    [SerializeField] private float progreso = 0f;
    [SerializeField] private AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Estados")]
    [SerializeField] private Estado tarde = new Estado();
    [SerializeField]
    private Estado noche = new Estado
    {
        rotacionX = 5f,
        colorLuz = Hex("3A4A6B"),
        intensidadLuz = 0.08f,
        ambienteCielo = Hex("1E2530"),
        ambienteHorizonte = Hex("151A22"),
        ambienteSuelo = Hex("0B0D10"),
        nieblaColor = Hex("1A1F26"),
        nieblaDensidad = 0.04f,
        exposicionSkybox = 0.25f,
        postExposure = -0.6f,
        saturacion = -45f,
        vignette = 0.4f
    };

    private Material skyboxInstancia;
    private ColorAdjustments colorAdjustments;
    private Vignette vignetteOverride;
    private float rotacionY;

    private static readonly int ExposureId = Shader.PropertyToID("_Exposure");

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }

    void Start()
    {
        if (luzDireccional != null)
            rotacionY = luzDireccional.transform.eulerAngles.y;

        // Copia del skybox para no modificar el material original del proyecto
        if (RenderSettings.skybox != null)
        {
            skyboxInstancia = new Material(RenderSettings.skybox);
            RenderSettings.skybox = skyboxInstancia;
        }

        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out vignetteOverride);
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;

        Aplicar(progreso);
    }

    void Update()
    {
        if (autoAvanzar && progreso < 1f && duracionSegundos > 0f)
            progreso = Mathf.Clamp01(progreso + Time.deltaTime / duracionSegundos);

        // Se aplica siempre, asi también funciona moviendo el slider a mano en Play chavales
        Aplicar(progreso);
    }

    private void Aplicar(float t)
    {
        float k = curva.Evaluate(t);

        if (luzDireccional != null)
        {
            float x = Mathf.Lerp(tarde.rotacionX, noche.rotacionX, k);
            luzDireccional.transform.rotation = Quaternion.Euler(x, rotacionY, 0f);
            luzDireccional.color = Color.Lerp(tarde.colorLuz, noche.colorLuz, k);
            luzDireccional.intensity = Mathf.Lerp(tarde.intensidadLuz, noche.intensidadLuz, k);
        }

        RenderSettings.ambientSkyColor = Color.Lerp(tarde.ambienteCielo, noche.ambienteCielo, k);
        RenderSettings.ambientEquatorColor = Color.Lerp(tarde.ambienteHorizonte, noche.ambienteHorizonte, k);
        RenderSettings.ambientGroundColor = Color.Lerp(tarde.ambienteSuelo, noche.ambienteSuelo, k);

        RenderSettings.fogColor = Color.Lerp(tarde.nieblaColor, noche.nieblaColor, k);
        RenderSettings.fogDensity = Mathf.Lerp(tarde.nieblaDensidad, noche.nieblaDensidad, k);

        if (skyboxInstancia != null && skyboxInstancia.HasProperty(ExposureId))
            skyboxInstancia.SetFloat(ExposureId, Mathf.Lerp(tarde.exposicionSkybox, noche.exposicionSkybox, k));

        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.Override(Mathf.Lerp(tarde.postExposure, noche.postExposure, k));
            colorAdjustments.saturation.Override(Mathf.Lerp(tarde.saturacion, noche.saturacion, k));
        }

        if (vignetteOverride != null)
            vignetteOverride.intensity.Override(Mathf.Lerp(tarde.vignette, noche.vignette, k));
    }

    /// <summary>Fija el momento del día (0 = tarde, 1 = noche). Uttil para llamarlo desde eventos de la mision.</summary>
    public void SetProgreso(float valor)
    {
        progreso = Mathf.Clamp01(valor);
    }

    /// <summary>Pausa o reanuda el avance automatico.</summary>
    public void SetAutoAvanzar(bool activo)
    {
        autoAvanzar = activo;
    }
}