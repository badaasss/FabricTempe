using UnityEngine;

public class CookManager : MonoBehaviour
{
    public static CookManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(gameObject);
    }

    public bool StartCooking(KomporButton stove)
    {
        if (stove == null) return false;
        stove.KomporOn();
        return true;
    }

    public void StopCooking(KomporButton stove)
    {
        if (stove != null) stove.KomporOff();
    }
}
