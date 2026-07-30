using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField] private GameState currentState = GameState.Playing;
    public GameState CurrentState => currentState;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnApplicationQuit() => SaveProgress();

    private void Start() => LoadProgress();

    public void SetState(GameState state)
    {
        currentState = state;
        Time.timeScale = state == GameState.Paused ? 0f : 1f;
    }

    public void TogglePause() =>
        SetState(currentState == GameState.Paused ? GameState.Playing : GameState.Paused);

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("CurrentDay", DayManager.instance != null ? DayManager.instance.currentDay : 1);
        PlayerPrefs.SetInt("Coins", PlayerManager.instance != null ? PlayerManager.instance.coin : 0);
        PlayerPrefs.Save();
    }

    public void LoadProgress()
    {
        if (DayManager.instance != null)
        {
            DayManager.instance.currentDay = PlayerPrefs.GetInt("CurrentDay", 1);
            DayManager.instance.StartDay();
        }
        PlayerManager.instance?.SetCoins(PlayerPrefs.GetInt("Coins", 0));
    }
}
