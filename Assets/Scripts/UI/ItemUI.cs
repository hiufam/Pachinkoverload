using UnityEngine;

public class ItemUI : MonoBehaviour
{
  public ItemType itemType;

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart;
  
    gameObject.SetActive(false);
  } 

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(itemType))
    {
      gameObject.SetActive(true);
    }
    else
    {
      gameObject.SetActive(false);
    }
  } 
}
