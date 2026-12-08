using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public enum SlotItemType
{
  MultiplyTwo,
  NormalBall,
  GoldBall,
  TimeAdd,
  Jackpot,
}

[Serializable]
public struct SlotItem
{
  public int id;
  public SlotItemType slotItemType;
}

public class Slot : MonoBehaviour
{
  [Header("Attributes")]
  public int2 bounds = new int2(0, 5);
  public int step = 1;
  public int rotateTimes = 5;
  public float rotateSpeed = 10f;

  [Header("Objects")]
  public GameObject content;
  public SlotItem[] slotItems;

  [Header("Debug")]
  public SlotItem slotItem;

  private int rotatePosition;

  public SlotItem Rotate(int position)
  {
    int index = position % slotItems.Length;
    rotatePosition = index;

    StartCoroutine(Rotating(rotatePosition, rotateTimes, rotateSpeed));

    slotItem = slotItems[index];
    return slotItem;
  }

  private IEnumerator Rotating(int finalPosition, int rotateTimes, float rotateSpeed)
  {
    int currentRotateTimes = 0;
    
    while(true)
    {
      float currentPosition = content.transform.localPosition.y;

      if (currentRotateTimes > rotateTimes)
      {
        yield break;
      }

      if (currentRotateTimes == rotateTimes && currentPosition >= finalPosition)
      {
        content.transform.localPosition = new Vector2(content.transform.localPosition.x, finalPosition);
        yield break;
      }
      
      if (currentPosition >= bounds.y)
      {
        currentRotateTimes += 1;
        content.transform.localPosition = new Vector2(content.transform.localPosition.x, bounds.x);
      }
      else
      {
        content.transform.localPosition = (Vector2)content.transform.localPosition + rotateSpeed * Time.deltaTime * Vector2.up;
      }

      yield return null;
    }
  }
}
