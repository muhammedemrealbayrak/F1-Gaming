// BotController.cs

using UnityEngine;
using System.Collections.Generic;

public class BotController : MonoBehaviour
{
    [Header("Yol Takibi")]
    [Tooltip("İçinde Waypoint_0, Waypoint_1... olan boş objeyi buraya sürükleyin.")]
    public Transform path;
    [Tooltip("Botun bir sonraki hedefe geçmek için yaklaşması gereken minimum mesafe.")]
    public float hedefGecisMesafesi = 5.0f;

    [Header("PID Kontrolcüleri")]
    public PIDController direksiyonPID;

    [Header("Referanslar")]
    [Tooltip("Arabanın üzerindeki FormulaCarController script'ini buraya sürükleyin.")]
    public FormulaCarController arabaKontrolcusu;

    private List<Transform> waypoints;
    private int mevcutWaypointIndex = 0;

    void Start()
    {
        // Oyuna başlarken Waypoint'leri listede topla
        waypoints = new List<Transform>();
        if (path != null)
        {
            foreach (Transform waypoint in path)
            {
                waypoints.Add(waypoint);
            }
        }
        else
        {
            Debug.LogError("Bot için bir 'path' (yol) atanmamış!", this.gameObject);
        }
    }

    void FixedUpdate()
    {
        if (waypoints.Count == 0 || arabaKontrolcusu == null) return;

        HedefiKontrolEt();
        AraciSur();
    }

    void HedefiKontrolEt()
    {
        if (Vector3.Distance(transform.position, waypoints[mevcutWaypointIndex].position) < hedefGecisMesafesi)
        {
            mevcutWaypointIndex++;
            if (mevcutWaypointIndex >= waypoints.Count)
            {
                mevcutWaypointIndex = 0; // Turu tamamla, başa dön
            }
        }
    }
// Bu fonksiyon BotController.cs script'inin içinde yer alıyor.

    void AraciSur()
    {
    // --- GEREKLİ KODLAR BAŞLANGICI ---

    // 1. "Rayın" Başlangıç ve Bitiş Noktalarını Belirle
    //==============================================================
    // Hedefimiz olan waypoint'ten bir önceki waypoint'i buluyoruz (Rayın başlangıcı)
    Vector3 oncekiWaypoint = waypoints[mevcutWaypointIndex == 0 ? waypoints.Count - 1 : mevcutWaypointIndex - 1].position;
    // Hedefimiz olan waypoint'i buluyoruz (Rayın sonu)
    Vector3 hedefWaypoint = waypoints[mevcutWaypointIndex].position;


    // 2. "Rayın" Kendisini ve Botun Pozisyonunu Vektör Olarak Hesapla
    //==============================================================
    // İki waypoint arasına çizdiğimiz hayali "tren rayını" (vektörü) hesapla
    Vector3 cizgiVektoru = (hedefWaypoint - oncekiWaypoint).normalized;

    // Botun, o anki pozisyonunun rayın başlangıcına göre konumunu (vektörünü) hesapla
    Vector3 botaGidenVektor = transform.position - oncekiWaypoint;


    // 3. Çizgiden Sapma Miktarını (Hatayı) Hesapla
    //==============================================================
    // İŞTE SİHİR BURADA: Bu satır, botun hayali çizgimizin ne kadar sağında (+)
    // veya solunda (-) kaldığını tek bir sayı olarak bize verir.
    float yanalHata = Vector3.Cross(cizgiVektoru, botaGidenVektor).y;


    // 4. Hatayı PID'ye Gönder ve Direksiyon Komutu Al
    //==============================================================
    // Hesapladığımız sapma miktarını ("hata") PID kontrolcüsüne veriyoruz.
    // O da bize -1 (tam sol) ile 1 (tam sağ) arasında bir direksiyon değeri veriyor.
    float direksiyonDegeri = direksiyonPID.Hesapla(yanalHata);


    // 5. Komutu Arabaya Uygula
    //==============================================================
    // PID'den gelen direksiyon değerini ve sabit bir gaz komutunu arabaya gönderiyoruz.
    arabaKontrolcusu.SetInput(-direksiyonDegeri, 1f);

    // --- GEREKLİ KODLAR SONU ---
    }
    // BotController.cs script'inin İÇİNE, en alta eklenecek fonksiyon

    /// <summary>
    /// En son başarıyla geçilen waypoint'in Transform'unu döndürür.
    /// BotCollisionRespawn script'i bu fonksiyonu kullanarak ışınlanma noktasını belirler.
    /// </summary>
    public Transform GetLastPassedWaypoint()
    {
        int lastPassedIndex;

        // Eğer mevcut hedefimiz listenin ilk waypoint'i (index 0) ise,
        // demek ki bir önceki turda listenin en sonundaki waypoint'i geçtik.
        if (mevcutWaypointIndex == 0)
        {
            lastPassedIndex = waypoints.Count - 1;
        }
        else
        {
            // Diğer tüm durumlarda, son geçtiğimiz waypoint mevcut hedeften bir öncekidir.
            lastPassedIndex = mevcutWaypointIndex - 1;
        }

        return waypoints[lastPassedIndex];
    }
}