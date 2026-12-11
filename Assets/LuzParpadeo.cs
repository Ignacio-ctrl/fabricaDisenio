using UnityEngine;

[RequireComponent(typeof(Light))]
public class LuzParpadeo : MonoBehaviour
{
    [SerializeField] private float intensidadBase = 3f;
    [SerializeField] private float variacion = 1.5f;
    [SerializeField] private float velocidad = 8f;

    private Light luz;
    private float offset;

    void Awake()
    {
        luz = GetComponent<Light>();
        offset = Random.Range(0f, 100f);
    }

    void Update()
    {
        float ruido = Mathf.PerlinNoise(Time.time * velocidad, offset);
        luz.intensity = intensidadBase + (ruido - 0.5f) * 2f * variacion;
    }
}