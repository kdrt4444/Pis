using System;
using System.Collections.Generic;
using System.Text;

namespace Pis;

public sealed class Fruit : IProduct
{
    public string Type { get; }
    public string Variety { get; }
    public decimal Price { get; }
    public string OriginCountry { get; }

    public string Kind => "Fruit";

    public Fruit(string type, string variety, decimal price, string originCountry)
    {
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type is required.", nameof(type));
        if (string.IsNullOrWhiteSpace(variety)) throw new ArgumentException("Variety is required.", nameof(variety));
        if (string.IsNullOrWhiteSpace(originCountry)) throw new ArgumentException("OriginCountry is required.", nameof(originCountry));
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        Type = type;
        Variety = variety;
        Price = price;
        OriginCountry = originCountry;
    }
}


