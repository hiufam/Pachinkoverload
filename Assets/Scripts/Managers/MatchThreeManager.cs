using System;
using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class MatchThreeManager : MonoBehaviour
{
  [Header("Attributes")]
  public float dispenseTime = 3f;
  public float dispenseRate = 0.5f;

  [Header("Objects")]
  public Transform[] additionalBallsSpawnPoints;
  public BallsDispenser[] ballsDispensers;
  public SlotMachine slotMachine;

  private SlotItemType slotItemValue;

  private Coroutine dispenseCoroutine; 

  public void Activate()
  {
    if (dispenseCoroutine == null)
    {
      dispenseCoroutine = StartCoroutine(Dispense());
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
    slotMachine.OnSpinEnd += OnSpinEnd;
  }

  private void OnSpinEnd(SlotItem? slotItem)
  {
    if (slotItem == null || !GameManager.Instance.isGameStarted || !GameManager.Instance.isRoundStarted) return;

    slotItemValue = slotItem.Value.slotItemType;

    switch (slotItemValue)
    {
      case SlotItemType.Jackpot:
        Jackpot();
        break;

      case SlotItemType.MultiplyTwo:
        MultiplyTwo();
        break;

      case SlotItemType.TimeAdd:
        TimeAdd();
        break;

      case SlotItemType.NormalBall:
        NormalBall();
        break;

      case SlotItemType.GoldBall:
        GoldBall();
        break;
    }
  }

  private void GoldBall()
  {
    foreach (var ballsDispenser in ballsDispensers)
    {
      ballsDispenser.onlyGoldBall = true;

      if (!ballsDispenser.main)
      {
        ballsDispenser.Activate();
      }
    }

    StartCoroutine(Timer(dispenseTime, () =>
    {      
      foreach (var ballsDispenser in ballsDispensers)
      {
        ballsDispenser.onlyGoldBall = false;
        if (!ballsDispenser.main)
        {
          ballsDispenser.Deactivate();
        }
      }
    })); 
  }

  private void NormalBall()
  {
    Activate();

    StartCoroutine(Timer(dispenseTime, Deactivate));
  }

  private void TimeAdd()
  {
    QuotaManager.Instance.StartTimer(QuotaManager.Instance.remainingTime + 30f, checkItem: false);
  }

  private void MultiplyTwo()
  {
    QuotaManager.Instance.point *= 2;
  }

  private void Jackpot()
  {
    Activate();

    foreach (var ballsDispenser in ballsDispensers)
    {
      ballsDispenser.onlyGoldBall = true;

      if (!ballsDispenser.main)
      {
        ballsDispenser.Activate();
      }
    }

    StartCoroutine(Timer(dispenseTime, () =>
    {
      Deactivate();
      
      foreach (var ballsDispenser in ballsDispensers)
      {
        ballsDispenser.onlyGoldBall = false;
        if (!ballsDispenser.main)
        {
          ballsDispenser.Deactivate();
        }
      }
    }));
  }

  private void Shoot(Vector2 position)
  {
    Ball ball = BallsPool.Instance.pool.Get();

    ball.transform.position = position;    
    ball.Init(false, slotItemValue == SlotItemType.Jackpot || slotItemValue == SlotItemType.GoldBall, false);
  }


  private IEnumerator Dispense()
  {
    float elapsedTime = 0f;

    while (elapsedTime < dispenseRate)
    {
      elapsedTime += Time.deltaTime;
      
      if (elapsedTime >= dispenseRate)
      {
        for (int i = 0; i < additionalBallsSpawnPoints.Length; i++)
        {
          Transform spawnPoint = additionalBallsSpawnPoints[i];
          Shoot(spawnPoint.position);
        }

        elapsedTime = 0f;
      }

      yield return null;
    }
  }

  private IEnumerator Timer(float time, Action action)
  {
    yield return new WaitForSeconds(time);
    action?.Invoke();
  }
}
