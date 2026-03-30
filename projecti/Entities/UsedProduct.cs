using System.Globalization;

namespace projecti.Entities;

public class UsedProduct : Product
{
    public DateTime ManufactureDate { get; set; }

    public override string PriceTag()
    {
        return $"{ProductName} (used) $ {Price.ToString("f2", CultureInfo.InvariantCulture)} (Manufacture date: {ManufactureDate:dd/MM/yyyy})";
        ;
    }
}