namespace WebApplication1.Converters;

using WebApplication1.Interfaces;

public class WeightConverter : IUnitConverter 
{ 
    private readonly Dictionary<string, double> factors = new() 
    { 
        { "kilogram", 1 }, 
        { "gram", 0.001 }, 
        { "pound", 0.45359237 }, 
        { "ounce", 0.0283495 } 
    }; 
    public bool CanConvert(string fromUnit, string toUnit) 
    {
        return factors.ContainsKey(fromUnit.ToLower()) && factors.ContainsKey(toUnit.ToLower());
    } 
    public double Convert(double value, string fromUnit, string toUnit) 
    { var baseValue = value * factors[fromUnit.ToLower()]; 
        return baseValue / factors[toUnit.ToLower()]; 
    } 
}
