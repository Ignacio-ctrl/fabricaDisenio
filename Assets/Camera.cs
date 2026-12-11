using Unity.Mathematics;
using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField] public float sensibility = 100;
    public Transform player;

    public float RotationHori = 0;
    public float RotationVerti = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        float ValorX = Input.GetAxis("Mouse X") * sensibility * Time.deltaTime;
        float ValorY = Input.GetAxis("Mouse Y") * sensibility * Time.deltaTime;

        RotationHori += ValorX;
        RotationVerti -= ValorY;


        RotationVerti = math.clamp(RotationVerti, -80, 80);

        transform.localRotation = Quaternion.Euler(RotationVerti, 0f, 0f);

        player.Rotate(Vector3.up * ValorX);
    }
}
