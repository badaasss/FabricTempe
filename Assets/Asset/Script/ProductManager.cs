using System.Collections.Generic;
using UnityEngine;

public class ProductManager : MonoBehaviour
{
    public static ProductManager instance ;
    public List<ProductController> daftarProduct ;

    private void Awake()
    {
        instance = this;
    }
    
}
