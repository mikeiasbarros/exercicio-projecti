using System.Globalization;

namespace projecti.Entities;

public class ImportedProduct : Product
{
    // atributs
    public double CustomsFee { get; set; }
   
    
    
    // methods
    public double TotalPrice( )
    {
       
        return  Price + CustomsFee;
    }
    
    
    public override string PriceTag()
    {
        return $"{ProductName} $ {TotalPrice().ToString("f2",CultureInfo.InvariantCulture)} (CustomsFee: ${CustomsFee.ToString("f2",CultureInfo.InvariantCulture)} )";
    }

}