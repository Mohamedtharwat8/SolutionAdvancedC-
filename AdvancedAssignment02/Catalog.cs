using System.Diagnostics;
using System.Xml.Linq;

namespace Assignment_session_2;

public delegate bool Search(Product proc);

public class Catalog
{
    List<Product> catalog = new()
    {
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
    new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
    };

    public static List<Product> SearchProducts(List<Product> proc, Search search)
    {
        var products = new List<Product>();
       
        foreach (Product product in proc)
        {
            if(search(product))
            {
                products.Add(product);
            }
        }

        return products;
    }

    public List<Product> GetProducts()
    {
        return catalog;
    }


    public void PrintReport(Action<Product> Action)
    {
        foreach(Product product in catalog)
        {
            Action(product);
        }
    }


    public List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
    {
        List<string> result = new List<string>();
        foreach (Product product in products)
        {
            result.Add(transformer(product));
        }

        return result;
    }


    public List<Product> FilterProducts(List<Product> proc, Predicate<Product> filter){
        var products = new List<Product>();
        foreach(Product product in proc)
        {
            if (filter(product))
            {
                products.Add(product);
            }
        }
        return products;
    
    }
}
