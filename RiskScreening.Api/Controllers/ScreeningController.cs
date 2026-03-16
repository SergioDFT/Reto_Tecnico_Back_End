using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskScreening.Application.DTOs;
using RiskScreening.Application.Interfaces;

namespace RiskScreening.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ScreeningController : ControllerBase
{
    private readonly IScreeningService _service;

    public ScreeningController(IScreeningService service)
    {
        _service = service;
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] ScreeningSearchRequestDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.SearchTerm))
            return BadRequest(new { message = "SearchTerm es obligatorio." });

        try
        {
            var result = await _service.SearchAsync(request.SearchTerm);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.StartsWith("AWS_WAF_202_BODY::"))
            {
                var wafHtml = ex.Message["AWS_WAF_202_BODY::".Length..];

                return StatusCode(502, new
                {
                    message = "OffshoreLeaks devolvió 202 con desafío de AWS WAF.",
                    status = 202,
                    source = "OffshoreLeaks",
                    wafBody = wafHtml
                });
            }

            if (ex.Message.StartsWith("HTTP_"))
            {
                return StatusCode(502, new
                {
                    message = "La fuente externa devolvió una respuesta no procesable.",
                    detail = ex.Message
                });
            }

            return StatusCode(502, new
            {
                message = "No se pudo procesar la respuesta de la fuente externa.",
                detail = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Ocurrió un error interno durante el screening.",
                detail = ex.Message
            });
        }
    }
}