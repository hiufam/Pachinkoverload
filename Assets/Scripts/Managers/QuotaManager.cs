using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class QuotaManager : MonoBehaviour
{
  [Header("Attributes")]
  public int quota;
  public float quotaTime = 60f;

  [Header("UI")]
  public TextMeshPro quotaText;
  public TextMeshPro pointText;
  public TextMeshProUGUI timeText;

  [Header("Debug")]
  public int point;
  public int excessPoints = 0;
  public int prevPoints;
  public int prevQuota;
  public bool isOver = true;
  public float remainingTime = 0f;

  public Action OnTimerEnd;

  public static QuotaManager Instance;

  private Coroutine timeCoroutine;

  private void Awake()
  {
    Instance = this;
  }

  public bool IsQuotaCompleted()
  {
    if (
      (ContractManager.Instance.usedTime >= ContractManager.Instance.remainingTime) && 
      (ContractManager.Instance.completedQuotas < ContractManager.Instance.quotas.Length) && point < quota)
    {
      return false;
    }

    return point >= quota;
  }


  public void MultiplyQuota()
  {
    if (ItemsManager.Instance.HasItem(ItemType.FinalPointsMultipiler))
    {
      point = (int)(point * 1.5f);
      SetPointText();
    }
  }

  public int GetExcessPoints()
  {
    if (ItemsManager.Instance.HasItem(ItemType.ExcessPointsCarry))
    {
      return Math.Max(0, prevPoints - prevQuota);
    }
    return 0;
  }

  public void SetQuota(int value)
  {
    quota = value;
    point = GetExcessPoints();

    SetQuotaText();
    SetPointText();
  }

  public void AddPoint(int value = 1)
  {
    point += value;
    SetPointText();
  }

  public void Reset()
  {
    prevPoints = point;
    prevQuota = quota;
    point = 0;
    quota = 0;
    SetPointText();
    SetQuotaText();
  }

  public void StartTimer(float time, bool checkItem = true)
  {
    quotaTime = time;

    if (ItemsManager.Instance.HasItem(ItemType.StartTimeIncrease) && checkItem)
    {
      quotaTime += 16f;
    }

    if (timeCoroutine != null)
    {
      StopCoroutine(timeCoroutine);
      timeCoroutine = null;
    }

    timeCoroutine = StartCoroutine(Timer());
  }

  private void SetQuotaText()
  {
    string str = string.Format("Quota:\n{0}p", quota.ToString());
    quotaText.SetText(str);
  }
  
  private void SetPointText()
  {
    string str = string.Format("Current:\n{0}p", point.ToString());
    pointText.SetText(str);
  }

  private void SetTimeText(float value)
  {
    int minutes = (int)(value / 60);
    int seconds = (int)(value - minutes * 60f);

    string str = string.Format("{0} {1}", minutes.ToString("D2"), seconds.ToString("D2"));
    timeText.SetText(str);   
  }

  private IEnumerator Timer()
  {
    isOver = false;

    float elapsedTime = 0f;

    while (elapsedTime < quotaTime)
    {
      elapsedTime += Time.deltaTime;

      remainingTime = quotaTime - elapsedTime;
      
      SetTimeText(Mathf.Max(0, remainingTime));
      yield return null;
    }

    isOver = true;

    OnTimerEnd?.Invoke();
  }
}
