using System.Collections;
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

    public bool hasPowerUp;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PowerUp"))
        {
            hasPowerUp = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerUpCountdownRoutine());
        }
    }

    IEnumerator PowerUpCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        hasPowerUp = false;
    }
    private float PowerUpStrength = 15.0f;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerUp)
        {
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = (collision.gameObject.transform.position - transform.position);
            
            Debug.Log("Collided whith " + collision.gameObject.name + " with PowerUp set to " + hasPowerUp);
            enemyRigidbody.AddForce(awayFromPlayer * PowerUpStrength, ForceMode.Impulse);
        }

    }


    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(Puntofocal.transform.forward * speed * forwardInput);
    }
}
