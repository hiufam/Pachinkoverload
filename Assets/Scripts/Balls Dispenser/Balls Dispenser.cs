using System;
using System.Collections;
using System.ComponentModel;
using UnityEngine;


public class BallsDispenser : MonoBehaviour
{
  [Serializable, ReadOnly(true)]
  public struct BallsDispenseDebugNode
  {
    public Vector2 direction;
  }

  [Header("Attributes")]
  public float dispenseRate = 0.5f;
  public float angle = 0f;
  public float force = 0f;
  public float glorpChance = 0.1f;
  public float goldBallChance = 0.2f;
  public bool main = false;
  public bool allowGlorpBall = false;
  public bool allowGoldBall = false;
  public bool allowRubyBall = false;
  public bool onlyGoldBall = false;
  public bool onlyNormalBall = false;

  [Header("Objects")]
  public Transform shootPosition; 

  [Header("Debug")]
  public BallsDispenseDebugNode debugNode;

  private Vector2 direction = Vector2.zero;
  private Coroutine dispenseCoroutine; 

  public void Set(float angle, float force)
  {
    this.force = force;
    this.angle = angle;
  }

  public void OnChangeForce(float value)
  {
    force = value;
  }

  public void Activate()
  {
    if (dispenseCoroutine == null)
    {
      float radians = angle * Mathf.Deg2Rad;
      direction = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));

      dispenseCoroutine = StartCoroutine(Dispense());

      // Debug
      debugNode.direction = direction;
    }
  }

  public void Deactivate()
  {
    if (dispenseCoroutine != null)
    {
      StopCoroutine(dispenseCoroutine);
      dispenseCoroutine = null;
    }
  }

  public void NormalDispense(Ball collectedBall = null)
  {
    Shoot(force, direction, collectedBall);
  }

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart; 

    float radians = angle * Mathf.Deg2Rad;
    direction = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));

    // Debug
    debugNode.direction = direction;
  }

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(ItemType.DispenserFirerateIncrease))
    {
        dispenseRate = 0.12f;
    }

    if (ItemsManager.Instance.HasItem(ItemType.GlorpBall))
    {
      allowGlorpBall = true;
    } 

    if (ItemsManager.Instance.HasItem(ItemType.GoldBallChanceIncrease))
    {
      allowGoldBall = true;
    }

    if (ItemsManager.Instance.HasItem(ItemType.Redball))
    {
      allowRubyBall = true;
    }
  }

  private void Shoot(float force, Vector2 direction, Ball collectedBall = null)
  {
    Ball ball = BallsPool.Instance.pool.Get();

    ball.transform.position = shootPosition.position;

    bool isGlorpBall = false;
    bool isGoldBall = false;
    bool isRubyBall = false;

    if (allowGlorpBall && main)
    {
      isGlorpBall = UnityEngine.Random.value < glorpChance;
    }

    if (allowGoldBall && main)
    {
      isGoldBall = UnityEngine.Random.value < goldBallChance;
      
      if (isGoldBall)
      {
        isGlorpBall = false;
      }
    }

    if (!main)
    {
      isGoldBall = true;

      if (allowRubyBall && collectedBall && (collectedBall.isGoldBall || collectedBall.isRubyBall))
      {
        isRubyBall = true;
        isGoldBall = false;
      }
    }

    if (onlyGoldBall)
    {
      isGoldBall = true;
    }

    if (onlyNormalBall)
    {
      isGlorpBall = false;
      isGoldBall = false;
      isRubyBall = false;
    }
    
    ball.Init(isGlorpBall, isGoldBall, isRubyBall);
    ball.ApplyForce(force * direction);
  }

  private IEnumerator Dispense()
  {
    float elapsedTime = 0f;

    while (elapsedTime < dispenseRate)
    {
      elapsedTime += Time.deltaTime;
      
      if (elapsedTime >= dispenseRate)
      {
        Shoot(force, direction);
        elapsedTime = 0f;
      }

      yield return null;
    }
  }
}
