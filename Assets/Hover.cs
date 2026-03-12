using UnityEngine;

public class BoneHover : MonoBehaviour
{
    public Camera mainCamera;
    public float zoomAmount = 0.2f;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
        if (!mainCamera) mainCamera = Camera.main;
    }

    void Update()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform == transform)
            {
                transform.localScale = originalScale * (1 + zoomAmount);
            }
            else
            {
                transform.localScale = originalScale;
            }
        }
        else
        {
            transform.localScale = originalScale;
        }
    }
}