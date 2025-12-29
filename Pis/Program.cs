using Pis;

IProduct[] products = ProductFileLoader.LoadAll("products.txt");

Console.WriteLine("Загружено товаров: " + products.Length);
Console.WriteLine("Общая стоимость: " + products.Sum(x => x.Price));

foreach (var p in products)
{
    if (p is Fruit f)
        Console.WriteLine($"ФРУКТ: {f.Type} {f.Variety} из {f.OriginCountry} — {f.Price}");
    else if (p is Juice j)
        Console.WriteLine($"СОК: из {j.MadeFrom} — {j.Price}");
}
