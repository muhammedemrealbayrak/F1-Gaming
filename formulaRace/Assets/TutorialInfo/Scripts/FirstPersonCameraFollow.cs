using UnityEngine;

public class FirstPersonCameraFollow : MonoBehaviour
{
    [Header("Takip Ayarları")]
    [Tooltip("Kameranın takip edeceği araç (Transform).")]
    public Transform target;

    [Tooltip("Kameranın aracın merkezine göre konumu (X, Y, Z). Kokpit pozisyonunu buradan ayarlayın.")]
    public Vector3 positionOffset = new Vector3(0f, 0.8f, 0.3f);

    void LateUpdate()
    {
        // Eğer bir hedef atanmamışsa, hata vermemesi için fonksiyondan çık.
        if (target == null)
        {
            Debug.LogWarning("Kamera takip edecek bir hedef (Target) bulamıyor!");
            return;
        }

        // === DEĞİŞİKLİK BURADA ===
        // Aracın rotasyonunu aldıktan sonra, kamerayı Y ekseninde (kendi etrafında) 180 derece döndürüyoruz.
        // Bu işlem, kameranın aracın baktığı yönün tam tersine bakmasını sağlar.
        transform.rotation = target.rotation * Quaternion.Euler(0f, 180f, 0f);

        // Kameranın pozisyonunu ayarla.
        // Bu satırın değişmesine gerek yok, çünkü pozisyonu hala aracın kendi koordinat sistemine göre alıyor.
        transform.position = target.TransformPoint(positionOffset);
    }
}