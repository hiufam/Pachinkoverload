using UnityEngine;

public class GoldHopper : MonoBehaviour
{
  private readonly static int closeHash = Animator.StringToHash("Close");
  private readonly static int openHash = Animator.StringToHash("Open");

  [Header("Objects")]
  public SlotMachine slotMachine;
  public Hopper hopper;

  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  private void Start()
  {
    hopper.OnCollect += OnCollectBall;
  }

  private void Open()
  {
    animator.ResetTrigger(closeHash);
    animator.SetTrigger(openHash);
  }

  private void Close()
  {
    animator.ResetTrigger(openHash);
    animator.SetTrigger(closeHash);
  }

  private void OnCollectBall(Ball ball)
  {
    slotMachine.Spin();
    Close();
  }
}
