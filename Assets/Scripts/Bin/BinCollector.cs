using System;
using UnityEngine;

public class BinCollector : MonoBehaviour
{
  public Action<Ball> OnCollect;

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
    OnCollect?.Invoke(ball);
  }
}
