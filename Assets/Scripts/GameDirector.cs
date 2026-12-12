using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 導演：管理分數、倒數時間、UI、遊戲結束
public class GameDirector : MonoBehaviour
{
    public Text moneyText;
    public Text timerText;
    public Text resultText;
    public CoinFactory factory;
    public float gameTime = 60f;

    public bool IsGameOver { get; private set; }

    int money;
    float timeLeft;

    void Start()
    {
        timeLeft = gameTime;
        resultText.text = "";
        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver)
        {
            if (RestartPressed())
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }
        UpdateUI();
    }

    // 由角色呼叫
    public void AddMoney(int amount)
    {
        if (IsGameOver) return;
        money += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        moneyText.text = "Money: $" + money;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }

    void EndGame()
    {
        IsGameOver = true;
        factory.enabled = false;

        foreach (CoinItem coin in FindObjectsByType<CoinItem>(FindObjectsSortMode.None))
        {
            Destroy(coin.gameObject);
        }

        resultText.text = "TIME UP!\nTotal: $" + money + "\nPress R to Restart";
    }

    bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }
}
