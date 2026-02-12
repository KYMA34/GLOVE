using UnityEngine;

public class AutoSpin : MonoBehaviour
{
    void Update()
    {
        // Rotates the object (50 degrees per second on Y axis, 30 on X)
        transform.Rotate(30 * Time.deltaTime, 50 * Time.deltaTime, 0);
    }
}