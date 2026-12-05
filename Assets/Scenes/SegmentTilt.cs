using UnityEngine;

public class SegmentTilt : MonoBehaviour
{
    public void ApplyTilt(float heightGain, float segmentLength)
    {
        if (heightGain <= 0f) return;

        // calculate the angle needed to rise heightGain over segmentLength
        float angle = Mathf.Atan2(heightGain, segmentLength) * Mathf.Rad2Deg;

        // tilt the entire segment slightly upward (negative X rotation = far end rises)
        Vector3 rot = transform.eulerAngles;
        rot.x = -angle;
        transform.eulerAngles = rot;
    }
}