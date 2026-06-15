using System.Runtime.CompilerServices;
using Unity;
using UnityEngine;

public class tutupKukusan : InteractableObjet
{
    public static tutupKukusan instance;

    void Awake()
    {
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
        if (KukusanController.instance.iskukusanClose == false)
        {
            TutupKukusan();
        }
    }
    public void TutupKukusan()
    {
        KukusanController.instance.iskukusanClose = true;
        SpriteRenderer spriteRenderer = KukusanController.instance.tutupKukusanobject.GetComponent<SpriteRenderer>();
        AnimationHelper.FadeIn(spriteRenderer, 0.5f);
        AnimationHelper.FadeOut(gameObject.GetComponent<SpriteRenderer>(), 0.5f);
        
       
    }
    public void BukaKukusan()
    {
        KukusanController.instance.iskukusanClose = false;
        SpriteRenderer spriteRenderer = KukusanController.instance.tutupKukusanobject.GetComponent<SpriteRenderer>();
        AnimationHelper.FadeOut(spriteRenderer, 0.5f);
        AnimationHelper.FadeIn(gameObject.GetComponent<SpriteRenderer>(), 0.5f);

        if (KukusanController.instance.curentstateKukusan == StateKukusan.steamed)
        {
            KukusanController.instance.curentstateKukusan = StateKukusan.kosong;
            KukusanController.instance.currentTime = 0f;
        }
    }

}