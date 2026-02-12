using UnityEngine;
using UnityEngine.UI;

public class HologramSetup : MonoBehaviour
{
    public RawImage screenDisplay; 

    void Start()
    {
        // FIX: We specifically ask for "ARGB32" which supports Transparency (Alpha)
        RenderTexture highResTexture = new RenderTexture(1024, 1024, 16, RenderTextureFormat.ARGB32);
        highResTexture.name = "Auto_Hologram_Feed";
        highResTexture.Create(); // Force it to build now

        // Connect Camera
        Camera cam = GetComponent<Camera>();
        cam.targetTexture = highResTexture;
        cam.backgroundColor = new Color(0, 0, 0, 0); // Force camera background to transparent
        cam.clearFlags = CameraClearFlags.SolidColor;

        // Connect Screen
        if (screenDisplay != null)
        {
            screenDisplay.texture = highResTexture;
            screenDisplay.uvRect = new Rect(0, 0, 1, 1); 
            screenDisplay.color = Color.white; // Ensure the screen itself is white
        }
    }
}