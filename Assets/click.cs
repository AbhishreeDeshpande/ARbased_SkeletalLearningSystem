using UnityEngine;
using TMPro;

public class BoneClickInfo : MonoBehaviour
{
    public GameObject infoPanel;      
    public TMP_Text infoText;        

    private static GameObject currentActivePanel;  
    private static Renderer currentHighlightedRenderer; 
    private static Color originalColor;             

    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();

        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    void OnMouseDown()
    {
        // Hide the previous panel
        if (currentActivePanel != null && currentActivePanel != infoPanel)
            currentActivePanel.SetActive(false);

        // Show this panel
        if (infoPanel != null)
            infoPanel.SetActive(true);

        currentActivePanel = infoPanel;

        // Remove highlight from previous bone
        if (currentHighlightedRenderer != null && currentHighlightedRenderer != rend)
            currentHighlightedRenderer.material.color = originalColor;

        // Highlight THIS bone
        if (rend != null)
        {
            originalColor = rend.material.color;      // save original
            rend.material.color = Color.red;          // highlight red
        }

        currentHighlightedRenderer = rend;
    }
}
