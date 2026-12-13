using System;
using System.Collections;
using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;

public class ContractManager : MonoBehaviour
{
  [Header("Attributes")]
  public float remainingTime = 300f;
  public float usedTime = 0f;
  public float spentTime = 0f;
  public int[] quotas;
  public int completedQuotas = 0;
  public int nextQuotaIndex = 0;

  [Header("Objects")]
  public BallsDispenser ballsDispenser;
  public GameObject collector;

  [Header("UI")]
  public ContractUI contractUI;
  public FailContractUI failContractUI;
  public SuccessContractUI successContractUI;
  public ButtonUI confirmButtonUI;
  public ButtonUI retryButtonUI;
  public StickerUI completeQuotaStickerUI;

  [Header("SFX")]
  public AudioClip successSound;
  public AudioClip failSound;

  public static ContractManager Instance;

  public Action OnQuotaCompleted;
  public Action OnQuotaFailed;

  public void ShowContract()
  {
    FillInformation();
    contractUI.Open();
  }

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    QuotaManager.Instance.OnTimerEnd += CheckQuota;
   
    confirmButtonUI.OnClick += ConfirmContract;
    retryButtonUI.OnClick += ResetContract;

    contractUI.OnInputValueChange += OnContractTimeValueChange;
  }

  private void CheckQuota()
  {
    QuotaManager.Instance.MultiplyQuota();

    if (QuotaManager.Instance.IsQuotaCompleted())
    {
      CompleteQuota();
    } 
    else
    {
      FailQuota();
    }
  }

  private void FailQuota()
  {
    ballsDispenser.Deactivate();

    failContractUI.Open();
    retryButtonUI.Open();

    OnQuotaFailed?.Invoke();

    SoundFXManager.Instance.PlaySoundFXClip(failSound, transform, 0.25f, pitch: 1f);
  }

  private void CompleteQuota()
  {
    ballsDispenser.Deactivate();
    contractUI.ResetInput();

    nextQuotaIndex = Math.Min(nextQuotaIndex + 1, quotas.Length - 1);
    completedQuotas += 1;

    SoundFXManager.Instance.PlaySoundFXClip(successSound, transform, 0.25f, pitch: 1f);

    if (completedQuotas >= quotas.Length)
    {
      successContractUI.Open();
      retryButtonUI.Open();

      return;
    }

    completeQuotaStickerUI.Open();

    GameManager.Instance.EndRound();

    StartCoroutine(Delay(2f, () =>
    {
      completeQuotaStickerUI.Close();
      ItemsManager.Instance.GenerateCards();
    }));
    // ShowContract();

    OnQuotaCompleted?.Invoke();
  }

  private void CompleteContract()
  {
    
  }

  private void ConfirmContract()
  {
    if (spentTime <= 0 || spentTime > remainingTime) return;

    ConfirmInformation();

    contractUI.Close();
    confirmButtonUI.Close();
  }

  private void ResetContract()
  {
    GameManager.Instance.RestartGame();
  }

  private void OnContractTimeValueChange(string value)
  {
    if (int.TryParse(value, out int result))
    {
      if (result >= 1 && result <= (remainingTime - usedTime))
      {
        spentTime = result;
        confirmButtonUI.Open();
      }
      else {
        spentTime = 0;
        confirmButtonUI.Close();
      }
    }
    else {
      spentTime = 0;
      confirmButtonUI.Close();
    }
  }

  private void ConfirmInformation()
  {
    QuotaManager.Instance.Reset();
    QuotaManager.Instance.SetQuota(quotas[nextQuotaIndex]);
    QuotaManager.Instance.StartTimer(spentTime);

    usedTime += spentTime;
    spentTime = 0f;

    ballsDispenser.Activate();

    GameManager.Instance.StartRound();
  }

  private void FillInformation()
  {
    contractUI.SetCompleteQuotas(completedQuotas, quotas.Length);
    contractUI.SetNextRequiredQuota(quotas[nextQuotaIndex]);
    contractUI.SetRemainingTime((int)(remainingTime - usedTime));
  }

  private IEnumerator Delay(float time = 2f, Action action = null)
  {
    yield return new WaitForSeconds(time);
    action?.Invoke();
  }
}
