using System.ComponentModel.DataAnnotations;

namespace ApiTareas.Models;

public enum EstadoTarea { Pendiente, EnProceso, Completada }
public enum PrioridadTarea { Baja, Media, Alta }

public class Tarea
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    public EstadoTarea Estado { get; set; }

    [Required]
    public PrioridadTarea Prioridad { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime FechaVencimiento { get; set; }
}