using System.Collections.Generic;
using UnityEngine;

public class KukusanController : ContainerObject
{
    public static KukusanController instance;
    public List<StateLocation> validSection ;
    public StateKukusan curentstateKukusan;
    public Vector3 offset ;

    public GameObject tutupKukusanobject;

    public bool iskukusanClose;
    

    public float cookTime = 10f;
    public float currentTime;

    private void Update()
    {
        if (!iskukusanClose)
        {
            if (currentScriptSection != null && currentScriptSection.sectionName != StateLocation.Kompor)
            {
                return;
            }
                return;
        }
        if (curentstateKukusan != StateKukusan.steaming )
            return;

        currentTime += Time.deltaTime;

        if (currentTime >= cookTime)
        {
            FinishCooking();
        }
    }

    private void FinishCooking()
    {   
        curentstateKukusan = StateKukusan.steamed;
            foreach (var ingredientData in DaftarBahan)
            {
                ingredientData.currentStateIngredient = StateIngredient.cooked;
                ingredientData.currentVisualStateIngredient = StateVisualIngredient.cookedSteamer;
                UpdateVisualIngredient(ingredientData);
            }
        KomporButton.instance.KomporOff();
        Debug.Log("Makanan telah matang!");
    }
    public void Awake()
    {
        // offset = new Vector3(Random.Range(-0.3f, 0.3f),Random.Range(0.2f, 0.5f),0f);
    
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

        if (iskukusanClose == true)
        {
            tutupKukusan.instance.BukaKukusan();
            return;
        }

        if (curentstateKukusan == StateKukusan.steaming)
        {
            Debug.Log("Kukusan sedang memasak, tidak bisa diambil");
            return;
        }

        // Pindahkan bahan ke kukusan jika ada bahan di bowl
        if (TanganPemain.instance.heldObject != null)
        {
            if (TanganPemain.instance.heldObject == gameObject)
            {
                TanganPemain.instance.LepasObject();
                return;
            }

            if (TanganPemain.instance.heldObject.GetComponent<BowlController>() != null)
            {
                BowlController scriptBowl = TanganPemain.instance.heldObject.GetComponent<BowlController>();

                if (scriptBowl.DaftarBahan.Count != 0 && GetAllIngredientStateSame(scriptBowl))
                {
                    if (scriptBowl.GetIngredientbyStateIngredient(StateIngredient.soaked) != null)
                    {
                        DaftarBahan.AddRange(scriptBowl.DaftarBahan);
                        MoveVisualIngredient();

                        foreach (var ingredientData in DaftarBahan)
                        {
                            ingredientData.currentVisualStateIngredient = StateVisualIngredient.steamer;
                            UpdateVisualIngredient(ingredientData);
                        }

                        scriptBowl.ClearAllIngredients();
                        scriptBowl.Deselect();
                        TanganPemain.instance.heldObject = null;
                        return;
                    }
                    else
                    {
                        Debug.LogWarning("Semua bahan harus dalam keadaan soaked untuk dipindahkan ke kukusan");
                        return;
                    }
                }
                else
                {
                    Debug.LogWarning("Bowl kosong atau state ingredient tidak sama, tidak bisa dipindahkan ke kukusan");
                    return;
                }
            }
        }

        TanganPemain.instance.AmbilObject(gameObject);
        

        // Jika ada ingredient di tangan
    }

   

    public override void PindahSection(SectionMeja targetSection)
    {
        if (!validSection.Contains(targetSection.sectionName))
        {
            Debug.Log("section tidak valid untuk object ini");
            return;
        }
        base.PindahSection(targetSection);
        if (targetSection.sectionName == StateLocation.KukusanDefault)
        {
        gameObject.transform.rotation = Quaternion.Euler(0f,0f,-42f);

        }
        else
        {
            
        gameObject.transform.rotation = Quaternion.Euler(0f,0f,90f);
        }

    }

}