using System;
using UnityEngine;

public class Hopper : MonoBehaviour
{
  public Action<Ball> OnCollect;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Ball ball))
    {
      BallsPool.Instance.pool.Release(ball);
      OnCollect?.Invoke(ball);
    }
  }
}
