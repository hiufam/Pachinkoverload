using System;
using UnityEngine;

public class Hopper : MonoBehaviour
{
  [Header("Attributes")]
  public bool dispenseGoldBall = false;
  public float dispenseGoldBallChance = 0.4f;

  [Header("Objects")]
  public BallsDispenser ballsDispenser;

  public Action<Ball> OnCollect;

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart;
  }

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(ItemType.SilverHopperReturnGoldBall))
    {
      dispenseGoldBall = true;
    }
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Ball ball))
    {
      BallsPool.Instance.pool.Release(ball);
      Collect(ball);  
    }
  }

  private void Collect(Ball ball)
  {
    if (QuotaManager.Instance.isOver) return;

    QuotaManager.Instance.AddPoint(ball.point);

    ScorePoint scorePoint = ScorePointPool.Instance.pool.Get();

    scorePoint.transform.position = transform.position;
    scorePoint.SetTarget(ContractManager.Instance.collector);

    if (dispenseGoldBall)
    {
      DispenseGoldBall();
    }

    OnCollect?.Invoke(ball);
  }

  private void DispenseGoldBall()
  {
    if (ballsDispenser == null) return;

    float dispenseChance = UnityEngine.Random.value;
    if (dispenseChance < dispenseGoldBallChance)
    {
      ballsDispenser.NormalDispense();
    }
  }
}
