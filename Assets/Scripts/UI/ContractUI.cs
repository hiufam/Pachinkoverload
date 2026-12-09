using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class ContractUI : MonoBehaviour
{
  private static readonly int closeHash = Animator.StringToHash("Close");
  private static readonly int openHash = Animator.StringToHash("Open");

  [Header("UI")]
  public TextMeshProUGUI completedQuotasDisplay;
  public TextMeshProUGUI nextRequiredQuotaDisplay;
  public TextMeshProUGUI remainingTimeDisplay;
  public TMP_InputField inputField;

  public UnityAction<string> OnInputValueChange;

  private Animator animator;

  public void ResetInput()
  {
    inputField.text = "";
  }

  public void SetCompleteQuotas(int finished, int total)
  {
    completedQuotasDisplay.SetText("Completed Quotas:\n{0}/{1}", finished, total);
  }

  public void SetNextRequiredQuota(int value)
  {
    nextRequiredQuotaDisplay.SetText("Next Required Quota:\n{0}p", value);
  }

  public void SetRemainingTime(int value)
  {
    remainingTimeDisplay.SetText("Remaining Life Time:\n{0} seconds", value);
  }
  public void Open()
  {
    animator.ResetTrigger(closeHash);
    animator.SetTrigger(openHash); 
  }

  public void Close()
  {
    animator.ResetTrigger(openHash);
    animator.SetTrigger(closeHash); 
  }

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  private void Start()
  {
    inputField.onValueChanged.AddListener(OnInputValueChange);
  }
}
