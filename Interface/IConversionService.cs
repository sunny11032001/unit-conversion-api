using UnitConversion.Models;

namespace UnitConversion.Interface
{
    public interface IConversionService
    {
         ConversionResponse Convert(ConversionRequest request);
    }
}
