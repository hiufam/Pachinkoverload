using UnityEngine;

public class FailContractUI : MonoBehaviour
{
  private static readonly int closeHash = Animator.StringToHash("Close");
  private static readonly int openHash = Animator.StringToHash("Open");

  private Animator animator;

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
}
