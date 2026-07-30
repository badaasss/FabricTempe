using System.Collections.Generic;
using UnityEngine;

public class ProductManager : MonoBehaviour
{
    public static ProductManager instance ;
    public List<ProductController> daftarProduct ;

    private void Awake()
    {
        instance = this;
        if (daftarProduct == null) daftarProduct = new List<ProductController>();
    }

    public void AddProduct(ProductController product)
    {
        if (product != null && !daftarProduct.Contains(product)) daftarProduct.Add(product);
    }

    public void RemoveProduct(ProductController product)
    {
        if (product != null) daftarProduct.Remove(product);
    }
}   
