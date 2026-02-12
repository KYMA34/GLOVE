using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    public float speed = 2.0f;
    public float strength = 0.1f;
    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        // Make it grow and shrink slightly
        float scale = 1.0f + Mathf.Sin(Time.time * speed) * strength;
        transform.localScale = startScale * scale;
        
        // Optional: Rotate it slowly
        transform.Rotate(0, 0, 10 * Time.deltaTime);
    }
}