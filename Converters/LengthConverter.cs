namespace WebApplication1.Converters;
using WebApplication1.Interfaces;


public class LengthConverter : IUnitConverter
{
    private readonly Dictionary<string, double> factors = new() 
    { 
        { "meter", 1 },
        { "kilometer", 1000 },
        { "centimeter", 0.01 },
        { "foot", 0.3048 },
        { "inch", 0.0254 } 
    };
    public bool CanConvert(string fromUnit, string toUnit)
    {
        return factors.ContainsKey(fromUnit.ToLower()) && factors.ContainsKey(toUnit.ToLower()); 
    }
    public double Convert(double value, string fromUnit, string toUnit)
    { 
        var baseValue = value * factors[fromUnit.ToLower()]; 
        return baseValue / factors[toUnit.ToLower()]; 
    }
}
