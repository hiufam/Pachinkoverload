using UnityEngine;

public class Bin : MonoBehaviour
{
  [Header("Objects")]
  public BallsDispenser subBallsDispenser;
  public BinCollector binCollector;

  private void Start()
  {
    binCollector.OnCollect += OnCollect;
  }

  private void OnCollect(Ball ball)
  {
    subBallsDispenser.NormalDispense(ball);
  }
}
