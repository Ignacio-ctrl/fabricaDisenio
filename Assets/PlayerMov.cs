using UnityEngine;

public class PlayerMov : MonoBehaviour
{

    [SerializeField] private bool UsarGetAxisRaw;
    [SerializeField] private Transform camara;
    [SerializeField] private float VelocidadMoV = 5f;
    private CharacterController controlador;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
    }
    // Update is called once per frame
    void Update()
    {
        float ValorHorizontal = UsarGetAxisRaw ? Input.GetAxis("Horizontal") : Input.GetAxis("Horizontal");
        float ValorVertical = UsarGetAxisRaw ? Input.GetAxis("Vertical") : Input.GetAxis("Vertical");

        Vector3 adelanteCamara = camara.forward;
        Vector3 derechaCamara = camara.right;

        adelanteCamara.y = 0f;
        derechaCamara.y = 0f;

        adelanteCamara.Normalize();
        derechaCamara.Normalize();

        Vector3 direccion = (derechaCamara * ValorHorizontal + adelanteCamara * ValorVertical);

        if (direccion.sqrMagnitude > 0.0001f)
            direccion.Normalize();

        Vector3 desplazamientoXZ = direccion * (VelocidadMoV * Time.deltaTime);

        controlador.Move(desplazamientoXZ);
    }
}
