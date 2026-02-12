using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GlowPulse : MonoBehaviour
{
    [Header("Pulse Settings")]
    public float speed = 3f;      
    public float minAlpha = 0.2f; 
    public float maxAlpha = 1.0f; 

    // Lists to hold everything we want to pulse
    private List<Shadow> allShadows = new List<Shadow>();
    private Image targetImage;

    void Start()
    {
        // FIX: We use "GetComponents" (Plural) to find the list of shadows
        GetComponents<Shadow>(allShadows);

        // Grab the Image too (just in case)
        targetImage = GetComponent<Image>();
    }

    void Update()
    {
        // Calculate the heartbeat (0 to 1)
        float wave = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        float newAlpha = Mathf.Lerp(minAlpha, maxAlpha, wave);

        // Pulse EVERY Shadow we found
        foreach (Shadow s in allShadows)
        {
            if (s != null)
            {
                Color c = s.effectColor;
                c.a = newAlpha; // Update the transparency
                s.effectColor = c;
            }
        }

        // Pulse the Image ONLY if there are no shadows (otherwise the box fades out too)
        if (allShadows.Count == 0 && targetImage != null)
        {
            Color c = targetImage.color;
            c.a = newAlpha;
            targetImage.color = c;
        }
    }
}