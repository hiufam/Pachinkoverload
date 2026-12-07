using UnityEngine;

public class Player : MonoBehaviour
{
  [Header("Objects")]
  public BallsDispenser ballsDispenser;

  private void Start()
  {
    ballsDispenser.Activate();
  }
}
