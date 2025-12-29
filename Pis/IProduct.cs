using System;
using System.Collections.Generic;
using System.Text;

namespace Pis;

public interface IProduct
{
    decimal Price { get; }
    string Kind { get; } // чтобы удобно различать (Fruit/Juice)
}

