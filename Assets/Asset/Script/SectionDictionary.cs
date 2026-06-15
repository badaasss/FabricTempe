using System.Collections.Generic;
using UnityEngine;



class SectionDictionary : MonoBehaviour
{

    public static SectionDictionary instance; // Singleton instance

    public List<SectionMeja> sectionMejaScript = new List<SectionMeja>(); // List untuk menyimpan semua section meja

    public Dictionary<StateLocation, SectionMeja> sectionDictionary = new Dictionary<StateLocation, SectionMeja>(); // Dictionary untuk menyimpan section meja berdasarkan nama
    private void Awake()
    {
        // Singleton pattern to ensure only one instance of SectionDictionary exists
        if (instance == null)
        {
            instance = this;

            // Inisialisasi dictionary dengan data dari list sectionMejaScript
            foreach (SectionMeja section in sectionMejaScript)
            {
                if (!sectionDictionary.ContainsKey(section.sectionName))
                {
                    sectionDictionary.Add(section.sectionName, section);
                }
                else
                {
                    Debug.LogWarning("Duplicate section name found: " + section.sectionName);
                }
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public SectionMeja getSectionMejaByName( StateLocation name)
    {
        if (sectionDictionary.TryGetValue(name, out SectionMeja section))
        {
            return section;
        }
        else
        {
            Debug.LogWarning("Section with name " + name + " not found in dictionary.");
            return null;
        }
    }
}