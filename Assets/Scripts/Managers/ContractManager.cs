using System;
using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;

public class ContractManager : MonoBehaviour
{
  [Header("Attributes")]
  public float remainingTime = 300f;
  public float usedTime = 0f;
  public int[] quotas;
  public int completedQuotas = 0;
  public int nextQuotaIndex = 0;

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
    contractUI.Close();
  }

  public void CompleteQuota()
  {
    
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
        confirmButtonUI.Open();
      }
      else
      {
        confirmButtonUI.Close();
      }
    }
  }

  private void FillInformation()
  {
    contractUI.SetCompleteQuotas(completedQuotas, quotas.Length);
    contractUI.SetNextRequiredQuota(quotas[nextQuotaIndex]);
    contractUI.SetRemainingTime((int)(remainingTime - usedTime));
  }
}
