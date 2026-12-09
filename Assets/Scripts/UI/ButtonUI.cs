using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonUI : MonoBehaviour
{
  [Header("UI")]
  public Button button;

  public UnityAction OnClick; 

  public void Open()
  {
    
  }

  public void Close()
  {
    
  }

  private void Start()
  {
    button.onClick.AddListener(OnClick);
  }
}
