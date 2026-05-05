using UnityEngine;

public class SwipeRotate : MonoBehaviour
{
    public float rotationSpeed = 0.2f;
    private Vector2 lastTouchPosition;
    private bool isSwiping = false;

    void Update()
    {
        // ❌ STOP rotation while dragging a bone
        if (BoneDrag.isAnyBoneDragging)
            return;

#if UNITY_EDITOR
        // Mouse input (for testing in Unity)
        if (Input.GetMouseButtonDown(0))
        {
            lastTouchPosition = Input.mousePosition;
            isSwiping = true;
        }

        if (Input.GetMouseButton(0) && isSwiping)
        {
            Vector2 currentPosition = Input.mousePosition;
            Vector2 delta = currentPosition - lastTouchPosition;

            float rotationY = delta.x * rotationSpeed;

            transform.Rotate(0, -rotationY, 0);

            lastTouchPosition = currentPosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isSwiping = false;
        }
#endif
    }
}