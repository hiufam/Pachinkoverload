using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public struct SlotMatchineWinScreen
{
  public SlotItemType slotItemType;
  public MatchThreePopup matchThreePopup;
}

public class SlotMachine : MonoBehaviour
{
  [Header("Attributes")]
  public float slotsTimeGap = 0.5f;
  public float afterSpinTime = 2f;
  public int maxPity = 12;
  public int2 range = new(0, 5);
  public SlotMatchineWinScreen[] slotMatchineWinScreens;

  [Header("Objects")]
  public Slot[] slots;

  [Header("SFX")]
  public AudioClip rollingSound;

  [Header("Debug")]
  public int currentPity = 0;
  public int pityIndex = 0;

  public Action<SlotItem?> OnSpinEnd;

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

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart;
  }

  private IEnumerator Rotate()
  {
    SoundFXManager.Instance.PlaySoundFXClip(rollingSound, transform, 0.5f, pitch: 1f);

    float elapsedTime = 0f;
    float totalTime = slotsTimeGap * slots.Length;
    int index = 0;

    CheckPityRotateIndex();

    while (elapsedTime < totalTime)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= index * slotsTimeGap && index < slots.Length)
      {
        slots[index].Rotate(GetRotateIndex());
        index++;
      }

      yield return null;
    }

    yield return new WaitForSeconds(afterSpinTime);

    OnSpinEnd?.Invoke(CheckWinningSequence());
  }

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(ItemType.MatchThreeChanceIncrease))
    {
      maxPity = 3;
    }

    if (ItemsManager.Instance.HasItem(ItemType.GuaranteeFirstMatchThree))
    {
      currentPity = maxPity;
    }
  }

  private int GetRotateIndex()
  {
    int index = pityIndex != -1 ? pityIndex : UnityEngine.Random.Range(range.x, range.y);

    return index;
  }

  private int CheckPityRotateIndex()
  {
    if (currentPity >= maxPity)
    {
      pityIndex = UnityEngine.Random.Range(range.x, range.y);
      currentPity = 0;
    }
    else
    {
      pityIndex = -1;
    }

    return pityIndex;  
  }


  private SlotItem? CheckWinningSequence()
  {
    if (slots[0].slotItem.id == slots[1].slotItem.id && slots[1].slotItem.id == slots[2].slotItem.id)
    {
      currentPity = 0;

      PlayWinScreen(slots[0].slotItem.slotItemType);

      return slots[0].slotItem;
    }
    else
    {
      currentPity = Math.Min(currentPity + 1, maxPity);
      return null;
    }
  }

  private void PlayWinScreen(SlotItemType slotItemType)
  {    
    foreach (var item in slotMatchineWinScreens)
    {
      if (item.matchThreePopup == null) continue;

      if (item.slotItemType != slotItemType)
      {
        item.matchThreePopup.gameObject.SetActive(false);
      }
      else
      {
        item.matchThreePopup.gameObject.SetActive(true);
        item.matchThreePopup.Play();
      }      
    }
  }
}
