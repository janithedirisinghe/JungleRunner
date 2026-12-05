using UnityEngine;

public class SegmentNarrowPath : MonoBehaviour
{
    [Header("Lane Blockers")]
    public GameObject leftBlocker;
    public GameObject rightBlocker;
    public bool alwaysBlockBoth = false;

    void OnEnable()
    {
        if (alwaysBlockBoth)
        {
            if (leftBlocker != null) leftBlocker.SetActive(true);
            if (rightBlocker != null) rightBlocker.SetActive(true);
        }
        else
        {
            bool blockLeft = Random.value > 0.5f;
            if (leftBlocker != null) leftBlocker.SetActive(blockLeft);
            if (rightBlocker != null) rightBlocker.SetActive(!blockLeft);
        }
    }
}
