using UnityEngine;

public class BoneDrag : MonoBehaviour
{
    private Camera mainCamera;
    private bool isDragging = false;
    private Vector3 offset;
    private float distanceFromCamera;

    private Vector3 originalLocalPosition;
    private Transform originalParent;

    public static bool isAnyBoneDragging = false;

    void Start()
    {
        mainCamera = Camera.main;

        // Save original position + parent
        originalLocalPosition = transform.localPosition;
        originalParent = transform.parent;
    }

    void OnMouseDown()
    {
        isDragging = true;
        isAnyBoneDragging = true;

        distanceFromCamera = Vector3.Distance(transform.position, mainCamera.transform.position);

        Vector3 mousePoint = GetMouseWorldPosition();
        offset = transform.position - mousePoint;

        transform.parent = null;
    }

    void OnMouseUp()
    {
        isDragging = false;
        isAnyBoneDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            Vector3 mousePoint = GetMouseWorldPosition();

            transform.position = Vector3.Lerp(
                transform.position,
                mousePoint + offset,
                10f * Time.deltaTime
            );
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = distanceFromCamera;
        return mainCamera.ScreenToWorldPoint(mousePos);
    }

    // RESET FUNCTION
    public void ResetBone()
    {
        transform.parent = originalParent;
        transform.localPosition = originalLocalPosition;

        isDragging = false;
        isAnyBoneDragging = false;
    }
}