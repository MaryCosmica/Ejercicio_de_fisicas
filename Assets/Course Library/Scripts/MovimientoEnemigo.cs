using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    public float speed;
    private Rigidbody EnemigoRb;
    private GameObject Player;

    void Start()
    {
        EnemigoRb = GetComponent<Rigidbody>();
        Player = GameObject.Find("Player");
    }

    
    void Update()
    {
        Vector3 lookDirection = (Player.transform.position - transform.position).normalized;
        EnemigoRb.AddForce(lookDirection * speed);
    }
}
