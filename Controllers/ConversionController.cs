using Microsoft.AspNetCore.Mvc;
using UnitConversion.Interface;
using UnitConversion.Models;

namespace UnitConversion.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionController(IConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    [HttpPost]
    public IActionResult Convert(ConversionRequest request)
    {
        try
        {
            var response = _conversionService.Convert(request);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }
}