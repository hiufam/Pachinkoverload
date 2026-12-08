using System;
using System.Collections;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{
  [Header("Attributes")]
  public float slotsTimeGap = 0.5f;

  [Header("Objects")]
  public Slot[] slots;

  public Action OnSpinEnd;

  private Coroutine rotateCoroutine;

  public void Spin()
  {
    if (rotateCoroutine != null)
    {
      StopCoroutine(rotateCoroutine);
      rotateCoroutine = null;
    }

    StartCoroutine(Rotate());
  }

  private IEnumerator Rotate()
  {
    float elapsedTime = 0f;
    float totalTime = slotsTimeGap * slots.Length;
    int index = 0;

    while (elapsedTime < totalTime)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= index * slotsTimeGap && index < slots.Length)
      {
        slots[index].Rotate(3);
        index++;
      }

      yield return null;
    }
  }
}
