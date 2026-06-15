using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using DG.Tweening;
using System.IO;
using Unity.Android.Gradle.Manifest;

[System.Serializable]
public class daftarRagi
{
    public StateTypeRagi typeRagiIn;
    public int quantity;

    public List<GameObject> RagivisualObject;
    public daftarRagi(StateTypeRagi type, int quantity = 1)
    {
        this.typeRagiIn = type;
        this.quantity = quantity;
        this.RagivisualObject = new List<GameObject>();
    }
}
public class BowlController : ContainerObject
{
    // public List<GameObject> bahanDiBowl = new List<GameObject>(); // List untuk menyimpan bahan yang ada di dalam mangkuk
    public int indexBowlBefore; // Index slot bowl sebelum dipindahkan ke transit
    public Transform airObject; // GameObject untuk objek air

    public float fillSpeed = 0.5f; // Kecepatan pengisian air
    public float maxAirScaleY = 1.0f; // Skala maksimum untuk
    public float maxAirScalex = 1.0f; // Skala maksimum untuk

    public float CoolingDownTimer = 0f; // Timer untuk cooling down
    public float CoolingDownDuration = 5f; // Durasi cooling down dalam detik

    public bool Washing = false; // Apakah mangkuk sedang dicuci
    public bool Mixing = false; // Apakah mangkuk sedang mencampur bahan
    public float penguranganAir = 0.25f; // Jumlah air yang dikurangkan setiap frame
    public bool isWaterfull = false; // Apakah air sudah penuh
    private float soakTimer;
    private bool isTimerRunning = false;
    private float soakDuration = 5f; // Durasi soaking dalam detik
    public StateBowl currentStateBowl;
    public StateLocation currentLocationBowl;
    public List<daftarRagi> daftarDataRagi;

    public List<StateLocation> invalidSection;


    public Dictionary<StateTypeRagi, daftarRagi> ragiLookup = new Dictionary<StateTypeRagi, daftarRagi>();


    void Update()
    {
        if (WastafelManager.instance.isWastafelOn && currentLocationBowl == StateLocation.Wastafel && airObject != null)
        {
            IsiAir();
            float rotasi = Mathf.Sin(Time.time * 5f) * 3f;

            airObject.rotation = Quaternion.Euler(0, 0, rotasi);
        }

        if (Washing)
        {
            Debug.LogWarning("sedang mencuci");
            AnimasiCuci();
        }

        if (Mixing)
        {
            AnimasiMixing();
            Debug.LogWarning("sedang mencampur bahan");
        }

        // Timer soaking untuk bowl ini
        if (isTimerRunning && currentStateBowl == StateBowl.Soaking)
        {
            soakTimer -= Time.deltaTime;

            // Debug waktu
            if (soakTimer > 0)
            {
                Debug.Log(Mathf.Ceil(soakTimer) + " detik");
            }

            // Kalau selesai
            if (soakTimer <= 0)
            {
                soakTimer = 0;
                isTimerRunning = false;
                OnSoakingComplete();
            }
        }

        if (GetIngredientbyStateIngredient(StateIngredient.cooked) != null)
        {
            CoolingDownTimer += Time.deltaTime;
            if (CoolingDownTimer >= CoolingDownDuration)
            {
                foreach (var ingredientData in DaftarBahan)
                {
                    if (ingredientData.currentStateIngredient == StateIngredient.cooked)
                    {
                        ingredientData.currentStateIngredient = StateIngredient.coolingdown;
                        ingredientData.currentVisualStateIngredient = StateVisualIngredient.coolingdown;
                        UpdateVisualIngredient(ingredientData);
                    }
                }
                CoolingDownTimer = 0;
            }
        }

    }

    public void TambahRagi(RagiObject Ragi)
    {
        if (Ragi == null)
        {
            return;
        }
        // Kosongkan slot asal ingredient jika ada
        if (Ragi.currentScriptSection != null)
        {
            Ragi.currentScriptSection.daftarSlotSection[Ragi.currentSlotIndex].KosongkanSlot();
            Debug.Log($"Slot {Ragi.currentSlotIndex} di section {Ragi.currentScriptSection.sectionName} dikosongkan");
        }

        GameObject visualRagi = SpawnVisualRagiPlaceholder(Ragi);

        Debug.Log($"Menambahkan ragi {Ragi.typeRagi} ke bowl dengan visual placeholder {visualRagi.name}");

        if (GetRagiDataByType(Ragi.typeRagi) != null)
        {

            daftarRagi dataRagi = GetRagiDataByType(Ragi.typeRagi);
            dataRagi.quantity++;
            dataRagi.RagivisualObject.Add(visualRagi);
        }
        else
        {

            daftarRagi newdataRagi = new daftarRagi(Ragi.typeRagi, 1);
            newdataRagi.RagivisualObject.Add(visualRagi);
            daftarDataRagi.Add(newdataRagi);
        }



        Destroy(Ragi.gameObject);

    }

    public daftarRagi GetRagiDataByType(StateTypeRagi typeRagi)
    {
        foreach (var ragiData in daftarDataRagi)
        {
            if (ragiData.typeRagiIn == typeRagi)
            {
                return ragiData;
            }
        }
        return null; // Kembalikan null jika tidak ditemukan
    }

    public void MergeRagiData(BowlController otherBowl)
    {
        if (otherBowl.daftarDataRagi.Count == 0)
            return;

        foreach (var ragiData in otherBowl.daftarDataRagi)
        {
            if (ragiLookup.ContainsKey(ragiData.typeRagiIn))
            {
                ragiLookup[ragiData.typeRagiIn].quantity += ragiData.quantity;
                ragiLookup[ragiData.typeRagiIn].RagivisualObject.AddRange(ragiData.RagivisualObject);
                
                // Reparent visual objects
                foreach (var visual in ragiData.RagivisualObject)
                {
                    visual.transform.SetParent(transform);
                }
            }
            else
            {
                daftarDataRagi.Add(ragiData);
                ragiLookup[ragiData.typeRagiIn] = ragiData;
                
                // Reparent visual objects
                foreach (var visual in ragiData.RagivisualObject)
                {
                    visual.transform.SetParent(transform);
                }
            }
        }

        otherBowl.ClearAllRagi();
        Debug.Log("Semua ragi dari bowl lain telah dipindahkan");
    }

    public void ClearAllRagi()
    {
        daftarDataRagi.Clear();
        ragiLookup.Clear();
        Debug.Log($"Semua ragi di {gameObject.name} dihapus");
    }


    private GameObject SpawnVisualRagiPlaceholder(RagiObject RagiVisual)
    {
        // Create new GameObject untuk visual
        GameObject visual = new GameObject($"Visual_{RagiVisual.typeRagi}");
        visual.transform.SetParent(transform);

        // Random offset position
        float randomX = UnityEngine.Random.Range(-offsetRange.x, offsetRange.x);
        float randomY = UnityEngine.Random.Range(-offsetRange.y, offsetRange.y);
        visual.transform.position = transform.position + new Vector3(randomX, randomY, 0);
        SpriteRenderer containerSprite = GetComponent<SpriteRenderer>();
        SpriteRenderer visualSprite = visual.AddComponent<SpriteRenderer>();
        visualSprite.sprite = RagiVisual.currentDataRagi.RagiIcon;
        if (containerSprite != null)
        {
            visualSprite.sortingLayerName = containerSprite.sortingLayerName;
            visualSprite.sortingOrder = containerSprite.sortingOrder + sortingOrderOffset;
        }


        // Set scale 
        visual.transform.localScale = Vector3.one;

        return visual;
    }
    public void SoakBowl()
    {
        soakTimer = soakDuration; // Set timer dengan durasi
        isTimerRunning = true;
    }

    private void OnSoakingComplete()
    {
        currentStateBowl = StateBowl.ReadyToCook;
        foreach (var ingredientData in DaftarBahan)
        {
            ingredientData.currentStateIngredient = StateIngredient.soaked;
        }
    }

    public void IsiAir()
    {
        if (airObject == null)
            return;

        Vector3 currentScale = airObject.localScale;

        currentScale.y += fillSpeed * Time.deltaTime;
        currentScale.x += fillSpeed * Time.deltaTime;

        currentScale.y = Mathf.Clamp(currentScale.y, 0, maxAirScaleY);
        currentScale.x = Mathf.Clamp(currentScale.x, 0, maxAirScalex);

        airObject.localScale = currentScale;

        // Kalau penuh stop
        if (currentScale.y >= maxAirScaleY || currentScale.x >= maxAirScalex)
        {
            // WastafelManager.instance.isWastafelOn = false;
            WastafelManager.instance.KnopWastafelOff();

            Debug.Log("Air penuh!");
            isWaterfull = true;

            if (currentStateBowl == StateBowl.Clean && GetTotalIngredientCount() > 0)
            {
                currentStateBowl = StateBowl.Soaking; // Update state mangkuk menjadi Soaking setelah air penuh
                SoakBowl(); // Mulai proses soaking
            }
            else
            {
                Debug.Log("bahan tidak ada yang harus di rendam");
            }
        }
    }

    public void MulaiCuci()
    {

        Washing = true;
        Debug.Log("Mencuci bowl...");
    }

    public void StopCuci()
    {
        Washing = false;
        currentStateBowl = StateBowl.Clean; // Update state mangkuk menjadi Clean setelah selesai dicuci
        foreach (var ingredientData in DaftarBahan)
        {
            ingredientData.currentStateIngredient = StateIngredient.clean;
        }
        Debug.Log("Selesai bowl...");
    }

    public void StopMixing()
    {
        Mixing = false;
        foreach (var ingredientData in DaftarBahan)
        {
            // Kill semua tweens SEBELUM destroy objects
            foreach (var visual in ingredientData.visualObjects)
            {
                if (visual != null)
                {
                    visual.transform.DOKill();
                }

            
            }

            if (ingredientData.currentStateIngredient == StateIngredient.readyToMix)
            {
                currentStateBowl = StateBowl.Mixed;
                ingredientData.currentStateIngredient = StateIngredient.mixed;
                ingredientData.currentVisualStateIngredient = StateVisualIngredient.mixed;
                UpdateVisualIngredient(ingredientData);

            }
        }

        foreach (var ragi in daftarDataRagi){

            foreach(var visual in ragi.RagivisualObject){
                Destroy(visual);
            }

        }
        ClearAllRagi();
    }

    void AnimasiCuci()
    {
        if (airObject == null)
            return;

        float rotasi = Mathf.Sin(Time.time * 15f) * 10f;

        airObject.rotation = Quaternion.Euler(0, 0, rotasi);
    }

    void AnimasiMixing()
    {

        foreach (var ingredientData in DaftarBahan)
        {
            foreach (var visual in ingredientData.visualObjects)
            {
                // Cek apakah sudah ada tween, jangan create tween baru setiap frame
                if (visual != null && DOTween.IsTweening(visual.transform) == false)
                {
                    visual.transform.DORotate(new Vector3(0, 0, 20), 0.2f).SetLoops(-1, LoopType.Yoyo);
                }
            }
        }
    }

    public void BuangAir()
    {
        float airScaley = airObject.localScale.y;
        float airScalex = airObject.localScale.x;
        airScaley -= penguranganAir;
        airScalex -= penguranganAir;

        airScaley = Mathf.Clamp(airScaley, 0, 1);
        airScalex = Mathf.Clamp(airScalex, 0, 1);
        Vector3 scaleBaru = airObject.localScale;

        scaleBaru.y = airScaley;
        scaleBaru.x = airScalex;

        airObject.localScale = scaleBaru;
        // Kalau habis
        if (airScaley <= 0 && airScalex <= 0)
        {
            Debug.Log("Air habis!");

            isWaterfull = false;
        }
    }

    public override void HoldInteract()
    {
        Debug.Log("Bowl ditahan...");
        if (TanganPemain.instance.heldObject.GetComponent<BowlController>() != null)
        {

            BowlController scriptBowl = TanganPemain.instance.heldObject.GetComponent<BowlController>();
            if (scriptBowl != null)
            {
                if (currentLocationBowl == StateLocation.Wastafel && GetTotalIngredientCount() > 0)
                {
                    Debug.Log("bowl ditahan dan akan dicuci...");
                    if (!Washing && isWaterfull)
                    {
                        Debug.Log("Mencuci bowl...");
                        MulaiCuci();
                    }
                    else
                    {
                        StopCuci();
                    }
                }
                else if (GetIngredientbyStateIngredient(StateIngredient.readyToMix) != null)
                {
                    if (!Mixing)
                    {
                        Debug.Log("Mencampur bahan di bowl...");
                        mixingBahan();
                    }
                    else
                    {
                        Debug.Log("Berhenti mencampur bahan di bowl...");
                        StopMixing();
                    }
                    Debug.Log("bowl ditahan dan siap untuk dicampur...");
                }
                else
                {
                    Debug.Log("bowl ditahan tapi tidak ada bahan yang perlu direndam atau dicampur");
                }

            }
            else
            {
                Debug.LogWarning("script bowl tidak ditemukan di object yang dipegang");
            }
        }else
        {
            Debug.LogWarning("Object yang dipegang bukan bowl");
        }
    }

    public void mixingBahan()
    {
        // Cek apakah ada bahan yang readyToMix
        IngredientData ingredientReadyToMix = GetIngredientbyStateIngredient(StateIngredient.readyToMix);
        if (ingredientReadyToMix == null)
        {
            Debug.LogWarning("Tidak ada bahan yang siap untuk dicampur");
            return;
        }
        Mixing = true;

        // Ubah state semua bahan menjadi mixed
        foreach (var ingredientData in DaftarBahan)
        {
            if (ingredientData.currentStateIngredient == StateIngredient.readyToMix)
            {
                ingredientData.currentStateIngredient = StateIngredient.mixed;
                ingredientData.currentVisualStateIngredient = StateVisualIngredient.mixed;
                UpdateVisualIngredient(ingredientData);
            }
        }

        Debug.Log("Semua bahan yang siap untuk dicampur telah dicampur!");
    }

    public override void KlikInteract()
    {
        Debug.LogWarning("Bowl di klik");
        // JIKA PEMAIN PEGANG RAGI
        if (TanganPemain.instance.heldObjectRagi != null)
        {

            if (DaftarBahan.Count != 0 && GetIngredientbyStateIngredient(StateIngredient.coolingdown) != null)
            {
                TambahRagi(TanganPemain.instance.heldObjectRagi);

                GetIngredientbyStateIngredient(StateIngredient.coolingdown).currentStateIngredient = StateIngredient.readyToMix;
            }
            else
            {
                Debug.LogWarning("Pegang ragi namun bahan 0 dan state bahan belum di masak");

            }
            TanganPemain.instance.heldObjectRagi = null;
            return;
        }

        // Jika ada ingredient di tangan
        if (TanganPemain.instance.heldObjectIngredient != null)
        {
            IngredientObject ingredient = TanganPemain.instance.heldObjectIngredient;
            IngredientType type = ingredient.ingredientType;
            // Tambahkan ingredient ke bowl (GameObject akan di-destroy, visual placeholder di-spawn)
            if (GetAllIngredientStateSame(this, ingredient))
            {
                if (TambahIngredient(ingredient))
                {
                    Debug.Log("bahan ditambahkan ke bowl");
                    MoveVisualIngredient();
                    UpdateVisualIngredient(null, ingredient);

                    TanganPemain.instance.heldObjectIngredient = null;

                    // Log jumlah ingredient setelah ditambahkan
                    int jumlah = GetIngredientCount(type);
                    Debug.Log($"Total {type} di bowl: {jumlah}x");
                }
                return;
            }
            else
            {
                Debug.LogWarning("State ingredient tidak sama");
                TanganPemain.instance.heldObjectIngredient = null; // Lepas bahan dari tangan pemain
                return;
            }
        }


        // Pindahkan Ingredient ke Bowl
        if (TanganPemain.instance.heldObject != null)
        {
            if (TanganPemain.instance.heldObject.GetComponent<KukusanController>() != null)
            {
                KukusanController scriptKukusan = TanganPemain.instance.heldObject.GetComponent<KukusanController>();

                if (scriptKukusan.DaftarBahan.Count != 0 && GetAllIngredientStateSame(scriptKukusan) && !scriptKukusan.iskukusanClose)
                {
                    Debug.Log("State ingredient sama semua");

                    DaftarBahan.AddRange(scriptKukusan.DaftarBahan);
                    MoveVisualIngredient();

                    foreach (var ingredientData in DaftarBahan)
                    {
                        if (ingredientData.currentStateIngredient == StateIngredient.cooked)
                        {
                            ingredientData.currentVisualStateIngredient = StateVisualIngredient.cookedBowl;
                            UpdateVisualIngredient(ingredientData);
                        }
                        else
                        {
                            ingredientData.currentVisualStateIngredient = StateVisualIngredient.rawBowl;
                            UpdateVisualIngredient(ingredientData);
                        }
                    }

                    scriptKukusan.ClearAllIngredients();
                    TanganPemain.instance.LepasObject();
                }
                else
                {
                    Debug.LogWarning("Kukusan kosong atau state ingredient tidak sama, tidak bisa dipindahkan ke bowl");
                }
                return;
            }

            if (TanganPemain.instance.heldObject.GetComponent<BowlController>() != null)
            {
                if (TanganPemain.instance.heldObject != gameObject)
                {
                    BowlController heldBowl = TanganPemain.instance.heldObject.GetComponent<BowlController>();

                    if (heldBowl.DaftarBahan.Count != 0 && GetAllIngredientStateSame(heldBowl))
                    {
                        Debug.Log("Memindahkan bahan dari bowl lain ke bowl ini");

                        DaftarBahan.AddRange(heldBowl.DaftarBahan);
                        MoveVisualIngredient();
                        heldBowl.ClearAllIngredients();

                        // Pindahkan ragi jika ada
                        MergeRagiData(heldBowl);

                        TanganPemain.instance.LepasObject();
                        return;
                    }
                    else
                    {
                        Debug.LogWarning("Bowl kosong atau state ingredient tidak sama, tidak bisa dipindahkan ke bowl");
                    }
                }
                else
                {
                    Debug.LogWarning("Lepaskan Bowl");
                    TanganPemain.instance.LepasObject();
                    return;
                }
            }


        }
        
        // Jika air penuh dan berada di wastafel tapi tidak sedang merendam 
        // maka buang airnya
        if (isWaterfull && currentLocationBowl == StateLocation.Wastafel && currentStateBowl != StateBowl.Soaking)
        {
            BuangAir();
            return;
        }

        // Ambil Object saat tidak pegang apa apa
        TanganPemain.instance.AmbilObject(gameObject);
        }

    public override void PindahSection(SectionMeja targetSection)
    {
        if (invalidSection.Contains(targetSection.sectionName))
        {
            Debug.Log("Object tidak boleh ada di " + targetSection.sectionName);
            return;
        }
        base.PindahSection(targetSection);
        currentLocationBowl = targetSection.sectionName;
    }
    public override void ReleaseInteract()
    {
        if (Washing)
        {
            StopCuci();
        }

        if (Mixing)
        {
            StopMixing();
        }
    }



}

