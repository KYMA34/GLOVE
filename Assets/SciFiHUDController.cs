using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class SciFiHUDController : MonoBehaviour
{
    [Header("1. The Spinning Parts ⚙️")]
    public RectTransform scannerRing; 
    public float rotateSpeed = 50f;

    [Header("2. The Glowing Dot 🔴")]
    public Image statusDot;
    public float blinkSpeed = 2.0f;

    [Header("3. The Text Terminal ⌨️")]
    public TextMeshProUGUI subtitleText;
    public float typeSpeed = 0.05f;

    private Coroutine typingCoroutine;

    void Update()
    {
        // Spin the ring
        if (scannerRing != null)
            scannerRing.Rotate(0, 0, -rotateSpeed * Time.deltaTime);

        // Pulse the dot
        if (statusDot != null)
        {
            float alpha = Mathf.PingPong(Time.time * blinkSpeed, 0.8f) + 0.2f;
            Color c = statusDot.color;
            c.a = alpha;
            statusDot.color = c;
        }
    }

    public void UpdateTerminal(string newMessage)
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(Typewriter(newMessage));
    }

    IEnumerator Typewriter(string message)
    {
        subtitleText.text = ""; 
        subtitleText.color = Color.cyan; 

        foreach (char letter in message.ToCharArray())
        {
            subtitleText.text += letter; 
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}