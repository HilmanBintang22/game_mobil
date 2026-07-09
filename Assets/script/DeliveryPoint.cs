using UnityEngine;

public class DeliveryPoint : MonoBehaviour
{
    public int skor = 100;
    
    [Header("Suara Efek (Otomatis)")]
    private AudioClip suaraPaket;

    private void Start()
    {
        // Otomatis mencari dan memuat file MP3 koin dari folder Resources!
        suaraPaket = Resources.Load<AudioClip>("suara_koin");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.PaketTerkirim(skor);
            Debug.Log("[Fisika] Paket berhasil diambil!");

            // Mainkan suara koin!
            if (suaraPaket != null)
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.MainkanSFX(suaraPaket);
                }
                else
                {
                    // Trik Failsafe Dewa: Jika pemain langsung Play dari Level 3 (tanpa dari Main Menu),
                    // ciptakan speaker gaib instan di udara untuk memutar suaranya!
                    AudioSource.PlayClipAtPoint(suaraPaket, transform.position);
                }
            }

            Destroy(gameObject);
        }
    }
}