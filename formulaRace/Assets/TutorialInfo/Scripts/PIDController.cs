// PIDController.cs

using UnityEngine;

[System.Serializable] // Bu satır, Unity Inspector'da BotController'ın içinde görünmesini sağlar
public class PIDController
{
    [Tooltip("Oransal: Hatanın büyüklüğüne göre anlık tepki verir.")]
    public float Kp = 1f;

    [Tooltip("İntegral: Zamanla biriken hataları düzelterek aracı tam çizgiye oturtur.")]
    public float Ki = 0f;

    [Tooltip("Türevsel: Hatanın değişim hızına bakarak yalpalamayı (sallanmayı) önler.")]
    public float Kd = 0.1f;

    private float oncekiHata = 0f;
    private float toplamHata = 0f;

    /// <summary>
    /// PID hesaplamasını yapar ve direksiyon/gaz için -1 ile 1 arasında bir çıktı verir.
    /// </summary>
    /// <param name="hata">Botun ideal çizgiden ne kadar saptığı.</param>
    /// <returns>-1 (tam sol/fren) ile 1 (tam sağ/gaz) arasında bir değer.</returns>
    public float Hesapla(float hata)
    {
        // İntegral terimi (geçmişteki hataların toplamı)
        toplamHata += hata * Time.fixedDeltaTime;
        // İntegral teriminin aşırı büyümesini engellemek için sınırlama (çok önemli!)
        toplamHata = Mathf.Clamp(toplamHata, -10f, 10f);

        // Türevsel terimi (hatanın değişim hızı)
        float hataDegisimi = (hata - oncekiHata) / Time.fixedDeltaTime;
        oncekiHata = hata;

        // PID formülünün uygulanması
        float cikti = (Kp * hata) + (Ki * toplamHata) + (Kd * hataDegisimi);

        // Sonucun -1 ile 1 arasında kalmasını garantile
        return Mathf.Clamp(cikti, -1f, 1f);
    }
}