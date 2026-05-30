using ApiTareas.ML;
using Microsoft.AspNetCore.Mvc;

namespace ApiTareas.Controllers;

[ApiController]
[Route("api/ml")]
public class MlController : ControllerBase
{
    [HttpPost("sentimiento")]
    public IActionResult Sentimiento([FromBody] SentimentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Comentario))
            return BadRequest("El comentario es obligatorio.");

        var sentimiento = SentimentModel.Predict(request.Comentario);
        return Ok(new { comentario = request.Comentario, sentimiento });
    }
}

public record SentimentRequest(string Comentario);