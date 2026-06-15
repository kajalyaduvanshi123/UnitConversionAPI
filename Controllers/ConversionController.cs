using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class ConversionController : ControllerBase 
    { 
        private readonly IConversionService service;
        public ConversionController(IConversionService service) 
        { this.service = service; } 
        [HttpPost] 
        public IActionResult Convert(ConvertRequest request) 
        { 
            try 
            { 
                return Ok(service.Convert(request));
            } 
            catch (Exception ex) 
            { 
                return BadRequest(ex.Message);
            } 
        } 
    }
}
