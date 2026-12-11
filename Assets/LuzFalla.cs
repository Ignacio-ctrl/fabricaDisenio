using System.Collections;
using UnityEngine;

/// <summary>
/// Simula una luz fluorescente defectuosa: queda estable un rato y de golpe
/// tiene una ráfaga de apagones cortos e irregulares.
/// Toma como intensidad normal la que tenga la luz al empezar.
/// </summary>
[RequireComponent(typeof(Light))]
public class LuzFalla : MonoBehaviour
{
    [Header("Tiempo estable entre fallas (segundos)")]
    [SerializeField] private float esperaMin = 1f;
    [SerializeField] private float esperaMax = 6f;

    [Header("Cantidad de parpadeos por falla")]
    [SerializeField] private int fallasMin = 2;
    [SerializeField] private int fallasMax = 6;

    [Header("Duración de cada parpadeo (segundos)")]
    [SerializeField] private float cambioMin = 0.03f;
    [SerializeField] private float cambioMax = 0.15f;

    private Light luz;
    private float intensidadNormal;

    private void Awake()
    {
        luz = GetComponent<Light>();
        intensidadNormal = luz.intensity;
    }

    private void OnEnable()
    {
        StartCoroutine(Ciclo());
    }

    private void OnDisable()
    {
        if (luz != null) luz.intensity = intensidadNormal;
    }

    private IEnumerator Ciclo()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(esperaMin, esperaMax));

            int cantidad = Random.Range(fallasMin, fallasMax + 1);
            for (int i = 0; i < cantidad; i++)
            {
                // A veces se apaga del todo, a veces solo baja
                luz.intensity = Random.value < 0.5f
                    ? 0f
                    : intensidadNormal * Random.Range(0.1f, 0.5f);
                yield return new WaitForSeconds(Random.Range(cambioMin, cambioMax));

                luz.intensity = intensidadNormal;
                yield return new WaitForSeconds(Random.Range(cambioMin, cambioMax));
            }

            luz.intensity = intensidadNormal;
        }
    }
}