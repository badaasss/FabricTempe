using UnityEngine;
using UnityEngine.Rendering;

public class InteractableObjet : MonoBehaviour
{

    public virtual void KlikInteract()
    {
        Debug.Log("manakah Object yang di interact");
    }

    public virtual void Select()
    {
        SpriteRenderer visualObject = gameObject.GetComponent<SpriteRenderer>();
        visualObject.material = OutlineManager.instance.outlineMaterial;
    }

    
    public virtual void Deselect()
    {
        SpriteRenderer visualObject = gameObject.GetComponent<SpriteRenderer>();
        visualObject.material = OutlineManager.instance.normalMaterial;
    }

    
    public virtual void HoldInteract() { }

    public virtual void ReleaseInteract() { }
}
