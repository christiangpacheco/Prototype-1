using UnityEngine;

public class PropelarSpinner : MonoBehaviour
{
    public float spinSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Rotate(Vector3.forward * Time.deltaTime * this.spinSpeed);
    }
}
