
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Card : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
  private static readonly int closeHash = Animator.StringToHash("Close");
  private static readonly int openHash = Animator.StringToHash("Open");

  [Header("UI")]
  public GameObject icon;
  public TextMeshProUGUI title;
  public TextMeshProUGUI description;
  public GameObject outline;

  [Header("SFX")]
  public AudioClip outlineSound;
  public AudioClip selectSound;

  [Header("Obejcts")]
  public Animator objectAnimator;
  public Animator wrapperAnimator;

  [Header("Reading")]
  public int index;
  public Item item;
  public Card[] cards;

  private void Start()
  {
    cards = ItemsManager.Instance.cards;
    index = Array.IndexOf(cards, this);

    ItemsManager.Instance.OnSelectScroll += ShowOutlineOnSelect;
  }

  private void HideOutline()
  {
    outline.SetActive(false);

    transform.localScale = new Vector3(3f, 3f, 3f); 
  }

  private void ShowOutline()
  {
    outline.SetActive(true);

    // wrapperAnimator.Play(ShakeHash);

    // SoundFXManager.Instance.PlaySoundFXClip(outlineSound, transform, 0.1f, pitch: new(1f, 1.2f));
  }

  private void ShowOutlineOnSelect(List<int> selectedIndices)
  {
    if (selectedIndices.Contains(index))
    {
      ShowOutline();
    }
    else
    {
      HideOutline();
    }
  }

  public void Hide()
  {
    // gameObject.SetActive(false);
    objectAnimator.ResetTrigger(openHash);
    objectAnimator.SetTrigger(closeHash);
    HideOutline();
  }

  public void Show()
  {
    // gameObject.SetActive(true);
    objectAnimator.ResetTrigger(closeHash);
    objectAnimator.SetTrigger(openHash);
    HideOutline();
  }


  public void Choose()
  {
    ItemsManager.Instance.SelectScroll(index);

    if (!ItemsManager.Instance.selectedItemIndices.Contains(index))
    {
      transform.localScale = new Vector3(3f, 3f, 3f); 
    }
    else
    {
      transform.localScale = new Vector3(3.1f, 3.1f, 3.1f);

      // SoundFXManager.Instance.PlaySoundFXClip(selectSound, transform, 1f, pitch: new(1f, 1.2f));
    }
  }

  public void InsertItem(Item item)
  {
    if (item == null) return;
    
    this.item = item;
    title.SetText(item.title);
    description.SetText(item.description);

    for (int i = icon.transform.childCount - 1; i >= 0; i--)
    {
      Destroy(icon.transform.GetChild(i).gameObject);
    }
    GameObject customIcon = Instantiate(item.icon, icon.transform);
    if (customIcon.TryGetComponent(out Image image))
    {
      image.SetNativeSize();
    }
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    Choose();
  }

   public void OnPointerEnter(PointerEventData eventData)
  {
    ShowOutline();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!ItemsManager.Instance.selectedItemIndices.Contains(index))
    {
      HideOutline();
    }
  }
}
