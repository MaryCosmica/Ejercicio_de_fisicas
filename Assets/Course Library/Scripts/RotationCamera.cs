using UnityEngine;

public class RotationCamera : MonoBehaviour

{
    
    void Start()
    {
        
    }

    public float rotationSpeed;
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
    }
}
