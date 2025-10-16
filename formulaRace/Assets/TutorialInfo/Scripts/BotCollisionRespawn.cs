// BotCollisionRespawn.cs

using UnityEngine;

// Bu script'in çalışması için BotController ve Rigidbody'nin de aynı objede olması gerekir.
[RequireComponent(typeof(BotController), typeof(Rigidbody))]
public class BotCollisionRespawn : MonoBehaviour
{
    private BotController botController;
    private Rigidbody rb;

    void Start()
    {
        // Gerekli bileşenleri oyunun başında hafızaya alıyoruz.
        botController = GetComponent<BotController>();
        rb = GetComponent<Rigidbody>();
    }

    // Bir çarpışma gerçekleştiği anda Unity bu fonksiyonu otomatik olarak çağırır.
    void OnCollisionEnter(Collision collision)
    {
        // Çarptığımız objenin etiketinin "Obstacle" olup olmadığını kontrol et.
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log(gameObject.name + " bir engele çarptı! Önceki Waypoint'e ışınlanılıyor.");
            Respawn();
        }
    }

    private void Respawn()
    {
        // BotController'dan en son başarıyla geçtiğimiz waypoint'in bilgisini alıyoruz.
        Transform lastWaypoint = botController.GetLastPassedWaypoint();

        if (lastWaypoint != null)
        {
            // 1. Arabanın pozisyonunu waypoint'in pozisyonuna ayarla.
            transform.position = lastWaypoint.position;
            // 2. Arabanın yönünü de waypoint'in yönüne bakacak şekilde ayarla.
            transform.rotation = lastWaypoint.rotation;

            // 3. Işınlandıktan sonra arabanın tüm hızını ve dönüşünü anında sıfırla.
            // Bu, arabanın ışınlandıktan sonra kontrolsüzce savrulmasını engeller.
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}