using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonUI : MonoBehaviour
{
  private static readonly int closeHash = Animator.StringToHash("Close");
  private static readonly int openHash = Animator.StringToHash("Open");

  [Header("UI")]
  public Button button;

  public UnityAction OnClick; 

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

  private void Start()
  {
    button.onClick.AddListener(OnClick);
  }
}
