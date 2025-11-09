using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Player player;
    private int score;
    public Text scoreText;
    public GameObject playButton;
    public GameObject gameOver;
    //public GameObject winPanel; // اختياري لو تبي تظهر شاشة فوز
     
    // 🎵 الأصوات
    public AudioSource backgroundSource;
    public AudioSource sfxSource; // مؤثرات
    public AudioClip hitSound;
    public AudioClip gameOverSound;
    public AudioClip winSound;

    private bool gameWon = false;

    public GameObject levelButton;
    public GameObject easyButton;
    public GameObject hardButton;
    private string difficulty = "Easy"; // الوضع الافتراضي
    public GameObject logo; // logo

    private void Awake()
    {
        Application.targetFrameRate = 60;

        Pause();
    }

    private void Start()
    {
        // إخفاء أزرار الصعوبة بالبداية
        easyButton.SetActive(false);
        hardButton.SetActive(false);

        // تشغيل موسيقى الخلفية
        backgroundSource.loop = true;
        backgroundSource.Play();
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false; 
    }

    public void GameOver()
    {
         if (gameWon) return;

        // 💥 تشغيل صوت الاصطدام + الجيم أوفر
        sfxSource.PlayOneShot(hitSound);
        sfxSource.PlayOneShot(gameOverSound);


        gameOver.SetActive(true);
        playButton.SetActive(true);
        levelButton.SetActive(true);
        Pause();
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();

        // 🏆 شرط الفوز
        if (score >= 20) // إذا اجتاز 20 أنبوب مثلاً
        {
            WinGame();
        }
    }
    
    public void WinGame()
    {
        gameWon = true;
        sfxSource.PlayOneShot(winSound);
        Pause();
        playButton.SetActive(true);
        levelButton.SetActive(true);
        /*if (winPanel) winPanel.SetActive(true);
        Debug.Log("You Win!");*/
    }

    public void Play()
    {

        logo.SetActive(false);
        score = 0;
        scoreText.text = score.ToString();

        gameOver.SetActive(false);
        playButton.SetActive(false);

        // ✅ إخفاء أزرار الصعوبة عند بدء اللعب
        easyButton.SetActive(false);
        hardButton.SetActive(false);
        levelButton.SetActive(false);


        Time.timeScale = 1f;
        player.enabled = true;

        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for (int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }

        Debug.Log("Game started on difficulty: " + difficulty);
    }
    
    // 👇 دوال التحكم في الأزرار
    public void OnLevelButtonClicked()
    {
        levelButton.SetActive(false);
        easyButton.SetActive(true);
        hardButton.SetActive(true);
    }

    public void OnEasyClicked()
{
    difficulty = "Easy";
    player.strength = 5f; // القوة الافتراضية عند الضغط (الطيران)
    PlayerPrefs.SetFloat("PipeSpacing", 3f); // مسافة أكبر بين الأعمدة
    Debug.Log("Selected difficulty: Easy");
}

    public void OnHardClicked()
{
    difficulty = "Hard";
    player.strength = 8f; // زيادة سرعة الرفرفة
    PlayerPrefs.SetFloat("PipeSpacing", 0f); // تقليل المسافة بين الأعمدة
    Debug.Log("Selected difficulty: Hard");
}
}
