using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Pengaturan Gerakan Mobil")]
    public float kecepatanMaks = 20f;         // Kecepatan maksimal (m/s)
    public float akselerasi = 8f;             // Seberapa cepat mobil mencapai kecepatan maks
    public float kecepatanBelok = 120f;       // Kecepatan rotasi belok (Telah dinaikkan agar tajam!)
    public float perlambatanOtomatis = 2.5f;  // Gaya gesek (Coasting) saat gas dilepas, bukan ngerem dadakan!

    [Header("Referensi Roda (Drag dari Hierarchy)")]
    public Transform rodaFrontLeft;           // FL
    public Transform rodaFrontRight;          // FR
    public Transform rodaRearLeft;            // RL
    public Transform rodaRearRight;           // RR

    [Header("Pengaturan Roda")]
    public float jarakRoda = 0.4f;            // Radius roda diperkecil agar putaran terlihat kencang
    // Jika roda tidak berputar dengan benar, coba ubah nilai ini ke -1
    public float arahRotasiRoda = 1f;

    // Variabel internal
    private float kecepatanSaatIni = 0f;
    private Rigidbody rb;

    [Header("Input Mobile (Internal)")]
    public float inputMobileVertikal = 0f;
    public float inputMobileHorizontal = 0f;

    private Vector3 pusatMassaAsli;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Auto-assign roda
        if (rodaFrontLeft == null) rodaFrontLeft = transform.Find("FL");
        if (rodaFrontRight == null) rodaFrontRight = transform.Find("FR");
        if (rodaRearLeft == null) rodaRearLeft = transform.Find("RL");
        if (rodaRearRight == null) rodaRearRight = transform.Find("RR");

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.mass = 1000f;
        rb.linearDamping = 1f;
        rb.angularDamping = 3f;
        
        // KUNCI ANTI PATAH-PATAH
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        pusatMassaAsli = rb.centerOfMass;
        // Turunkan sedikit pusat massa agar tidak gampang terbalik, tapi jangan terlalu rendah
        rb.centerOfMass = pusatMassaAsli + Vector3.down * 0.4f;
    }

    void Update()
    {
        TangkapInput();
        PutarRoda();

        if (AudioManager.instance != null)
        {
            float rasioKecepatan = Mathf.Abs(kecepatanSaatIni) / kecepatanMaks;
            AudioManager.instance.AturPitchMesin(rasioKecepatan);
        }
    }

    void FixedUpdate()
    {
        if (Mathf.Abs(kecepatanSaatIni) > 0.1f)
        {
            // MENGGUNAKAN ADDFORCE: Paling natural, tidak akan nyangkut/terbang di jalan potongan
            // Kita cari selisih kecepatan yang diinginkan dengan kecepatan saat ini
            Vector3 targetMaju = transform.forward * kecepatanSaatIni;
            Vector3 selisih = targetMaju - rb.linearVelocity;
            selisih.y = 0; // Biarkan gravitasi berjalan alami

            // Dorong mobil dengan gaya pegas (halus namun kuat)
            rb.AddForce(selisih * 5f, ForceMode.Acceleration);

            // Belokan manual
            float arahBelok = inputHorizontalTarget * kecepatanBelok * Time.fixedDeltaTime;
            if (kecepatanSaatIni < 0) arahBelok = -arahBelok; 
            
            Quaternion rotasi = Quaternion.Euler(0, arahBelok, 0);
            rb.MoveRotation(rb.rotation * rotasi);
        }
        else
        {
            // Rem pelan-pelan saat tidak ditekan
            Vector3 selisihRem = Vector3.zero - rb.linearVelocity;
            selisihRem.y = 0;
            rb.AddForce(selisihRem * 2f, ForceMode.Acceleration);
        }

        // Anti-Jatuh ke Jurang
        if (transform.position.y < -10f)
        {
            transform.position = new Vector3(0, 3f, 0);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            kecepatanSaatIni = 0;
        }
    }

    // Fungsi tambahan untuk mendeteksi mobil menabrak apa saja
    void OnCollisionEnter(Collision tabrakan)
    {
        // Menyembunyikan log agar Console tidak kepenuhan (Spam)
        // Debug.Log("[Fisika] DIAAAR! Mobil menabrak objek: " + tabrakan.gameObject.name);
    }

    private float inputVertikalTarget = 0f;
    private float inputHorizontalTarget = 0f;

    void TangkapInput()
    {
        // Pengecekan platform cerdas!
        if (Application.isMobilePlatform)
        {
            // Di HP (Android/iOS): MATIKAN TOTAL sensor kemiringan (GetAxis), murni 100% gunakan tombol UI
            inputVertikalTarget = Mathf.Clamp(inputMobileVertikal, -1f, 1f);
            inputHorizontalTarget = Mathf.Clamp(inputMobileHorizontal, -1f, 1f);
        }
        else
        {
            // Di PC (Unity Editor/Windows): Gabungkan Keyboard dan klik UI
            float inputVertikal = Input.GetAxisRaw("Vertical") + inputMobileVertikal;
            inputVertikalTarget = Mathf.Clamp(inputVertikal, -1f, 1f);

            float inputHorizontal = Input.GetAxisRaw("Horizontal") + inputMobileHorizontal;
            inputHorizontalTarget = Mathf.Clamp(inputHorizontal, -1f, 1f);
        }

        // Hitung kecepatan target
        float kecepatanTarget = inputVertikalTarget * kecepatanMaks;

        // Lerp kecepatan agar ada akselerasi dan deselerasi mulus (Mencegah kaku)
        if (inputVertikalTarget != 0)
            kecepatanSaatIni = Mathf.Lerp(kecepatanSaatIni, kecepatanTarget, akselerasi * Time.deltaTime);
        else
            kecepatanSaatIni = Mathf.Lerp(kecepatanSaatIni, 0, perlambatanOtomatis * Time.deltaTime);
    }

    private float totalPutaranRoda = 0f;

    void PutarRoda()
    {
        // Hitung derajat putaran berdasarkan kecepatan
        float kelilingRoda = 2 * Mathf.PI * jarakRoda;
        float derajatPerDetik = (kecepatanSaatIni / kelilingRoda) * 360f * arahRotasiRoda;
        totalPutaranRoda += derajatPerDetik * Time.deltaTime;

        // Visual Roda Depan Membelok (Steering) max 35 derajat
        float sudutBelokVisual = inputHorizontalTarget * 35f;

        // Terapkan Putaran (Sumbu X) dan Belokan (Sumbu Y)
        if (rodaFrontLeft) rodaFrontLeft.localRotation = Quaternion.Euler(totalPutaranRoda, sudutBelokVisual, 0);
        if (rodaFrontRight) rodaFrontRight.localRotation = Quaternion.Euler(totalPutaranRoda, sudutBelokVisual, 0);
        
        if (rodaRearLeft) rodaRearLeft.localRotation = Quaternion.Euler(totalPutaranRoda, 0, 0);
        if (rodaRearRight) rodaRearRight.localRotation = Quaternion.Euler(totalPutaranRoda, 0, 0);
    }

    public void TekanGas() { inputMobileVertikal = 1f; }
    public void LepasGas() { if (inputMobileVertikal > 0) inputMobileVertikal = 0f; }

    public void TekanRem() { inputMobileVertikal = -1f; }
    public void LepasRem() { if (inputMobileVertikal < 0) inputMobileVertikal = 0f; }

    public void TekanKiri() { inputMobileHorizontal = -1f; }
    public void LepasKiri() { if (inputMobileHorizontal < 0) inputMobileHorizontal = 0f; }

    public void TekanKanan() { inputMobileHorizontal = 1f; }
    public void LepasKanan() { if (inputMobileHorizontal > 0) inputMobileHorizontal = 0f; }
}