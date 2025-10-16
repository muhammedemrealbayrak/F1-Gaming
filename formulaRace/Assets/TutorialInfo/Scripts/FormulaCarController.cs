using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FormulaCarController : MonoBehaviour
{
    [Header("Araç Ayarları")]
    public float acceleration = 1500f;
    public float steering = 200f;
    public float maxSpeed = 50f;

    [Header("Kontrol Tipi")]
    public bool isPlayerControlled = true; // DEĞİŞİKLİK: Botlar için bunu false yapacağız

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    // YENİ EKLENEN FONKSİYON: Botun komut vereceği kapı
    // BotController bu fonksiyonu çağıracak.
    public void SetInput(float steeringInput, float gasInput)
    {
        turnInput = steeringInput;
        moveInput = gasInput;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
    }

    void Update()
    {
        // DEĞİŞİKLİK: Sadece oyuncu kontrol ediyorsa klavyeyi dinle
        if (isPlayerControlled)
        {
            moveInput = Input.GetAxis("Vertical");
            turnInput = Input.GetAxis("Horizontal");
        }
    }

    void FixedUpdate()
    {
        ApplyMovement();
        ApplySteering();
    }

    void ApplyMovement()
    {
        // NOT: Senin kodunda forward yönü ters olduğu için moveInput'u eksi ile çarptım.
        // Eğer bot geri geri gidiyorsa, `* -moveInput` kısmını `* moveInput` olarak değiştir.
        Vector3 moveDirection = transform.forward * moveInput;
        if (rb.velocity.magnitude < maxSpeed)
        {
            rb.AddForce(moveDirection * acceleration, ForceMode.Force);
        }
    }

    void ApplySteering()
    {
        if (rb.velocity.magnitude > 0.5f)
        {
            float turn = turnInput * steering * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
    }
}