using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private GameObject Puntofocal;
    public float speed = 2.0f;
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        Puntofocal = GameObject.Find("Punto focal");
    }

    
    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(Puntofocal.transform.forward * speed * forwardInput);
    }
}
