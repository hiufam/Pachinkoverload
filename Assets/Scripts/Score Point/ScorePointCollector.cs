using UnityEngine;

public class ScorePointCollector : MonoBehaviour
{
  private static readonly int PopHash = Animator.StringToHash("Pop");
  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.TryGetComponent(out ScorePoint scorePoint))
    {
      scorePoint.PlayScoreSound();
      ScorePointPool.Instance.pool.Release(scorePoint);
      Pop();
    }
  }

  private void Pop()
  {
    animator.SetTrigger(PopHash);
  }
}
