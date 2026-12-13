using UnityEngine;
using UnityEngine.UI;

public class PrefabIcon : MonoBehaviour
{
  public Image image;
  public Color replacedColor;
  public Color targetColor;
  public string prefabName;

  private void Awake()
  {
  }

  private void Start()
  { 
    
  }

  // private IEnumerator RenderIcon(string name, Image image)
  // {
  //   GameObject blockToGetIconFor = (GameObject)Resources.Load("Prefabs/" + name, typeof(GameObject));
  //   Texture2D texture = AssetPreview.GetAssetPreview(blockToGetIconFor);

  //   while (texture == null)
  //   {
  //     yield return new WaitForEndOfFrame();
  //     texture = AssetPreview.GetAssetPreview(blockToGetIconFor);
  //   }

  //   Color[] pixels = texture.GetPixels(0, 0, texture.width, texture.height, 0);

  //   for (int i = 0; i < pixels.Length; i++)
  //   {
  //     if (pixels[i] == replacedColor)
  //     {
  //       pixels[i] = targetColor;
  //     }   
  //   }

  //   texture.SetPixels(0, 0, texture.width, texture.height, pixels, 0);
  //   texture.Apply();

  //   SavePictureFile(texture, "D:\\Unity Projects\\Pachinkoverload\\Assets\\Sprites\\" + name);
    
  //   Sprite icon = Sprite.Create(texture, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
  //   image.sprite = icon;
  // }   

  // private void SavePictureFile(Texture2D texture, string filePath) {
  //   try {
  //     // Create directory if it doesn't exist yet
  //     Directory.CreateDirectory(Path.GetDirectoryName(filePath));

  //     byte[] png = ImageConversion.EncodeToPNG(texture);
  //     File.WriteAllBytes(filePath, png);
  //   }
  //   catch (Exception e) {
  //     Debug.LogError("Error occured when trying to save data to file: " + filePath + "\n" + e);
  //   }
  // }
}
