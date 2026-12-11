using UnityEngine;

/// <summary>
/// Dibuja un haz de luz visible (un cono translúcido) que sale de un Spot Light.
/// Es un efecto falso, pero muy efectivo para simular polvo/humo en el aire.
///
/// Uso: agregar a un objeto que ya tenga una Spot Light (apuntando hacia abajo, Rotation X = 90).
/// El haz toma el rango y el ángulo de la luz, y se apaga/parpadea junto con ella
/// (por ejemplo si también tiene el script LuzFalla).
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(Light))]
public class HazDeLuz : MonoBehaviour
{
    [Header("Aspecto")]
    [SerializeField] private Color color = new Color(1f, 0.85f, 0.6f, 1f);
    [Range(0f, 1f)]
    [SerializeField] private float opacidad = 0.25f;

    [Header("Forma")]
    [Tooltip("Ancho del haz en el panel (radio, en metros). Poné aprox. la mitad del ancho del foco.")]
    [SerializeField] private float radioInicial = 0.3f;
    [Tooltip("Largo del haz. 0 = usa el Range de la luz. Ideal: la distancia hasta el piso.")]
    [SerializeField] private float largo = 0f;
    [Tooltip("Ángulo de apertura. 0 = usa el Outer Spot Angle de la luz.")]
    [SerializeField] private float angulo = 0f;
    [SerializeField] private int segmentos = 24;

    private Light luz;
    private GameObject haz;
    private Material material;
    private float intensidadReferencia = 1f;

    private void OnEnable()
    {
        luz = GetComponent<Light>();
        Construir();
    }

    private void OnDisable()
    {
        Destruir();
    }

    // Después de cambiar valores en el Inspector, click derecho en el componente -> Reconstruir haz
    [ContextMenu("Reconstruir haz")]
    private void Reconstruir()
    {
        Destruir();
        Construir();
    }

    private void Update()
    {
        if (material == null || luz == null) return;

        // El haz sigue la intensidad de la luz: si la luz parpadea, el haz también
        float k = luz.enabled ? Mathf.Clamp01(luz.intensity / intensidadReferencia) : 0f;
        material.color = new Color(1f, 1f, 1f, k);
    }

    private void Construir()
    {
        if (luz == null) luz = GetComponent<Light>();

        float l = largo > 0f ? largo : luz.range;
        float ang = angulo > 0f ? angulo : (luz.type == LightType.Spot ? luz.spotAngle : 60f);
        float radioFinal = radioInicial + Mathf.Tan(ang * 0.5f * Mathf.Deg2Rad) * l;
        int n = Mathf.Max(8, segmentos);

        Vector3[] vertices = new Vector3[n * 2];
        Color[] colores = new Color[n * 2];
        int[] triangulos = new int[n * 6];

        Color arriba = new Color(color.r, color.g, color.b, opacidad);
        Color abajo = new Color(color.r, color.g, color.b, 0f);

        for (int i = 0; i < n; i++)
        {
            float a = (i / (float)n) * Mathf.PI * 2f;
            float cos = Mathf.Cos(a);
            float sin = Mathf.Sin(a);

            vertices[i] = new Vector3(cos * radioInicial, sin * radioInicial, 0f);
            vertices[n + i] = new Vector3(cos * radioFinal, sin * radioFinal, l);
            colores[i] = arriba;
            colores[n + i] = abajo;

            int siguiente = (i + 1) % n;
            int t = i * 6;
            triangulos[t] = i;
            triangulos[t + 1] = n + i;
            triangulos[t + 2] = siguiente;
            triangulos[t + 3] = siguiente;
            triangulos[t + 4] = n + i;
            triangulos[t + 5] = n + siguiente;
        }

        Mesh mesh = new Mesh();
        mesh.name = "HazDeLuz";
        mesh.hideFlags = HideFlags.HideAndDontSave;
        mesh.vertices = vertices;
        mesh.colors = colores;
        mesh.triangles = triangulos;
        mesh.RecalculateBounds();

        // Sprites/Default dibuja con transparencia y respeta el color de los vértices
        material = new Material(Shader.Find("Sprites/Default"));
        material.hideFlags = HideFlags.HideAndDontSave;

        haz = new GameObject("Haz (generado)");
        haz.hideFlags = HideFlags.HideAndDontSave;
        haz.transform.SetParent(transform, false);

        haz.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer mr = haz.AddComponent<MeshRenderer>();
        mr.sharedMaterial = material;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;

        intensidadReferencia = Mathf.Max(0.01f, luz.intensity);
    }

    private void Destruir()
    {
        if (haz != null)
        {
            MeshFilter mf = haz.GetComponent<MeshFilter>();
            if (mf != null) Borrar(mf.sharedMesh);
            Borrar(haz);
            haz = null;
        }

        if (material != null)
        {
            Borrar(material);
            material = null;
        }
    }

    private static void Borrar(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }
}