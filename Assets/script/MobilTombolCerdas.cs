using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))] // Memastikan tombol ini punya gambar/area sentuh
public class MobilTombolCerdas : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum JenisTombol { Kiri, Kanan, Gas, Rem }
    
    [Header("Pilih Fungsi Tombol Ini:")]
    public JenisTombol fungsiTombol;

    private CarController mobil;
    private Image gambarTombol;

    void Start()
    {
        // Mencari mobil secara otomatis tanpa perlu manual drag di inspector!
        // Menggunakan API terbaru Unity agar tidak muncul warning warna kuning.
        mobil = FindAnyObjectByType<CarController>();

        if (mobil == null)
        {
            Debug.LogError("[MobilTombolCerdas] Gawat! CarController tidak ditemukan di scene. Pastikan mobil punya script CarController!");
        }
        
        // Pastikan tombol ini bisa disentuh (Raycast Target otomatis ON)
        gambarTombol = GetComponent<Image>();
        if (gambarTombol != null)
        {
            gambarTombol.raycastTarget = true;
        }

        // Paksa rotasi Y dan X menjadi 0 agar tombol tidak pernah "membelakangi" layar
        // Ini akan otomatis memperbaiki bug rotasi 180 derajat yang bikin tombol Kiri mati!
        Vector3 rotasiAman = transform.localEulerAngles;
        rotasiAman.x = 0;
        rotasiAman.y = 0;
        transform.localEulerAngles = rotasiAman;
        
        // Memastikan ukuran tombol jika tadinya terbalik karena rotasi
        if (fungsiTombol == JenisTombol.Kiri)
        {
            Vector3 scaleAman = transform.localScale;
            scaleAman.x = -Mathf.Abs(scaleAman.x); // Paksa menghadap kiri menggunakan Scale
            transform.localScale = scaleAman;
        }
        else
        {
            Vector3 scaleAman = transform.localScale;
            scaleAman.x = Mathf.Abs(scaleAman.x); // Paksa menghadap kanan
            transform.localScale = scaleAman;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (mobil == null) return;

        // Panggil fungsi di CarController sesuai dengan pilihan fungsi tombol
        switch (fungsiTombol)
        {
            case JenisTombol.Kiri:
                mobil.TekanKiri();
                break;
            case JenisTombol.Kanan:
                mobil.TekanKanan();
                break;
            case JenisTombol.Gas:
                mobil.TekanGas();
                break;
            case JenisTombol.Rem:
                mobil.TekanRem();
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (mobil == null) return;

        // Lepas tekanan sesuai fungsi
        switch (fungsiTombol)
        {
            case JenisTombol.Kiri:
                mobil.LepasKiri();
                break;
            case JenisTombol.Kanan:
                mobil.LepasKanan();
                break;
            case JenisTombol.Gas:
                mobil.LepasGas();
                break;
            case JenisTombol.Rem:
                mobil.LepasRem();
                break;
        }
    }
}
