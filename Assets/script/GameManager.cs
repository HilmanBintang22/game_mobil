using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Pengaturan Game")]
    public float waktuMulai = 60f;
    public int totalPaket = 3;

    [Header("Level")]
    public bool adaLevelSelanjutnya = true;
    public string namaLevelSelanjutnya = "Level2";

    [HideInInspector] public float waktuSisa;
    [HideInInspector] public int skorSaatIni = 0;
    [HideInInspector] public int paketTerkirim = 0;
    [HideInInspector] public bool gameAktif = true;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    [Header("Panel Tutorial & Pause")]
    public GameObject panelTutorial;
    public TMPro.TextMeshProUGUI teksTutorial; // Tarik objek Teks dari Canvas ke sini
    public GameObject panelPause; // <-- Tambahan untuk fitur Pause
    
    [Header("Pengaturan Audio (Pause Menu)")]
    public GameObject panelPengaturan; // Panel pop-up pengaturan suara
    public UnityEngine.UI.Slider sliderBGM;
    public UnityEngine.UI.Slider sliderSFX;

    [Header("Konten Tutorial")]
    public string judulTutorial = "MISI LEVEL 1";
    [TextArea(4, 6)] 
    public string isiPesanTutorial = "Kirim 3 paket sebelum waktu habis!";

    private void Start()
    {
        Debug.Log("[GameManager] Sistem inisialisasi level...");
        waktuSisa = waktuMulai;
        paketTerkirim = 0;
        skorSaatIni = 0;

        // Turunkan volume BGM agar suara mobil & koin lebih dominan!
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ModeGameplay(true);
        }

        // Sembunyikan panel pengaturan dan pause saat awal game
        if (panelPause != null) panelPause.SetActive(false);
        if (panelPengaturan != null) panelPengaturan.SetActive(false);

        // Load pengaturan Audio (Sama persis seperti Main Menu)
        if (sliderBGM != null) {
            sliderBGM.value = PlayerPrefs.GetFloat("VolumeBGM", 0.5f);
            sliderBGM.onValueChanged.AddListener(UbahVolumeBGM);
        }
        if (sliderSFX != null) {
            sliderSFX.value = PlayerPrefs.GetFloat("VolumeSFX", 1f);
            sliderSFX.onValueChanged.AddListener(UbahVolumeSFX);
        }

        if (panelTutorial != null)
        {
            Debug.Log("[GameManager] Menampilkan Panel Tutorial Misi. Waktu dijeda sementara.");
            gameAktif = false;
            
            // Memaksa Panel dan Parent-nya (jika ada) untuk hidup kembali!
            if (panelTutorial.transform.parent != null)
            {
                panelTutorial.transform.parent.gameObject.SetActive(true);
            }
            panelTutorial.SetActive(true);
            
            // Menggabungkan Judul dan Isi dengan format warna Emas, Rata Kiri untuk isi, dan Shadow Hitam Otomatis!
            if (teksTutorial != null)
            {
                teksTutorial.text = "<font=\"LiberationSans SDF\" material=\"LiberationSans SDF - Drop Shadow\"><color=#FFD700><align=center><size=130%><b>" + judulTutorial + "</b></size></align>\n\n" + 
                                    "<align=left><size=100%><b>" + isiPesanTutorial + "</b></size></align></color></font>";
            }

            Time.timeScale = 0f; // Pause waktu
        }
        else
        {
            MulaiBermain();
        }
    }

    public void MulaiBermain()
    {
        Debug.Log("[GameManager] Pemain menekan Mulai. Timer 60 Detik Berjalan!");
        if (panelTutorial != null) panelTutorial.SetActive(false);
        gameAktif = true;
        Time.timeScale = 1f; // Jalankan waktu
    }

    private void Update()
    {
        if (!gameAktif)
            return;

        waktuSisa -= Time.deltaTime;

        if (waktuSisa <= 0)
        {
            waktuSisa = 0;
            Debug.Log("[GameManager] Waktu Habis! Memanggil layar Game Over...");
            GameOver();
        }
    }

    public void PaketTerkirim(int skor)
    {
        if (!gameAktif) return;

        paketTerkirim++;
        skorSaatIni += skor;
        // Waktu tidak ditambah agar durasi tetap murni 1 menit sesuai aturan UAS

        Debug.Log("[Tracking Pengiriman] Paket " + paketTerkirim + " / " + totalPaket + " berhasil diantar. Skor bertambah: " + skor);

        if (paketTerkirim >= totalPaket)
        {
            Debug.Log("[GameManager] Seluruh target paket berhasil dikirim!");
            GameSelesai();
        }
    }

    void GameOver()
    {
        gameAktif = false;
        Time.timeScale = 0f;

        if (GameUI.instance != null)
            GameUI.instance.TampilkanGameOver();
    }

    void GameSelesai()
    {
        gameAktif = false;
        Time.timeScale = 0f;

        int levelSekarang = SceneManager.GetActiveScene().buildIndex;
        int levelTerbuka = PlayerPrefs.GetInt("LevelTerbuka", 1);
        if (levelSekarang >= levelTerbuka) {
            PlayerPrefs.SetInt("LevelTerbuka", levelSekarang + 1);
            Debug.Log("[Sistem Level] Membuka paksa gembok Level " + (levelSekarang + 1) + " secara permanen di PlayerPrefs!");
        }

        Debug.Log("[GameManager] Menampilkan Layar Kemenangan (Level Complete).");
        if (GameUI.instance != null)
            GameUI.instance.TampilkanMenang();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // WAJIB: Reset waktu agar game tidak beku/freeze!
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LevelSelanjutnya()
    {
        Time.timeScale = 1f; // WAJIB: Reset waktu agar level selanjutnya tidak beku!
        if (!string.IsNullOrEmpty(namaLevelSelanjutnya))
        {
            SceneManager.LoadScene(namaLevelSelanjutnya);
        }
        else
        {
            Debug.LogWarning("Nama level selanjutnya belum diisi!");
        }
    }

    public void KembaliMainMenu()
    {
        Time.timeScale = 1f; // Pastikan waktu kembali normal saat ke Main Menu
        SceneManager.LoadScene("MainMenu");
    }

    // --- FUNGSI PAUSE GAME ---
    public void PauseGame()
    {
        if (!gameAktif) return; // Jangan bisa pause kalau game sudah selesai/kalah

        Debug.Log("[GameManager] Game di-Pause!");
        Time.timeScale = 0f; // Hentikan waktu
        
        if (panelPause != null) 
            panelPause.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!gameAktif) return;

        Debug.Log("[GameManager] Game Dilanjutkan (Resume)!");
        Time.timeScale = 1f; // Jalankan waktu kembali
        
        if (panelPause != null) panelPause.SetActive(false);
        if (panelPengaturan != null) panelPengaturan.SetActive(false);
    }

    // --- FUNGSI PENGATURAN AUDIO (COPAS DARI MAIN MENU) ---
    public void BukaPengaturan()
    {
        if (panelPause != null) panelPause.SetActive(false);
        if (panelPengaturan != null) panelPengaturan.SetActive(true);
    }

    public void TutupPengaturan()
    {
        if (panelPengaturan != null) panelPengaturan.SetActive(false);
        if (panelPause != null) panelPause.SetActive(true);
    }

    public void UbahVolumeBGM(float nilai)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetVolumeBGM(nilai);
        }
    }

    public void UbahVolumeSFX(float nilai)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetVolumeSFX(nilai);
        }
    }
}