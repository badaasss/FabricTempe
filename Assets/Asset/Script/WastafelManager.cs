using UnityEngine;

public class WastafelManager : InteractableObjet
{
    public static WastafelManager instance; // Singleton instance

    public GameObject Knopwastafel; 
    public GameObject wastafel; 
    public GameObject AliranAir; 
    public bool isWastafelOn = false; // Variabel untuk menyimpan status wastafel
     private void Awake()
    {
           // Singleton pattern to ensure only one instance of WastafelManager exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public override void KlikInteract()
    {
        AksiKnopWastafel();
    }


    public void AksiKnopWastafel()
    {
        Debug.Log("Knop wastafel diklik");
        if (isWastafelOn)
        {
            KnopWastafelOff();
            Debug.Log("Knop wastafel dimatikan");
        }
        else
        {
            KnopWastafelOn();
            Debug.Log("Knop wastafel dinyalakan");
        }
    }

    public void KnopWastafelOff()
    {
            AliranAir.SetActive(false); // Matikan aliran air
            Knopwastafel.transform.rotation = Quaternion.Euler(0, 0, -90); // Atur rotasi kembali ke posisi sem
            isWastafelOn = false; // Update status wastafel

    }
    
    public void KnopWastafelOn()
    {
        if (Knopwastafel != null)
        {
            AliranAir.SetActive(true); // Nyalakan aliran air
            Knopwastafel.transform.rotation = Quaternion.Euler(0, 0, 0); // Atur rotasi kembali ke posisi semula
            isWastafelOn = true; // Update status wastafel
        }
    }

}