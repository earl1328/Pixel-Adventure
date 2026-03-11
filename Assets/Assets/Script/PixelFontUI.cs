using UnityEngine;
using UnityEngine.UI;

public class PixelFontUI : MonoBehaviour
{
    public Sprite[] letterSprites;
    public GameObject letterPrefab; // UI Image prefab
    public float pixelScale = 3f;
    public float letterSpacing = 2f;

    private string charMap = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public void CreateText(string text, Vector2 anchoredPos, Transform parent)
    {
        Vector2 pos = anchoredPos;
        float width = 8f * pixelScale;
        float height = 10f * pixelScale;

        foreach (char c in text)
        {
            if (c == ' ') { pos.x += width * 0.5f; continue; }

            int index = charMap.IndexOf(c);
            if (index >= 0 && index < letterSprites.Length)
            {
                GameObject letter = Instantiate(letterPrefab, parent);
                RectTransform rt = letter.GetComponent<RectTransform>();
                rt.anchoredPosition = pos;
                rt.sizeDelta = new Vector2(width, height);

                Image img = letter.GetComponent<Image>();
                img.sprite = letterSprites[index]; // Just set sprite, no material!

                pos.x += width + letterSpacing;
            }
        }
    }
}