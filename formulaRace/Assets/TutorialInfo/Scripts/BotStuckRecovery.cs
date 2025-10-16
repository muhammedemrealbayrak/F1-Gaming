// BotStuckRecovery.cs

using UnityEngine;

public class BotStuckRecovery : MonoBehaviour
{
    [Header("Sıkışma Tespiti Ayarları")]
    [Tooltip("Botun hızı bu değerin altına düşerse, sıkışmış olma ihtimali var demektir.")]
    public float stuckThresholdSpeed = 0.5f;
    [Tooltip("Botun hızı bu kadar saniye boyunca düşük kalırsa, sıkıştığı kabul edilir.")]
    public float timeUntilStuck = 2.0f;

    [Header("Kurtarma Ayarları")]
    [Tooltip("Sıkıştıktan sonra ne kadar süre geri gidecek?")]
    public float reverseDuration = 1.5f;
    [Tooltip("Geri giderken ne kadar sert direksiyon çevirecek?")]
    [Range(0.1f, 1f)]
    public float reverseSteeringStrength = 1.0f;

    // Durumları yönetmek için bir enum
    private enum RecoveryState { Driving, Reversing }
    private RecoveryState currentState = RecoveryState.Driving;

    // Gerekli bileşen referansları
    private BotController botController;
    private FormulaCarController arabaKontrolcusu;
    private Rigidbody rb;

    // Zamanlayıcılar
    private float stuckCheckTimer = 0f;
    private float reversingTimer = 0f;
    private float reverseSteerDirection = 1f; // Geri giderken hangi yöne döneceği (1 veya -1)

    void Start()
    {
        // Gerekli bileşenleri otomatik olarak al
        botController = GetComponent<BotController>();
        arabaKontrolcusu = GetComponent<FormulaCarController>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Durum makinesi: O anki duruma göre ilgili fonksiyonu çalıştır
        switch (currentState)
        {
            case RecoveryState.Driving:
                CheckIfStuck();
                break;
            case RecoveryState.Reversing:
                PerformReversing();
                break;
        }
    }

    private void CheckIfStuck()
    {
        // Eğer arabanın hızı belirlenen eşikten düşükse, zamanlayıcıyı artır
        if (rb.velocity.magnitude < stuckThresholdSpeed)
        {
            stuckCheckTimer += Time.deltaTime;
        }
        else
        {
            // Hız normalse zamanlayıcıyı sıfırla
            stuckCheckTimer = 0f;
        }

        // Eğer zamanlayıcı belirlenen süreyi aştıysa, kurtarma moduna geç
        if (stuckCheckTimer >= timeUntilStuck)
        {
            StartReversing();
        }
    }

    private void StartReversing()
    {
        currentState = RecoveryState.Reversing; // Durumu "Geri Gitme" olarak değiştir
        stuckCheckTimer = 0f; // Sıkışma zamanlayıcısını sıfırla
        reversingTimer = reverseDuration; // Geri gitme süresini başlat

        // Geri giderken sağa mı yoksa sola mı döneceğini rastgele belirle
        reverseSteerDirection = (Random.value > 0.5f) ? 1f : -1f;

        // Normal yapay zeka beynini geçici olarak devre dışı bırak! Bu çok önemli.
        botController.enabled = false;

        Debug.Log(gameObject.name + " sıkıştı! Kurtarma moduna geçiliyor.");
    }

    private void PerformReversing()
    {
        // Geri gitme süresini azalt
        reversingTimer -= Time.deltaTime;

        // Eğer süre dolduysa, normale dön
        if (reversingTimer <= 0f)
        {
            StopReversing();
            return;
        }

        // Arabaya direkt olarak geri gitme ve dönme komutlarını gönder
        // PID veya başka bir şey olmadan, direkt olarak!
        arabaKontrolcusu.SetInput(reverseSteerDirection * reverseSteeringStrength, -1f); // -1f = Tam geri gaz
    }

    private void StopReversing()
    {
        currentState = RecoveryState.Driving; // Durumu "Normal Sürüş" olarak değiştir

        // Normal yapay zeka beynini tekrar devreye al!
        botController.enabled = true;

        Debug.Log(gameObject.name + " kurtarma tamamlandı. Normal sürüşe devam ediliyor.");
    }
}