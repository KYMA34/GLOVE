using UnityEngine;
using UnityEngine.Android; // Required for Android features

public class AndroidPermissions : MonoBehaviour
{
    void Start()
    {
        // Only run this on an Android phone
        #if UNITY_ANDROID
            // 1. Ask for permission to SCAN for devices
            if (!Permission.HasUserAuthorizedPermission("android.permission.BLUETOOTH_SCAN"))
            {
                Permission.RequestUserPermission("android.permission.BLUETOOTH_SCAN");
            }

            // 2. Ask for permission to CONNECT to devices
            if (!Permission.HasUserAuthorizedPermission("android.permission.BLUETOOTH_CONNECT"))
            {
                Permission.RequestUserPermission("android.permission.BLUETOOTH_CONNECT");
            }

            // 3. Ask for Location (Required for older phones/compatibility)
            if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                Permission.RequestUserPermission(Permission.FineLocation);
            }
        #endif
    }
}