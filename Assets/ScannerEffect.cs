using UnityEngine;
using UnityEngine.UI;

public class ScannerEffect : MonoBehaviour
{
    public float speed = 200f;
    public float topY = 400f;
    public float bottomY = -400f;
    private RectTransform rect;
    private bool movingUp = true;

    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (movingUp)
        {
            rect.anchoredPosition += Vector2.up * speed * Time.deltaTime;
            if (rect.anchoredPosition.y > topY) movingUp = false;
        }
        else
        {
            rect.anchoredPosition += Vector2.down * speed * Time.deltaTime;
            if (rect.anchoredPosition.y < bottomY) movingUp = true;
        }
    }
}