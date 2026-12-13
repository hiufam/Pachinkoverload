using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using UnityEngine;

public class ItemsManager : MonoBehaviour
{
  [Header("Attributes")]
  public int selectedItemsCount = 1;
  public Item[] initItems;

  [Header("UI")]
  // public ModifiersBar modifiersBar;
  public Card[] cards = new Card[3];
  public ButtonUI confirmButton;
  public GameObject title;

  [Header("Reading")]
  public List<int> selectedItemIndices = new();
  public Item[] pickableItems;
  public Item[] availableItems;
  public List<Item> pickedItems = new();
  private readonly Dictionary<ItemType, Item> pickedItemsDictionary = new();
  private readonly Dictionary<ItemType, Item> itemsDictionary = new();

  public Action OnPickItem;
  public Action<List<int>> OnSelectScroll;

  public static ItemsManager Instance;

  private CultureInfo culture;
  private StringComparer comparer;

  private void Awake()
  {
    Instance = this;

    culture = CultureInfo.CreateSpecificCulture("en-US");
    comparer = StringComparer.Create(culture, true);

    LoadItems();
  }

  private void Start()
  {
    HideCards();
    HideConfirmButton();

    confirmButton.OnClick += ConfirmCards;

    // Testing
    foreach (var item in initItems)
    {
      InsertPickedCard(item);
    }
  }

  public bool HasItem(ItemType itemType)
  {
    return pickedItemsDictionary.ContainsKey(itemType);
  }
  
  public void SelectCard(int index)
  {

    if (selectedItemIndices.Contains(index))
    {
      selectedItemIndices.Remove(index);
    }
    else
    {
      selectedItemIndices.Add(index);
      if (selectedItemIndices.Count >= selectedItemsCount + 1)
      {
        selectedItemIndices.RemoveAt(0); 
      }
    }

    if (selectedItemIndices.Count < selectedItemsCount)
    {
      HideConfirmButton();
    }
    else
    {
      ShowConfirmButton();
    }

    OnSelectScroll?.Invoke(selectedItemIndices);
  }

  public void ConfirmCards()
  {
    if (selectedItemIndices.Count < 1) return;

    ChooseCards(selectedItemIndices);
  
    selectedItemIndices = new(); 
    HideConfirmButton();

    ContractManager.Instance.ShowContract();
  }

  public Item GetPickedItemsByTag(ItemType tag)
  {
    if (!pickedItemsDictionary.ContainsKey(tag)) 
      return null;
    
    return pickedItemsDictionary[tag];
  }

  public void GenerateCards()
  {
    // WARNING: WILL NOT HANDLE CASE WHERE THERE IS ZERO ITEM BECAUSE I AM LAZY
    Item[] items = GetRandomItems();

    SetPickableItems(items);
    SetCardsItems(items);
    ShowCards();
    ShowTitle();
  }

  public void ChooseCards(List<int> indices)
  {
    if (indices == null || indices.Count < selectedItemsCount) return;
    
    HideCards();
    HideTitle();

    for (int i = 0; i < indices.Count; i++)
    {
      int index = indices[i];
      if (index < 0 || index > cards.Length) continue;
      
      InsertPickedCard(pickableItems[index]);
    }
    SetPickableItems(null);

    GameManager.Instance.UnPauseGame();
  } 

  public void SetCardsItems(Item[] items)
  {
    if (items.Length != cards.Length) return;

    for (int i = 0; i < items.Length; i++)
    {
      cards[i].InsertItem(items[i]);
    }
  }

  public void ShowCards()
  {
    for (int i = 0; i < cards.Length; i++)
    {
      Card card = cards[i];
      card.Show();
    }
  }

  public void HideCards()
  {
    for (int i = 0; i < cards.Length; i++)
    {
      Card card = cards[i];
      card.Hide();
    }
  }

  private void HideConfirmButton()
  {
    confirmButton.Close();
  }

  private void ShowConfirmButton()
  {
    confirmButton.Open();
  }

  private void ShowTitle()
  {
    // title.SetActive(true);
  }

  private void HideTitle()
  {
    // title.SetActive(false);
  }

  private void SetPickableItems(Item[] items)
  {
    pickableItems = items;
  }

  private void InsertPickedCard(Item item)
  {
    if (!pickedItemsDictionary.ContainsKey(item.IType))
    {
      pickedItemsDictionary.Add(item.IType, item);
      pickedItems.Add(item);
    }

    OnPickItem?.Invoke();
  }

  private Item[] GetRandomItems(int count = 3)
  {
    LoadAvailableItems();

    List<int> randomIndices = new();
    Item[] pickedItems = new Item[count];

    if (availableItems.Length == 0) return pickableItems;

    List<int> indices = new();
    for (int i = 0; i < availableItems.Length; i++)
    {
      indices.Add(i % availableItems.Length);
    }

    for (int i = 0; i < count; i++)
    {
      int pickedPosition = UnityEngine.Random.Range(0, indices.Count);
      int pickedIndex = indices[pickedPosition];

      indices.RemoveAt(pickedPosition);
      randomIndices.Add(pickedIndex);
    }
    
    for (int i = 0; i < randomIndices.Count; i++)
    {
      int index = randomIndices[i];

      Item item = availableItems[index];
      pickedItems[i] = item;
    }

    return pickedItems;
  }

  private void LoadItems()
  {
    Item[] items = Resources.LoadAll<Item>("Items/");

    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];
      ItemType itemType = item.IType;

      if (!itemsDictionary.ContainsKey(itemType))
      {
        itemsDictionary.Add(itemType, item);
      }
    }
  }

  private void LoadAvailableItems()
  {
    List<Item> items = new();
    foreach (var key in itemsDictionary.Keys)
    {
      if (pickedItemsDictionary.ContainsKey(key)) continue;

      items.Add(itemsDictionary[key]);
    }

    availableItems = items.ToArray();
  }
}
