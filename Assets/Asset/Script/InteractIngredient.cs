using UnityEngine;
using UnityEngine.Rendering;

public class InteractIngredient : InteractableObjet
{
    public SectionMeja currentScriptSection;

    public int currentSlotIndex;

    public virtual void PindahSection(SectionMeja targetSection)
    {
        int indexSlotKosong = targetSection.GetAvailableSlotIndex();

        if (indexSlotKosong == -1)
        {
            return;
        }

        DataSlotSection slotTersedia = targetSection.daftarSlotSection[indexSlotKosong];

        // PINDAH POSISI
        transform.position = slotTersedia.slotPosition.position;

        transform.SetParent(slotTersedia.slotPosition);

        // SORTING
        SortingGroup sortingGroup = GetComponent<SortingGroup>();
        SpriteRenderer sectionSprite = targetSection.GetComponent<SpriteRenderer>();

        sortingGroup.sortingLayerName = sectionSprite.sortingLayerName;
        sortingGroup.sortingOrder = sectionSprite.sortingOrder + 1;

        // SLOT
        slotTersedia.IsiSlot(this);

        if (currentScriptSection != null)
        {
            currentScriptSection.daftarSlotSection[currentSlotIndex].KosongkanSlot();
        }

        // UPDATE DATA
        currentScriptSection = targetSection;

        currentSlotIndex = indexSlotKosong;
    }

}
