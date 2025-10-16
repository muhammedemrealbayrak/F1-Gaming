using UnityEngine;

// Bu script'in çalışması için bir Rigidbody bileşeni zorunludur.
[RequireComponent(typeof(Rigidbody))]
public class AntiHopSuspension : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Süspansiyon Ayarları")]
    [Tooltip("Aracın yerden ideal olarak ne kadar yüksekte durması gerektiği.")]
    public float suspensionHeight = 0.5f;

    [Tooltip("Süspansiyonun aracı yukarı itme gücü. Zıplamayı önleyen ana kuvvettir.")]
    public float suspensionForce = 500f;

    [Tooltip("Süspansiyonun zıplama sönümleme faktörü. Titremeyi ve yaylanmayı azaltır.")]
    public float dampingFactor = 50f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Aracın pozisyonundan aşağı doğru bir ışın (Ray) gönderiyoruz.
        RaycastHit hit;
        if (Physics.Raycast(transform.position, -transform.up, out hit))
        {
            // Işının zemine olan mesafesini hesapla
            float distanceToGround = hit.distance;

            // Olması gereken yükseklik ile mevcut yükseklik arasındaki farkı bul (yay sıkışma miktarı)
            float compression = suspensionHeight - distanceToGround;

            // Süspansiyon kuvvetini hesapla (Hooke Kanunu gibi)
            // Sıkışma miktarı * yay kuvveti
            float upwardForce = compression * suspensionForce;

            // Dikey hızı sönümleyerek zıplamayı ve yaylanmayı engelleyen kuvvet
            float dampingForce = Vector3.Dot(rb.velocity, transform.up) * dampingFactor;

            // Toplam süspansiyon kuvvetini hesapla (itme - sönümleme)
            Vector3 finalSuspensionForce = transform.up * (upwardForce - dampingForce);

            // Kuvveti Rigidbody'e uygula
            rb.AddForce(finalSuspensionForce, ForceMode.Force);
        }
    }
}