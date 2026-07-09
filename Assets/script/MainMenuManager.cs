using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Untuk tombol dan slider

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject panelMainMenu;
    public GameObject panelSettings;
    public GameObject panelPilihLevel;

    [Header("Tombol Level (UI)")]
    public Button tombolLevel1;
    public Button tombolLevel2;
    public Button tombolLevel3;

    [Header("Audio Settings")]
    public Slider sliderBGM;
    public Slider sliderSFX;
    public AudioSource bgmSource; // Masukkan AudioSource lagu menu ke sini

    void Start()
    {
        // Kembalikan volume BGM menjadi 100% (Normal) saat berada di Main Menu
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ModeGameplay(false);
        }

        // Tampilkan main menu, sembunyikan yang lain
        KembaliKeMenuUtama();

        // Load status level dari PlayerPrefs (Default: Level 1 yang kebuka = 1)
        int levelTerbuka = PlayerPrefs.GetInt("LevelTerbuka", 1);
        
        // Atur tombol level bisa ditekan atau tidak dan buat MENGGELAP jika terkunci
        KunciAtauBukaTombol(tombolLevel1, true); // Selalu kebuka
        KunciAtauBukaTombol(tombolLevel2, levelTerbuka >= 2);
        KunciAtauBukaTombol(tombolLevel3, levelTerbuka >= 3);
        
        // Load Pengaturan Audio
        if (sliderBGM != null) {
            sliderBGM.value = PlayerPrefs.GetFloat("VolumeBGM", 0.5f);
            sliderBGM.onValueChanged.AddListener(UbahVolumeBGM);
        }
        if (sliderSFX != null) {
            sliderSFX.value = PlayerPrefs.GetFloat("VolumeSFX", 1f);
            sliderSFX.onValueChanged.AddListener(UbahVolumeSFX);
        }
        
        UbahVolumeBGM(PlayerPrefs.GetFloat("VolumeBGM", 0.5f));
    }

    // Fungsi canggih untuk mematikan tombol dan menggelapkan warnanya!
    private void KunciAtauBukaTombol(Button tombol, bool terbuka)
    {
        if (tombol == null) return;

        tombol.interactable = terbuka;

        // JIKA TERKUNCI: Gelapkan warnanya. 
        // JIKA TERBUKA: Biarkan saja warna aslinya dari Inspector (jangan diotak-atik!)
        if (!terbuka)
        {
            // Ambil komponen gambar dari tombol
            Image gambarTombol = tombol.GetComponent<Image>();
            if (gambarTombol != null)
            {
                gambarTombol.color = new Color(0.15f, 0.15f, 0.15f, 0.95f); // Warna Sangat Hitam Pekat (Terkunci)
            }

            // Menggelapkan SEMUA Teks atau Ikon yang ada di dalam tombol tersebut!
            TMPro.TextMeshProUGUI[] teksDiDalam = tombol.GetComponentsInChildren<TMPro.TextMeshProUGUI>();
            foreach (TMPro.TextMeshProUGUI teks in teksDiDalam)
            {
                teks.color = new Color(0.2f, 0.2f, 0.2f, 0.8f); // Abu-abu super gelap
            }
        }
    }

    public void BukaPilihLevel()
    {
        Debug.Log("[Sistem Menu] Membuka Layar Pemilihan Level...");
        panelMainMenu.SetActive(false);
        panelSettings.SetActive(false);
        panelPilihLevel.SetActive(true);
    }

    public void KembaliKeMenuUtama()
    {
        Debug.Log("[Sistem Menu] Kembali ke Halaman Utama.");
        if(panelMainMenu) panelMainMenu.SetActive(true);
        if(panelSettings) panelSettings.SetActive(false);
        if(panelPilihLevel) panelPilihLevel.SetActive(false);
    }

    public void PilihLevel(string namaLevel)
    {
        Debug.Log("[Sistem Menu] Pemain memilih level: " + namaLevel + ". Memuat arena...");
        SceneManager.LoadScene(namaLevel);
    }

    public void BukaPengaturan()
    {
        Debug.Log("[Sistem Menu] Membuka menu Pengaturan Audio.");
        panelMainMenu.SetActive(false);
        panelSettings.SetActive(true);
        panelPilihLevel.SetActive(false);
    }

    public void UbahVolumeBGM(float nilai)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetVolumeBGM(nilai);
        }
        else 
        {
            // Fallback (jika tidak ada AudioManager)
            PlayerPrefs.SetFloat("VolumeBGM", nilai);
            if(bgmSource != null) bgmSource.volume = nilai;
        }
    }

    public void UbahVolumeSFX(float nilai)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetVolumeSFX(nilai);
        }
        else
        {
            PlayerPrefs.SetFloat("VolumeSFX", nilai);
        }
    }

    public void KeluarGame()
    {
        Debug.Log("[Sistem] Keluar dari game ditekan...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
