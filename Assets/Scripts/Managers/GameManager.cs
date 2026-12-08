using UnityEngine;

public class GameManager : MonoBehaviour
{
  public static GameManager Instance;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    QuotaManager.Instance.Reset();
    QuotaManager.Instance.SetQuota(10000);
    QuotaManager.Instance.StartTimer();
  }
}
