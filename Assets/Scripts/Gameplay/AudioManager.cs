using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("=== SUMBER AUDIO (AUDIO SOURCE) ===")]
    [SerializeField] private AudioSource bgmSource; // Khusus musik latar (loop)
    [SerializeField] private AudioSource sfxSource; // Khusus efek suara sekali jalan

    [Header("=== KLIP SUARA (AUDIO CLIP) ===")]
    public AudioClip backgroundMusic; // Bagian Background Music
    public AudioClip biteSound;       // Bagian Bite (makan ikan)
    public AudioClip levelUpSound;    // Bagian Level Up (ikan tumbuh / naik level)
    public AudioClip gameOverSound;   // Bagian Game Over (dimakan predator / kalah)

    private GameManager gameManager;
    private FishInteractionDetector interactionDetector;
    private PlayerGrowth playerGrowth;

    void Awake()
    {
        // Reset dan pasang instance dengan aman (aman meski Domain Reload dimatikan)
        if (instance == null || instance == this)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Otomatis mengambil 2 komponen AudioSource pada GameObject ini
        AudioSource[] sources = GetComponents<AudioSource>();
        if (bgmSource == null && sources.Length > 0)
        {
            bgmSource = sources[0];
        }
        if (sfxSource == null && sources.Length > 1)
        {
            sfxSource = sources[1];
        }

        // Cari skrip gameplay secara otomatis
        gameManager = FindAnyObjectByType<GameManager>();
        interactionDetector = FindAnyObjectByType<FishInteractionDetector>();
        if (interactionDetector != null)
        {
            playerGrowth = interactionDetector.GetComponent<PlayerGrowth>();
        }

        // Matikan skrip audio bawaan lama agar suara beep proseduralnya tidak bentrok
        GameplayAudioFeedback oldFeedback = FindAnyObjectByType<GameplayAudioFeedback>();
        if (oldFeedback != null)
        {
            oldFeedback.enabled = false;
        }
    }

    void OnEnable()
    {
        if (interactionDetector != null)
            interactionDetector.FishConsumed += HandleFishConsumed;

        if (playerGrowth != null)
            playerGrowth.SizeLevelChanged += HandleSizeLevelChanged;

        if (gameManager != null)
            gameManager.GameStateChanged += HandleGameStateChanged;
    }

    void OnDisable()
    {
        if (interactionDetector != null)
            interactionDetector.FishConsumed -= HandleFishConsumed;

        if (playerGrowth != null)
            playerGrowth.SizeLevelChanged -= HandleSizeLevelChanged;

        if (gameManager != null)
            gameManager.GameStateChanged -= HandleGameStateChanged;
    }

    void Start()
    {
        PlayBackground();
    }

    // ==========================================
    // PENANGKAP EVENT OTOMATIS DARI GAMEPLAY
    // ==========================================
    private void HandleFishConsumed(Fish fish)
    {
        PlayBite();
    }

    private void HandleSizeLevelChanged(int newSizeLevel)
    {
        PlayLevelUp();
    }

    private void HandleGameStateChanged(GameState state)
    {
        // Musik baru menyala saat tombol Start/Play di DALAM game ditekan
        if (state == GameState.Playing)
        {
            if (bgmSource != null && !bgmSource.isPlaying)
            {
                PlayBackground();
            }
        }
        else if (state == GameState.GameOver)
        {
            PlayGameOver();
        }
    }

    // ==========================================
    // 1. BAGIAN BACKGROUND MUSIC (BGM)
    // ==========================================
    public void PlayBackground()
    {
        if (bgmSource != null && backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.loop = true; // Musik berputar berulang terus
            bgmSource.Play();
        }
    }

    public void StopBackground()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    // ==========================================
    // 2. BAGIAN BITE (SAAT MAKAN IKAN KECIL)
    // ==========================================
    public void PlayBite()
    {
        if (sfxSource != null && biteSound != null)
        {
            sfxSource.pitch = Random.Range(0.95f, 1.1f); // Sedikit variasi nada agar tidak monoton
            sfxSource.PlayOneShot(biteSound);
        }
    }

    // ==========================================
    // 3. BAGIAN LEVEL UP (SAAT UKURAN / LEVEL NAIK)
    // ==========================================
    public void PlayLevelUp()
    {
        if (sfxSource != null && levelUpSound != null)
        {
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(levelUpSound);
        }
    }

    // ==========================================
    // 4. BAGIAN GAME OVER (SAAT KALAH / DIMAKAN)
    // ==========================================
    public void PlayGameOver()
    {
        // Hentikan musik latar agar suara Game Over terdengar jelas
        StopBackground();

        if (sfxSource != null && gameOverSound != null)
        {
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(gameOverSound);
        }
    }
}