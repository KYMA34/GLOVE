using UnityEngine;

public class SmartGloveReceiver : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [Header("🔧 Realism Settings")]
    public Axis fingerRotationAxis = Axis.Z; 
    public bool invertFingers = false;
    
    [Header("👍 Thumb Settings")]
    public Axis thumbRotationAxis = Axis.Y;  
    public bool invertThumb = false;

    [Header("🖐 Drag Knuckles Here")]
    public Transform thumbBone;
    public Transform indexBone;
    public Transform middleBone;
    public Transform ringBone;
    public Transform pinkyBone;

    [Header("🎛️ Live Pose")]
    [Range(0, 90)] public float thumbBend = 0;
    [Range(0, 90)] public float indexBend = 0;
    [Range(0, 90)] public float middleBend = 0;
    [Range(0, 90)] public float ringBend = 0;
    [Range(0, 90)] public float pinkyBend = 0;

    void Update()
    {
        Vector3 fingerAxis = GetAxisVector(fingerRotationAxis);
        Vector3 thumbAxis = GetAxisVector(thumbRotationAxis);
        float fDir = invertFingers ? -1f : 1f;
        float tDir = invertThumb ? -1f : 1f;

        BendFinger(thumbBone, thumbBend, thumbAxis, tDir);
        BendFinger(indexBone, indexBend, fingerAxis, fDir);
        BendFinger(middleBone, middleBend, fingerAxis, fDir);
        BendFinger(ringBone, ringBend, fingerAxis, fDir);
        BendFinger(pinkyBone, pinkyBend, fingerAxis, fDir);
    }

    void BendFinger(Transform bone, float angle, Vector3 axis, float direction)
    {
        if (bone == null) return;

        // JOINT 1 (Knuckle): Bends 100%
        bone.localRotation = Quaternion.Euler(axis * angle * direction);

        if (bone.childCount > 0)
        {
            Transform midJoint = bone.GetChild(0);
            // JOINT 2 (Middle): Bends 120% (Curlier!)
            midJoint.localRotation = Quaternion.Euler(axis * (angle * 1.2f) * direction);

            if (midJoint.childCount > 0)
            {
                Transform tipJoint = midJoint.GetChild(0);
                // JOINT 3 (Tip): Bends 140% (Curliest!)
                tipJoint.localRotation = Quaternion.Euler(axis * (angle * 1.4f) * direction);
            }
        }
    }

    Vector3 GetAxisVector(Axis axis)
    {
        if (axis == Axis.X) return Vector3.right;
        if (axis == Axis.Y) return Vector3.up;
        return Vector3.forward;
    }
}