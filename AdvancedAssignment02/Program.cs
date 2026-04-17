using Assignment_session_2;

public class Program
{
    public static void Main()
    {
        #region Task 1
        Console.WriteLine("--- Electronics products ---\n");
        Catalog catalog = new Catalog();
        var result = Catalog.SearchProducts(catalog.GetProducts(), p => p.Category == "Electronics");
        foreach (var item in result)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("-------------------------------------------------------------------------------");

        Console.WriteLine("\n--- Under $50 ---\n");
        result = Catalog.SearchProducts(catalog.GetProducts(), p => p.Price < 50);
        foreach (var item in result)
        {
            Console.WriteLine(item);
        }


        Console.WriteLine("-------------------------------------------------------------------------------");

        Console.WriteLine("\n--- In Stock ---\n");
        result = Catalog.SearchProducts(catalog.GetProducts(), p => p.Stock > 0);
        foreach (var item in result)
        {
            Console.WriteLine(item);
        }


        Console.WriteLine("-------------------------------------------------------------------------------");

        Console.WriteLine("\n--- Clothing under 100 ---\n");
        result = Catalog.SearchProducts(catalog.GetProducts(), p => p.Category == "Clothing" && p.Price < 100);
        foreach (var item in result)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("-------------------------------------------------------------------------------");
        #endregion

        #region Task 2
        Console.WriteLine("\n--- ShortReport ---\n");
        catalog.PrintReport(p => Console.WriteLine($"{p.Name} - {p.Price}"));
        Console.WriteLine("-------------------------------------------------------------------------------");

        Console.WriteLine("\n--- DetailedReport ---\n");
        catalog.PrintReport(p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
        Console.WriteLine("-------------------------------------------------------------------------------");

        Console.WriteLine("\n--- Summary List ---\n");
        var summaryList = catalog.TransformProducts(catalog.GetProducts(), p => $"{p.Name} (${p.Price})");
        foreach (var item in summaryList)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("-------------------------------------------------------------------------------");
        Console.WriteLine("\n--- Price Labels ---\n");
        summaryList = catalog.TransformProducts(catalog.GetProducts(), p => $"{p.Name}: {(p.Price > 100 ? "Expensive": "Affordable")}");
        foreach (var item in summaryList)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("-------------------------------------------------------------------------------");
        Console.WriteLine("\n--- Low-Stock Alert ---\n");
        result = catalog.FilterProducts(catalog.GetProducts(), p => p.Stock < 20);
        summaryList = catalog.TransformProducts(result, p => $"[LOW STOCK] {p.Name}: only {p.Stock} Left" );
        foreach ( var item in summaryList)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine();
        #endregion

    }
}