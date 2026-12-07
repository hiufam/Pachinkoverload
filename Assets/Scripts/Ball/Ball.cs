using UnityEngine;

public class Ball : MonoBehaviour
{
  private Rigidbody2D rb;

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
  }

  public void ApplyForce(Vector2 force)
  {
    rb.AddForce(force);
  }
}
