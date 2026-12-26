using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TileBoard board;
    [SerializeField] private TileGrid grid;
    [SerializeField] private CanvasGroup gameOver;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI hiscoreText;


    public adMobScript admobScriptInstance;

    private int score;
    public int Score => score;
    public bool testCheck;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        }

        if(testCheck)
        admobScriptInstance.LoadBannerAd();
    }

    private void Start()
    {
        NewGame();
        admobScriptInstance.showInterstitialAd();
    }


    public void homeButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void NewGame()
    {
        // reset score
        SetScore(0);
        hiscoreText.text = LoadHiscore().ToString();

        // hide game over screen
        gameOver.alpha = 0f;
        gameOver.interactable = false;

        // update board state
        //board.ClearBoard();
        //board.CreateTile();
        //board.CreateTile();
        //board.CreateTile();
        //board.CreateTile();
       
            for (int x = grid.cells.Length - 1; x > grid.cells.Length - 6; x--)
            {
                board.CreateTileNewRow(x);
            }
       
        board.enabled = true;
    }

    public void newGameAgain()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene());
        admobScriptInstance.showRewarded(1);
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void rewardNewGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GameOver()
    {
        board.enabled = false;
        gameOver.interactable = true;

        StartCoroutine(Fade(gameOver, 1f, 1f));

    }

    public void GameOver2()
    {
        board.enabled = false;
        gameOver.interactable = true;

        StartCoroutine(Fade(gameOver, 1f, 0.001f));
    }

    private IEnumerator Fade(CanvasGroup canvasGroup, float to, float delay = 0f)
    {
        yield return new WaitForSeconds(delay);

        float elapsed = 0f;
        float duration = 0.5f;
        float from = canvasGroup.alpha;

        while (elapsed < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = to;
    }

    public void IncreaseScore(int points)
    {
        SetScore(score + points);
    }

    private void SetScore(int score)
    {
        this.score = score;
        scoreText.text = score.ToString();

        SaveHiscore();
    }

    private void SaveHiscore()
    {
        int hiscore = LoadHiscore();

        if (score > hiscore) {
            PlayerPrefs.SetInt("hiscore", score);
        }
    }

    private int LoadHiscore()
    {
        return PlayerPrefs.GetInt("hiscore", 0);
    }

    public void OnDestroy()
    {
        admobScriptInstance.destroyBannerAd();
    }

}
