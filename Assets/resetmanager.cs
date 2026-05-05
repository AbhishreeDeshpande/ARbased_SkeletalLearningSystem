using UnityEngine;

public class ResetManager : MonoBehaviour
{
    private BoneDrag[] bones;

    void Start()
    {
        bones = FindObjectsOfType<BoneDrag>();
    }

    public void ResetAll()
    {
        Debug.Log("RESET CLICKED"); // 👈 important for testing

        foreach (BoneDrag bone in bones)
        {
            bone.ResetBone();
        }
    }
}