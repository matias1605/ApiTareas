using ApiTareas.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ApiTareas.Controllers;

[ApiController]
[Route("api/tareas-externas")]
public class TareasExternasController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    public TareasExternasController(IHttpClientFactory factory) => _httpClientFactory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://jsonplaceholder.typicode.com/todos");
            if (!response.IsSuccessStatusCode)
                return StatusCode(502, "Error al conectar con la API externa.");

            var json = await response.Content.ReadAsStringAsync();
            var todos = JsonSerializer.Deserialize<List<JsonElement>>(json);

            var result = todos!.Select(t => new TareaExternaDto
            {
                ExternalId = t.GetProperty("id").GetInt32(),
                Titulo = t.GetProperty("title").GetString()!,
                Completado = t.GetProperty("completed").GetBoolean()
            });

            return Ok(result);
        }
        catch
        {
            return StatusCode(502, "La API externa no está disponible.");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://jsonplaceholder.typicode.com/todos/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return NotFound($"No existe tarea externa con id {id}.");
            if (!response.IsSuccessStatusCode)
                return StatusCode(502, "Error al conectar con la API externa.");

            var json = await response.Content.ReadAsStringAsync();
            var t = JsonSerializer.Deserialize<JsonElement>(json);

            return Ok(new TareaExternaDto
            {
                ExternalId = t.GetProperty("id").GetInt32(),
                Titulo = t.GetProperty("title").GetString()!,
                Completado = t.GetProperty("completed").GetBoolean()
            });
        }
        catch
        {
            return StatusCode(502, "La API externa no está disponible.");
        }
    }
}