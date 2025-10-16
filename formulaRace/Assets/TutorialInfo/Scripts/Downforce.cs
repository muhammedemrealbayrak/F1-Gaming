using UnityEngine;

public class Downforce : MonoBehaviour
{
    public float downForce = 50f; // Yola bastırma gücü

    void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(-transform.up * downForce);
        }
    }
}
