using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO.Ports; // KEEPING YOUR PC CONNECTION

public class BluetoothReceiver : MonoBehaviour
{
    [Header("Main Brain")]
    public SmartGloveController brain; 

    [Header("UI Connections")]
    public GameObject connectionPanel; // The Panel with "Scan" button
    public Button connectButton;       // The Top-Right Bluetooth Button
    public Button scanButton;          // The "SCAN" button inside the panel
    public Image statusIcon;           // The Bluetooth Icon
    public TMP_Text statusText;        // Text to show "Connecting..."

    [Header("Connection Settings")]
    public string portName = "COM5"; 
    public bool useFakeData = true;    // CHECK THIS to test without glove!

    private SerialPort stream;
    private bool isConnected = false;

    void Start()
    {
        // 1. Setup the Panel (Hide it at start)
        if(connectionPanel != null) connectionPanel.SetActive(false);

        // 2. Setup Buttons automatically if linked
        if(connectButton != null) connectButton.onClick.AddListener(TogglePanel);
        if(scanButton != null) scanButton.onClick.AddListener(StartConnection);
    }

    // --- BUTTON FUNCTION 1: Open/Close the Panel ---
    public void TogglePanel()
    {
        if(connectionPanel != null)
        {
            bool isActive = connectionPanel.activeSelf;
            connectionPanel.SetActive(!isActive);
        }
    }

    // --- BUTTON FUNCTION 2: Start the Connection Process ---
    public void StartConnection()
    {
        StartCoroutine(ConnectRoutine());
    }

    IEnumerator ConnectRoutine()
    {
        // 1. Show "Connecting..." text
        if(statusText != null) statusText.text = "Searching for Glove...";
        if(scanButton != null) scanButton.interactable = false; // Disable button so you don't spam click

        yield return new WaitForSeconds(1.5f); // Fake delay for realism

        // 2. Try to Open the "COM5" Port (Real Connection)
        if (!useFakeData)
        {
            try 
            {
                stream = new SerialPort(portName, 9600);
                stream.ReadTimeout = 50; 
                stream.Open();
                isConnected = true;
            } 
            catch (System.Exception e) 
            { 
                Debug.LogError("Connection Failed: " + e.Message);
                if(statusText != null) statusText.text = "Failed! Check COM Port.";
            }
        }
        else
        {
            // FAKE MODE (For testing UI)
            isConnected = true;
        }

        // 3. Update UI if successful
        if (isConnected)
        {
            if(statusIcon != null) statusIcon.color = Color.green; // Turn Icon Green
            if(connectionPanel != null) connectionPanel.SetActive(false); // Close Panel
            Debug.Log("Glove Connected!");
        }
        else
        {
             if(scanButton != null) scanButton.interactable = true; // Let user try again
        }
    }

    void Update()
    {
        // If Connected, read data!
        if (isConnected && !useFakeData && stream != null && stream.IsOpen)
        {
            try {
                string data = stream.ReadLine();
                if (!string.IsNullOrEmpty(data))
                {
                    // Assuming data format: "Message,Emotion,Color"
                    // Example: "I need water,NEUTRAL,Cyan"
                    string[] parts = data.Split(',');
                    if (parts.Length == 3 && brain != null)
                    {
                        // Convert string color to Unity Color (Simple version)
                        Color c = Color.cyan;
                        if(parts[2].Contains("Red")) c = Color.red;
                        if(parts[2].Contains("Green")) c = Color.green;

                        brain.UpdateDisplay(parts[0], parts[1], c);
                    }
                }
            } catch (System.TimeoutException) { } 
        }

        // FAKE KEYBOARD TESTING (Since you likely don't have the glove connected right now)
        if (isConnected && useFakeData)
        {
            if (Input.GetKeyDown(KeyCode.Space)) 
                brain.UpdateDisplay("EMERGENCY!", "URGENT", Color.red);
            if (Input.GetKeyDown(KeyCode.H)) 
                brain.UpdateDisplay("Hello!", "HAPPY", Color.green);
        }
    }
}