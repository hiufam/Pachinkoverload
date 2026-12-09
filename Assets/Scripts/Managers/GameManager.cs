using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
  public static GameManager Instance;

  [Header("Debug")]
  public bool isGamePaused = false;
  public bool isGameStarted = false;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    StartGame();
  }

  
  public void StartGame()
  {
    isGameStarted = true;

    ContractManager.Instance.ShowContract();

    // QuotaManager.Instance.Reset();
    // QuotaManager.Instance.SetQuota(10000);
    // QuotaManager.Instance.StartTimer();
  }

  public void StopGame()
  {
    isGameStarted = false;
  }

  public void RestartGame()
  {
    ReloadScene();
    UnPauseGame();
  }

  public void PauseGame()
  {
    Time.timeScale = 0f;
    isGamePaused = true;
  }
  
  public void UnPauseGame()
  {
    Time.timeScale = 1f;
    isGamePaused = false;
  }

  private void ReloadScene()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
  }
}
