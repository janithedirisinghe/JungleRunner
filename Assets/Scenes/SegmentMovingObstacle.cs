using UnityEngine;

public class SegmentMovingObstacle : MonoBehaviour
{
    public float laneDistance = 2f;
    public float moveSpeed = 3f;
    public int startLane = 0;
    public int endLane = 2;

    private float minX, maxX;
    private int direction = 1;

    void Start()
    {
        minX = (Mathf.Min(startLane, endLane) - 1) * laneDistance;
        maxX = (Mathf.Max(startLane, endLane) - 1) * laneDistance;
        Vector3 pos = transform.localPosition;
        pos.x = (startLane - 1) * laneDistance;
        transform.localPosition = pos;
    }

    void Update()
    {
        Vector3 pos = transform.localPosition;
        pos.x += direction * moveSpeed * Time.deltaTime;
        if (pos.x >= maxX) { pos.x = maxX; direction = -1; }
        if (pos.x <= minX) { pos.x = minX; direction = 1; }
        transform.localPosition = pos;
    }
}
