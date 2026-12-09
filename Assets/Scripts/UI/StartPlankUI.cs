using UnityEngine;

public class StartPlankUI : MonoBehaviour
{
  private static readonly int closeHash = Animator.StringToHash("Close");

  private Animator animator;

  public void Close()
  {
    animator.SetTrigger(closeHash); 
  }

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }
}
