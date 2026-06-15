using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class ConversionService : IConversionService
    {
        private readonly IEnumerable<IUnitConverter> converters; 
        public ConversionService(IEnumerable<IUnitConverter> converters) 
        { 
            this.converters = converters; 
        }
        public ConvertResponse Convert(ConvertRequest request) 
        { 
            foreach (var converter in converters) 
            { 
                if (converter.CanConvert(request.FromUnit, request.ToUnit)) 
                { 
                    return new ConvertResponse 
                    { 
                        OriginalValue = request.Value, 
                        FromUnit = request.FromUnit, 
                        ToUnit = request.ToUnit,
                        ConvertedValue = converter.Convert(request.Value, request.FromUnit, request.ToUnit) 
                    }; 
                } 
            } 
            throw new Exception("Unsupported conversion.");
        }
    }
}
