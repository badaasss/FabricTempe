using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class RackManager : MonoBehaviour
{
    public static RackManager instance;
    public int AvailableRack;
    public List<FermentationRack> DaftarRack;

    private void Awake()
    {
        // Singleton pattern to ensure only one instance of TanganPemain exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Start()
    {
        AvailRack(AvailableRack);
    }

    public void AvailRack(int jumlahrackAvail)
    {
        for(int i = 0; i < jumlahrackAvail; i++ )
        {
            FermentationRack RackAvail = GetRackLocked();

                // Ubah statusnya menjadi diisi (misal: Filled atau Occupied)
            RackAvail.currentStateRack = StateRack.Available;
        }
        
    }   
    public FermentationRack GetRackLocked()
    {
        {
            // Cari rak pertama yang statusnya Locked
            FermentationRack rakTerpilih = DaftarRack.Find(rack =>rack.currentStateRack == StateRack.Locked );

            // rakTerpilih akan otomatis bernilai null jika tidak ada rak yang cocok
            return rakTerpilih;
        }
    }
    public FermentationRack GetRackTersedia()
    {
        {
            // Cari rak pertama yang statusnya Available DAN punya slot kosong
            FermentationRack rakTerpilih = DaftarRack.Find(rack =>rack.currentStateRack == StateRack.Available &&
                rack.GetAllDataSlotEmpty() != null
            );

            // rakTerpilih akan otomatis bernilai null jika tidak ada rak yang cocok
            return rakTerpilih;
        }
    }
}