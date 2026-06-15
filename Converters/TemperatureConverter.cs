namespace WebApplication1.Converters;

using WebApplication1.Interfaces;

public class TemperatureConverter : IUnitConverter 
{ 
    private readonly List<string> units = ["celsius", "fahrenheit", "kelvin"]; 
    public bool CanConvert(string fromUnit, string toUnit) 
    { 
        return units.Contains(fromUnit.ToLower()) && units.Contains(toUnit.ToLower());
    } public double Convert(double value, string fromUnit, string toUnit) 
    { 
        fromUnit = fromUnit.ToLower();
        toUnit = toUnit.ToLower();
        if (fromUnit == toUnit) return value; 
        double celsius = fromUnit switch 
        { 
            "celsius" => value, "fahrenheit" => (value - 32) * 5 / 9, "kelvin" => value - 273.15, _ => throw new Exception() 
        };
        return toUnit switch { "celsius" => celsius, "fahrenheit" => celsius * 9 / 5 + 32, "kelvin" => celsius + 273.15, _ => throw new Exception() 
        };
    } 
}

