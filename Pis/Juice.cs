using System;
using System.Collections.Generic;
using System.Text;

namespace Pis;

public sealed class Juice : IProduct
{
    public decimal Price { get; }
    public string MadeFrom { get; }

    public string Kind => "Juice";

    public Juice(decimal price, string madeFrom)
    {
        if (string.IsNullOrWhiteSpace(madeFrom)) throw new ArgumentException("MadeFrom is required.", nameof(madeFrom));
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        Price = price;
        MadeFrom = madeFrom;
    }
}


