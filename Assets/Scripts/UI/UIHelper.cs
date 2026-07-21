using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script tích hợp các components UI bị thiếu
/// </summary>
public class UIHelper : MonoBehaviour
{
    public static Image GetOrAddImage(GameObject obj)
    {
        Image image = obj.GetComponent<Image>();
        if (image == null)
            image = obj.AddComponent<Image>();
        return image;
    }

    public static Text GetOrAddText(GameObject obj)
    {
        Text text = obj.GetComponent<Text>();
        if (text == null)
            text = obj.AddComponent<Text>();
        return text;
    }
}
