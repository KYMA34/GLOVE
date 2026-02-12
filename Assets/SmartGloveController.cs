using UnityEngine;
using TMPro; // Needed for TextMeshPro
using UnityEngine.UI; // Needed for Images
using System.Collections.Generic; // Needed for Lists

public class SmartGloveController : MonoBehaviour
{
    [Header("UI Connections")]
    public TMP_Text messageText;    // The bottom box text
    public TMP_Text emotionText;    // The middle "NEUTRAL" text
    public Image terminalBox;       // The colored background box
    public List<Shadow> glowEffects; // The glowing shadows

    [Header("Colors")]
    public Color neutralColor = Color.cyan;
    public Color urgentColor = Color.red;
    public Color happyColor = Color.green;

    // This function acts as the bridge. The Bluetooth script calls THIS.
    public void UpdateDisplay(string message, string emotion, Color activeColor)
    {
        // 1. Change the Words
        if(messageText != null) messageText.text = message;
        if(emotionText != null) emotionText.text = emotion;

        // 2. Change the Box Color (Keep it semi-transparent)
        Color boxColor = activeColor;
        boxColor.a = 0.9f; 
        if (terminalBox != null) terminalBox.color = boxColor;

        // 3. Change the Glow/Shadow Color
        if (glowEffects != null)
        {
            foreach (Shadow s in glowEffects)
            {
                if(s != null) s.effectColor = activeColor;
            }
        }
        
        // 4. Change the Emotion Text Color
        if(emotionText != null) emotionText.color = activeColor;
    }
}