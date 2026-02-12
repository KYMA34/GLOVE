using UnityEngine;
using UnityEngine.Android; // Important for Android

public class BluetoothPermissionRequest : MonoBehaviour
{
    void Start()
    {
        // Only run this on Android
        #if UNITY_ANDROID
        
        // Ask for permission to SCAN and CONNECT (Android 12+)
        if (!Permission.HasUserAuthorizedPermission("android.permission.BLUETOOTH_SCAN") || 
            !Permission.HasUserAuthorizedPermission("android.permission.BLUETOOTH_CONNECT"))
        {
            Permission.RequestUserPermission("android.permission.BLUETOOTH_SCAN");
            Permission.RequestUserPermission("android.permission.BLUETOOTH_CONNECT");
        }
        
        // Ask for Location (Required for older phones to find Bluetooth)
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }
        
        #endif
    }
}