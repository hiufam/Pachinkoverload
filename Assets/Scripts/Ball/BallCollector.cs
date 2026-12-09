using UnityEngine;

public class BallCollector : MonoBehaviour
{
  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Ball ball))
    {
      BallsPool.Instance.pool.Release(ball);
    }
  }
}
