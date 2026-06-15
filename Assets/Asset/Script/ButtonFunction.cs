using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class ButtonFunction : MonoBehaviour
{
    [Header("Prioritas Klik")]
    public int clickPriority = 0;

    [Header("Apa yang terjadi saat benda ini diklik?")]
    // public UnityEvent aksiSaatDiklik;

    [Header("Apa yang terjadi saat benda ini di-hold?")]
    // public UnityEvent aksiSaatHold;

    [Header("Berapa lama waktu minimal untuk dianggap hold?")]
    public float minimalHoldTime = 0.5f;

    [Header("Apa yang terjadi saat benda ini dilepas?")]
    public UnityEvent aksiSaatLepas;

    bool sedangHold = false;
    bool objectIniTerpilih = false;
    float holdTimer = 0f;

    bool sudahInvokeHold = false;


    private void Update()
    {
        if (Pointer.current == null)
            return;

        // =========================
        // MULAI TEKAN
        // =========================
        if (Pointer.current.press.wasPressedThisFrame)
        {
            objectIniTerpilih = ApakahObjectTerpilih();

            if (objectIniTerpilih)
            {
               
             
                holdTimer = 0;
            }
        }

        // =========================
        // SEDANG DITEKAN
        // =========================
        if (objectIniTerpilih)
        {
            holdTimer += Time.deltaTime;

            // HOLD
            if (holdTimer >= minimalHoldTime && !sudahInvokeHold)
            {
                sudahInvokeHold = true;
                sedangHold = true;

                InteractableObjet interactable = this.GetComponent<InteractableObjet>();
                if (interactable != null)
                {
                    interactable.HoldInteract();
                }
                
            }
        }

        // =========================
        // LEPAS
        // =========================
        if (Pointer.current.press.wasReleasedThisFrame)
        {
            // TAP
            if (holdTimer < minimalHoldTime && objectIniTerpilih)
            {

                InteractableObjet interactable = this.GetComponent<InteractableObjet>();
                if (interactable != null)
                {
                    interactable.KlikInteract();
                }

            }

            // RELEASE
            if (objectIniTerpilih && sedangHold)
            {
                Debug.Log("ini release hold");
                InteractableObjet interactable = this.GetComponent<InteractableObjet>();
                if (interactable != null)
                {
                    interactable.ReleaseInteract();
                }
                sudahInvokeHold = false;
            }

            sedangHold = false;

            objectIniTerpilih = false;
        }
    }

    bool ApakahObjectTerpilih()
    {
        Vector2 posisiLayar = Pointer.current.position.ReadValue();

        Vector2 posisiDunia = Camera.main.ScreenToWorldPoint(posisiLayar);

        Collider2D[] hits =Physics2D.OverlapPointAll(posisiDunia);

        ButtonFunction targetButton = null;


        int highestPriority = -999;

        foreach (Collider2D hit in hits)
        {
            ButtonFunction bf = hit.GetComponent<ButtonFunction>();

            if (bf != null)
            {
                if (bf.clickPriority > highestPriority)
                {
                    highestPriority = bf.clickPriority;

                    targetButton = bf;
                }
            }
        }

        return targetButton == this;
    }
}