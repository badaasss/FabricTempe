using UnityEngine;

public class OutlineManager : MonoBehaviour
{
   public Material normalMaterial;
    public Material outlineMaterial;

    public static OutlineManager instance;

    private void Awake()
    {
        instance=this;

    }
}
