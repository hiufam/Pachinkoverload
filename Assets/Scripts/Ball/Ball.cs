using Unity.Mathematics;
using UnityEngine;

public class Ball : MonoBehaviour
{
  [Header("Attributes")]
  public int point = 1;
  public bool isGlorpBall = false;
  public bool isGoldBall = false;
  public float2 weights;
  public float2 linearDamping;

  [Header("Objects")]
  public Sprite defaultSprite;
  public Sprite glorpSprite;
  public Sprite goldSprite;

  private Rigidbody2D rb;
  private Collider2D cl;
  private SpriteRenderer spriteRenderer;

  public void Init(bool isGlorpBall = false, bool isGoldBall = false)
  {
    this.isGlorpBall = isGlorpBall;
    this.isGoldBall = isGoldBall;

    float randomWeight = UnityEngine.Random.Range(weights.x, weights.y);
    float randomLinearDamping = UnityEngine.Random.Range(linearDamping.x, linearDamping.y);
    
    rb.mass = randomWeight;
    rb.linearDamping = randomLinearDamping;

    if (isGlorpBall)
    {
      spriteRenderer.sprite = glorpSprite;
    }
    else if (isGoldBall)
    {
      spriteRenderer.sprite = goldSprite;
      point = 2;
    }
    else
    {
      spriteRenderer.sprite = defaultSprite;
      point = 1;
    }
  }

  public void ApplyForce(Vector2 force)
  {
    rb.AddForce(force);
  }

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (isGlorpBall && collision.gameObject.TryGetComponent(out Ball ball))
    {
      Collect(ball);
    }
  }

  private void Collect(Ball ball)
  {
    if (QuotaManager.Instance.isOver) return;

    QuotaManager.Instance.AddPoint(ball.point);

    if (ball.isActiveAndEnabled)
    {
      BallsPool.Instance.pool.Release(ball);
    }
  }
}
