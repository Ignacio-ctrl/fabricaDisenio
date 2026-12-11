using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMov : MonoBehaviour
{
    [SerializeField] private bool UsarGetAxisRaw;
    [SerializeField] private Transform camara;
    [SerializeField] private float VelocidadMoV = 5f;

    [Header("Gravedad")]
    [SerializeField] private float gravedad = -20f;
    [SerializeField] private float velocidadMaximaCaida = -40f;

    [Header("Debug")]
    [SerializeField] private bool mostrarDebug = true;

    private CharacterController controlador;
    private float velocidadVertical;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();

        // Si se perdió la referencia, la busca entre los hijos.

        if (camara == null)
        {
            UnityEngine.Camera cam = GetComponentInChildren<UnityEngine.Camera>();
            if (cam != null)
            {
                camara = cam.transform;
                Debug.Log("PlayerMov: la cámara no estaba asignada, se tomó la hija '" + cam.name + "'.");
            }
            else
            {
                Debug.LogError("PlayerMov: no hay cámara asignada ni ninguna cámara hija del Player.");
            }
        }
    }

    void Update()
    {
        if (camara == null) return;

        float ValorHorizontal = UsarGetAxisRaw ? Input.GetAxisRaw("Horizontal") : Input.GetAxis("Horizontal");
        float ValorVertical = UsarGetAxisRaw ? Input.GetAxisRaw("Vertical") : Input.GetAxis("Vertical");

        Vector3 adelanteCamara = camara.forward;
        Vector3 derechaCamara = camara.right;

        adelanteCamara.y = 0f;
        derechaCamara.y = 0f;

        adelanteCamara.Normalize();
        derechaCamara.Normalize();

        Vector3 direccion = (derechaCamara * ValorHorizontal + adelanteCamara * ValorVertical);

        if (direccion.sqrMagnitude > 1f)
            direccion.Normalize();

        if (controlador.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -2f;
        else
            velocidadVertical = Mathf.Max(velocidadVertical + gravedad * Time.deltaTime, velocidadMaximaCaida);

        Vector3 velocidad = direccion * VelocidadMoV;
        velocidad.y = velocidadVertical;

        Vector3 antes = transform.position;
        controlador.Move(velocidad * Time.deltaTime);

        // Si hay input pero no se movio nada, avisa (típico de estar atrapado en un collider)
        if (mostrarDebug && direccion.sqrMagnitude > 0.01f
            && (transform.position - antes).sqrMagnitude < 0.0000001f)
        {
            Debug.LogWarning("PlayerMov: hay input pero el Player no se mueve. Probablemente está dentro de un collider o contra una pared.");
        }
    }
}