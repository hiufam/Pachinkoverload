using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
  [Header("UI")]
  public StartPlankUI startPlankUI;

  public static GameManager Instance;

  [Header("Debug")]
  public bool isGamePaused = false;
  public bool isGameStarted = false;

  private void Awake()
  {
    Instance = this;
  }
  
  public void StartGame()
  {
    isGameStarted = true;

    startPlankUI.Close();

    ItemsManager.Instance.GenerateCards();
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
