using WebApplication1.Models;

namespace WebApplication1.Interfaces
{
    public interface IConversionService
    {
        ConvertResponse Convert(ConvertRequest request);
    }
}
