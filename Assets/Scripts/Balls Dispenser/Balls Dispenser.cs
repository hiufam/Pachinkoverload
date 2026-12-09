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
  public bool main = false;
  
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

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart; 
  }

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(ItemType.DispenserFirerateIncrease))
    {
        dispenseRate = 0.12f;
    } 
  }

  private void Shoot(float force, Vector2 direction)
  {
    Ball ball = BallsPool.Instance.pool.Get();

    ball.transform.position = shootPosition.position;
    
    ball.Init();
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
