using System;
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

  [Header("UI")]
  public ContractUI contractUI;
  public ButtonUI confirmButtonUI;

  public static ContractManager Instance;

  public void ShowContract()
  {
    FillInformation();
    contractUI.Open();
  }

  public void ConfirmContract()
  {
    if (spentTime <= 0 || spentTime > remainingTime) return;

    ConfirmInformation();

    contractUI.Close();
    confirmButtonUI.Close();
  }

  public void FailQuota()
  {
    ballsDispenser.Deactivate();
  }

  public void CompleteQuota()
  {
    ballsDispenser.Deactivate();
  }

  public void CompleteContract()
  {
    
  }

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    contractUI.OnInputValueChange += OnContractTimeValueChange;
    confirmButtonUI.OnClick += ConfirmContract;
  }

  private void OnContractTimeValueChange(string value)
  {
    if (int.TryParse(value, out int result))
    {
      if (result >= 1 && result <= remainingTime)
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
  }

  private void FillInformation()
  {
    contractUI.SetCompleteQuotas(completedQuotas, quotas.Length);
    contractUI.SetNextRequiredQuota(quotas[nextQuotaIndex]);
    contractUI.SetRemainingTime((int)(remainingTime - usedTime));
  }
}
