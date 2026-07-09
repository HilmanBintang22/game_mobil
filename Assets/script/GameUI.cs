using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public static GameUI instance;

    [Header("Panel UI")]
    public GameObject panelGameOver;
    public GameObject panelMenang;

    [Header("Text UI")]
    public TMP_Text waktuText;
    public TMP_Text skorText;
    public TMP_Text paketText;

    [Header("Panel Tambahan")]
    public GameObject panelPause;
    public GameObject panelSettings;

    private bool isPaused = false;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (panelGameOver != null) panelGameOver.SetActive(false);
        if (panelMenang != null) panelMenang.SetActive(false);
        if (panelPause != null) panelPause.SetActive(false);
        if (panelSettings != null) panelSettings.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.instance == null)
            return;

        if (waktuText != null)
        {
            waktuText.text =
                "Waktu : " +
                Mathf.Ceil(GameManager.instance.waktuSisa).ToString();
        }

        if (skorText != null)
        {
            skorText.text =
                "Skor : " +
                GameManager.instance.skorSaatIni.ToString();
        }

        if (paketText != null)
        {
            paketText.text =
                "Paket : " +
                GameManager.instance.paketTerkirim +
                "/" +
                GameManager.instance.totalPaket;
        }
    }

    public void TampilkanGameOver()
    {
        if (panelGameOver != null)
            panelGameOver.SetActive(true);
    }

    public void TampilkanMenang()
    {
        if (panelMenang != null)
            panelMenang.SetActive(true);
    }

    public void TombolRestart()
    {
        GameManager.instance.RestartGame();
    }

    public void TombolLevelSelanjutnya()
    {
        GameManager.instance.LevelSelanjutnya();
    }

    public void TombolMainMenu()
    {
        Time.timeScale = 1f; // Pastikan waktu jalan lagi sebelum ke Main Menu
        GameManager.instance.KembaliMainMenu();
    }

    // --- FUNGSI PAUSE & SETTINGS ---
    public void TogglePause()
    {
        // Jangan bisa pause kalau game sudah tamat / game over
        if (panelGameOver != null && panelGameOver.activeSelf) return;
        if (panelMenang != null && panelMenang.activeSelf) return;

        isPaused = !isPaused;
        
        if (isPaused)
        {
            if (panelPause != null) panelPause.SetActive(true);
            Time.timeScale = 0f; // Hentikan waktu
        }
        else
        {
            if (panelPause != null) panelPause.SetActive(false);
            if (panelSettings != null) panelSettings.SetActive(false); // Tutup settings juga kalau sedang buka
            Time.timeScale = 1f; // Lanjutkan waktu
        }
    }

    public void BukaSettings()
    {
        // Bisa dibuka dari Pause atau Victory
        if (panelPause != null) panelPause.SetActive(false);
        if (panelMenang != null) panelMenang.SetActive(false);
        if (panelSettings != null) panelSettings.SetActive(true);
    }

    public void TutupSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(false);
        
        // Cek darimana dia buka settings
        if (isPaused) 
        {
            if (panelPause != null) panelPause.SetActive(true);
        }
        else if (GameManager.instance.paketTerkirim >= GameManager.instance.totalPaket)
        {
            // Kalau dia buka dari layar Menang
            if (panelMenang != null) panelMenang.SetActive(true);
        }
    }
}   