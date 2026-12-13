using UnityEngine;

public class GoldHopper : MonoBehaviour
{
  private readonly static int closeHash = Animator.StringToHash("Close");
  private readonly static int openHash = Animator.StringToHash("Open");

  [Header("Attributes")]
  public bool doublePoint = false;

  [Header("Objects")]
  public SlotMachine slotMachine;
  public Hopper hopper;

  [Header("Debug")]
  public bool isOpen = true;

  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  private void Start()
  {
    hopper.OnCollect += OnCollectBall;
    slotMachine.OnSpinEnd += OnSlotMachineEnd;

    GameManager.Instance.OnRoundStart += OnRoundStart;
  }

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(ItemType.GoldHopperDoublePoint))
    {
      doublePoint = true;
    }
  }

  private void Open()
  {
    animator.ResetTrigger(closeHash);
    animator.SetTrigger(openHash);

    isOpen = true;
  }

  private void Close()
  {
    animator.ResetTrigger(openHash);
    animator.SetTrigger(closeHash);
  
    isOpen = false;
  }

  private void OnCollectBall(Ball ball)
  {
    if (!isOpen) return;

    Collect(ball);
    slotMachine.Spin();
    Close();
  }

  private void OnSlotMachineEnd(SlotItem? slotItem)
  {
    if (isOpen) return;
    Open();
  }

  private void Collect(Ball ball)
  {
    if (QuotaManager.Instance.isOver) return;

    if (doublePoint)
    {
      QuotaManager.Instance.AddPoint(ball.point * 10);
    }
    else
    {
      QuotaManager.Instance.AddPoint(ball.point);      
    }
  }
}
