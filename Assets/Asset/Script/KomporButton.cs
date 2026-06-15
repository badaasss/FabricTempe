using NUnit.Framework;
using UnityEngine;

public class KomporButton : InteractableObjet
{
    public static KomporButton instance;
    public bool isKomporOn = false;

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
        if (isKomporOn)
        {
            KomporOff();
        }
        else
        {
            KomporOn();
        }


    }

    public void KomporOn()
    {
        isKomporOn = true;
        SpriteRenderer visualButton = gameObject.GetComponent<SpriteRenderer>();

        visualButton.color = new Color(19f, 100f, 227f);
   
        // Kukusan Memasak
        if (KukusanController.instance.currentScriptSection != null && KukusanController.instance.currentScriptSection.sectionName == StateLocation.Kompor)
        {
            Debug.Log("Kukusan sudah di kompor");
            if (KukusanController.instance.iskukusanClose)
            {
            Debug.Log("Kukusan sudah tertutup");

                if (KukusanController.instance.DaftarBahan.Count > 0)
                {
                    Debug.Log("Kukusan memiliki bahan untuk dimasak");
                    foreach (var ingredientData in KukusanController.instance.DaftarBahan)
                    {
                        if (ingredientData.currentStateIngredient != StateIngredient.soaked)
                        {
                            Debug.Log("Semua bahan harus direndam terlebih dahulu!");
                            return;
                        }
                    }
                    KukusanController.instance.curentstateKukusan = StateKukusan.steaming;
                }
                else
                {
                    Debug.Log("Tidak ada bahan untuk dimasak!");
                }
            }

        }else
        {
            Debug.Log("Kukusan belum di kompor");
        }


    }
    public void KomporOff()
    {
        isKomporOn = false;
        SpriteRenderer visualButton = gameObject.GetComponent<SpriteRenderer>();

        visualButton.color = new Color(1f, 1f, 1f);
        if (KukusanController.instance.currentScriptSection != null && KukusanController.instance.currentScriptSection.sectionName == StateLocation.Kompor)
        {
            if (KukusanController.instance.curentstateKukusan == StateKukusan.steaming)
            {
                Debug.Log("Kompor dimatikan, proses memasak dihentikan.");
                KukusanController.instance.curentstateKukusan = StateKukusan.kosong;
            }
            
        }

    }

}
