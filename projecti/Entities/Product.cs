using System.Globalization;

namespace projecti.Entities;

public class Product
{
    public string ProductName { get; set; }
    public double Price { get; set; }


    public virtual string PriceTag()
    {
        return $"{ProductName}, $ {Price.ToString("f2",CultureInfo.InvariantCulture)}";
    }
    
    
    public override string ToString()
    {
        return PriceTag() ;
    }
}