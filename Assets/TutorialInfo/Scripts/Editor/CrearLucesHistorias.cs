#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Crea los grupos de luces de cada historia con los colores e intensidades ya definidos.
/// IMPORTANTE: este archivo debe estar dentro de una carpeta llamada "Editor" (Assets/Editor).
///
/// Cómo usarlo:
///  1. En la Scene view, seleccioná un objeto de la sala (por ejemplo el escritorio) y apretá F
///     para centrar la vista en él.
///  2. Menú Iluminación -> elegí la historia.
///  3. Las luces aparecen alrededor de ese punto, orientadas según hacia dónde mirabas.
///     Movelas y rotalas a gusto (el grupo entero se puede mover desde el padre).
/// </summary>
public static class CrearLucesHistorias
{
    // Si tu fábrica quedó más grande o más chica que una escala real, cambiá este número.
    // 1 = medidas normales en metros. 2 = todo al doble de distancia y alcance.
    private const float ESCALA = 1f;

    // ---------------------------------------------------------------- HISTORIA 1
    [MenuItem("Iluminación/Historia 1 - Enfrentamiento (sala lateral)")]
    private static void Historia1()
    {
        GameObject raiz = CrearRaiz("Luces_Historia1");

        // Fluorescente defectuoso: luz fría y apagones irregulares
        Light fluo = Nueva(raiz, "H1_Fluorescente_Falla", LightType.Point, "B8C4B0", 2.5f, 7f,
            new Vector3(0, 2.2f, 0), Vector3.zero, LightShadows.None);
        fluo.gameObject.AddComponent<LuzFalla>();

        // Foco duro sobre el cuerpo del guardia (ahí está la tarjeta del puzzle)
        Nueva(raiz, "H1_Spot_Guardia", LightType.Spot, "E8EEF0", 8f, 6f,
            new Vector3(0, 2.5f, -1f), new Vector3(90, 0, 0), LightShadows.Soft, 40f, 20f);

        // Claridad fría hacia la salida por la que intentó escapar el niño
        Nueva(raiz, "H1_Salida_Fria", LightType.Point, "8FB4FF", 1.5f, 5f,
            new Vector3(3f, 1.5f, 3f), Vector3.zero, LightShadows.None);

        Terminar(raiz);
    }

    // ---------------------------------------------------------------- HISTORIA 2
    [MenuItem("Iluminación/Historia 2 - Vestuarios (Joi)")]
    private static void Historia2()
    {
        GameObject raiz = CrearRaiz("Luces_Historia2");

        // Holograma de Joi: luz cian que titila suavemente
        Light holo = Nueva(raiz, "H2_Holograma", LightType.Point, "5CE1FF", 2f, 4f,
            new Vector3(0, 1.3f, 0), Vector3.zero, LightShadows.None);
        ConfigurarParpadeo(holo.gameObject, 2f, 0.6f, 3f);

        // Foco tenue sobre el casillero del guardia
        Nueva(raiz, "H2_Spot_CasilleroGuardia", LightType.Spot, "C9D3D8", 5f, 5f,
            new Vector3(-1.5f, 2f, -1f), new Vector3(70, 30, 0), LightShadows.Soft, 35f, 15f);

        // Iluminación general pobre, con falla
        Light fluo = Nueva(raiz, "H2_Fluorescente_Debil", LightType.Point, "9AA39A", 1.2f, 6f,
            new Vector3(0, 2.3f, 3f), Vector3.zero, LightShadows.None);
        fluo.gameObject.AddComponent<LuzFalla>();

        Terminar(raiz);
    }

    // ---------------------------------------------------------------- HISTORIA 3
    [MenuItem("Iluminación/Historia 3 - Oficina (segundo piso)")]
    private static void Historia3()
    {
        GameObject raiz = CrearRaiz("Luces_Historia3");

        // Lámpara cálida sobre el escritorio con la carpeta ensangrentada
        Nueva(raiz, "H3_Spot_Escritorio", LightType.Spot, "FFC27A", 7f, 6f,
            new Vector3(0, 2.5f, 0), new Vector3(90, 0, 0), LightShadows.Soft, 50f, 25f);

        // Luz angosta que acompaña el rastro de sangre hacia las cajas
        Nueva(raiz, "H3_Spot_Rastro", LightType.Spot, "FFB070", 3f, 7f,
            new Vector3(-2f, 2f, -2f), new Vector3(55, 0, 0), LightShadows.None, 25f, 10f);

        // Habitación oculta: luz roja de emergencia, muy baja
        Nueva(raiz, "H3_Emergencia_Roja", LightType.Point, "FF2020", 1.2f, 4f,
            new Vector3(0, 1.2f, 4f), Vector3.zero, LightShadows.None);

        // Aire frío que viene del conducto de mantenimiento
        Nueva(raiz, "H3_Conducto_Frio", LightType.Point, "8FB4FF", 2f, 5f,
            new Vector3(3f, 1.2f, 3f), Vector3.zero, LightShadows.None);

        Terminar(raiz);
    }

    // ================================================================ AYUDAS

    private static GameObject CrearRaiz(string nombre)
    {
        Vector3 pos = Vector3.zero;
        Quaternion giro = Quaternion.identity;

        SceneView sv = SceneView.lastActiveSceneView;
        if (sv != null)
        {
            pos = sv.pivot;
            Vector3 f = sv.camera.transform.forward;
            f.y = 0f;
            if (f.sqrMagnitude > 0.001f)
                giro = Quaternion.LookRotation(f.normalized);
        }

        GameObject raiz = new GameObject(nombre);
        Undo.RegisterCreatedObjectUndo(raiz, "Crear luces " + nombre);
        raiz.transform.SetPositionAndRotation(pos, giro);
        return raiz;
    }

    private static Light Nueva(GameObject raiz, string nombre, LightType tipo, string colorHex,
        float intensidad, float rango, Vector3 posLocal, Vector3 euler, LightShadows sombras,
        float anguloSpot = 0f, float anguloInterno = 0f)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(raiz.transform, false);
        go.transform.localPosition = posLocal * ESCALA;
        go.transform.localRotation = Quaternion.Euler(euler);

        Light luz = go.AddComponent<Light>();
        luz.type = tipo;
        luz.color = Hex(colorHex);
        luz.intensity = intensidad;
        luz.range = rango * ESCALA;
        luz.shadows = sombras;

        if (tipo == LightType.Spot)
        {
            luz.spotAngle = anguloSpot;
            luz.innerSpotAngle = anguloInterno;
        }

        return luz;
    }

    // Usa los campos del script LuzParpadeo que ya tenés en el proyecto
    private static void ConfigurarParpadeo(GameObject go, float baseIntensidad, float variacion, float velocidad)
    {
        LuzParpadeo p = go.AddComponent<LuzParpadeo>();
        SerializedObject so = new SerializedObject(p);
        so.FindProperty("intensidadBase").floatValue = baseIntensidad;
        so.FindProperty("variacion").floatValue = variacion;
        so.FindProperty("velocidad").floatValue = velocidad;
        so.ApplyModifiedProperties();
    }

    private static void Terminar(GameObject raiz)
    {
        Selection.activeGameObject = raiz;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
}
#endif