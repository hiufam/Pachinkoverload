using Unity.Mathematics;
using UnityEngine;

public class Ball : MonoBehaviour
{
  [Header("Attributes")]
  public int point = 1;
  public float2 weights;
  public float2 linearDamping;

  private Rigidbody2D rb;
  private Collider2D cl;

  public void Init()
  {
    float randomWeight = UnityEngine.Random.Range(weights.x, weights.y);
    float randomLinearDamping = UnityEngine.Random.Range(linearDamping.x, linearDamping.y);
    
    rb.mass = randomWeight;
    rb.linearDamping = randomLinearDamping;
  }

  public void ApplyForce(Vector2 force)
  {
    rb.AddForce(force);
  }

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
  }
}
