using UnityEngine;

public class TabManager : MonoBehaviour
{
    [Header("The Pages")]
    public GameObject connectionPage;   // Drag 'PAGE_Connection' here
    public GameObject translationPage;  // Drag 'PAGE_Translation' here
    public GameObject hand3DContainer;  // Drag 'HandContainer' here

    [Header("Optional Extras")]
    // If you have specific UI for the 3D page (like '3D_Hologram_Viewer')
    public GameObject hand3D_UI_Overlay; 

    void Start()
    {
        // Start on the Connection page by default
        ShowConnection();
    }

    public void ShowConnection()
    {
        connectionPage.SetActive(true);
        translationPage.SetActive(false);
        
        // Hide the 3D Hand so it doesn't float over the menu
        hand3DContainer.SetActive(false);
        if(hand3D_UI_Overlay != null) hand3D_UI_Overlay.SetActive(false);
    }

    public void ShowTranslation()
    {
        connectionPage.SetActive(false);
        translationPage.SetActive(true);
        
        hand3DContainer.SetActive(false);
        if(hand3D_UI_Overlay != null) hand3D_UI_Overlay.SetActive(false);
    }

    public void Show3DHand()
    {
        connectionPage.SetActive(false);
        translationPage.SetActive(false);
        
        // Show the 3D Hand!
        hand3DContainer.SetActive(true);
        if(hand3D_UI_Overlay != null) hand3D_UI_Overlay.SetActive(true);
    }
}