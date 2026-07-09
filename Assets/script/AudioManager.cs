using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    private float faktorVolumeBGM = 1f; // 1 = Normal, 0.5 = Saat Main Game

    [Header("Pengaturan Audio Mixer")]
    public AudioMixer mainMixer;

    [Header("Sumber Suara (Opsional untuk efek langsung)")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioSource engineSource; // Sumber suara mesin sentral
    
    [Header("Pengaturan Nada Mesin")]
    public float pitchMesinMinimal = 0.8f;
    public float pitchMesinMaksimal = 2.5f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Bawa AudioManager ke semua level!

            // KUNCI PENTING: Bawa juga BGM ke level selanjutnya!
            if (bgmSource != null && bgmSource.gameObject != gameObject)
            {
                bgmSource.transform.SetParent(transform); 
            }

            // KUNCI PENTING: Bawa juga SFX ke level selanjutnya!
            if (sfxSource != null && sfxSource.gameObject != gameObject)
            {
                sfxSource.transform.SetParent(transform);
            }

            // KUNCI PENTING: Bawa juga Suara Mesin ke level selanjutnya!
            if (engineSource != null && engineSource.gameObject != gameObject)
            {
                engineSource.transform.SetParent(transform);
            }

            // Otomatis bikin speaker (AudioSource) untuk SFX kalau belum ada!
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
            
            // Otomatis hubungkan SFX dan Suara Mesin ke Mixer SFX
            if (mainMixer != null)
            {
                UnityEngine.Audio.AudioMixerGroup[] groups = mainMixer.FindMatchingGroups("SFX");
                if (groups.Length > 0) 
                {
                    if (sfxSource != null) sfxSource.outputAudioMixerGroup = groups[0];
                    if (engineSource != null) engineSource.outputAudioMixerGroup = groups[0];
                }
            }
        }
        else
        {
            // [BUGFIX] Hancurkan speaker BGM dari scene baru agar tidak bertabrakan (Double)!
            if (bgmSource != null && bgmSource.gameObject != gameObject) Destroy(bgmSource.gameObject);
            if (sfxSource != null && sfxSource.gameObject != gameObject) Destroy(sfxSource.gameObject);
            if (engineSource != null && engineSource.gameObject != gameObject) Destroy(engineSource.gameObject);
            
            Destroy(gameObject); 
            return;
        }
    }

    private void Start()
    {
        // Ambil pengaturan volume (0.0001 sampai 1)
        float volumeBGM = PlayerPrefs.GetFloat("VolumeBGM", 0.75f);
        float volumeSFX = PlayerPrefs.GetFloat("VolumeSFX", 1f);
        
        SetVolumeBGM(volumeBGM);
        SetVolumeSFX(volumeSFX);
    }

    public void SetVolumeBGM(float volume)
    {
        // Hindari log10(0) yang bikin error
        float nilaiVolume = Mathf.Max(volume, 0.0001f);
        PlayerPrefs.SetFloat("VolumeBGM", nilaiVolume);
        
        // Terapkan faktor reduksi (Jika sedang main game, turunkan 50%)
        float volumeAktual = nilaiVolume * faktorVolumeBGM;
        
        // Konversi persentase slider (0-1) ke Decibel (-80 sampai 0)
        if (mainMixer != null) 
            mainMixer.SetFloat("BGMVolume", Mathf.Log10(volumeAktual) * 20f);
    }

    // Fungsi untuk dipanggil dari GameManager atau MainMenuManager
    public void ModeGameplay(bool isGameplay)
    {
        faktorVolumeBGM = isGameplay ? 0.35f : 1f; // Dikembalikan ke 35% karena dirasa paling pas!
        SetVolumeBGM(PlayerPrefs.GetFloat("VolumeBGM", 0.75f)); // Segarkan volume

        // Matikan suara mesin di Main Menu, Nyalakan saat main game!
        if (engineSource != null)
        {
            engineSource.volume = isGameplay ? 1f : 0f;
        }
    }

    public void AturPitchMesin(float rasioKecepatan)
    {
        if (engineSource != null && engineSource.clip != null)
        {
            engineSource.pitch = Mathf.Lerp(pitchMesinMinimal, pitchMesinMaksimal, rasioKecepatan);
            
            if (Time.timeScale == 0)
                engineSource.volume = 0;
            else
                engineSource.volume = 1;
        }
    }

    public void SetVolumeSFX(float volume)
    {
        float nilaiVolume = Mathf.Max(volume, 0.0001f);
        PlayerPrefs.SetFloat("VolumeSFX", nilaiVolume);
        
        if (mainMixer != null) 
            mainMixer.SetFloat("SFXVolume", Mathf.Log10(nilaiVolume) * 20f);
    }
    
    public void MainkanSFX(AudioClip klip)
    {
        // Failsafe: Jika sfxSource tiba-tiba hilang/hancur, buat baru secara instan!
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            
            if (mainMixer != null)
            {
                UnityEngine.Audio.AudioMixerGroup[] groups = mainMixer.FindMatchingGroups("SFX");
                if (groups.Length > 0) sfxSource.outputAudioMixerGroup = groups[0];
            }
        }

        if (klip != null)
        {
            Debug.Log("[Audio] Memutar efek suara: " + klip.name);
            sfxSource.PlayOneShot(klip);
        }
        else
        {
            Debug.LogWarning("[Audio] Gagal memutar suara! Klip audionya kosong (null).");
        }
    }
}
