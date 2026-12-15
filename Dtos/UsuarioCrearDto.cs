using System.ComponentModel.DataAnnotations;

namespace BackofficeApi.Dtos;

public class UsuarioCrearDto
{

    [Required(ErrorMessage = "El código es obligatorio")]
    [StringLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(30)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "Correo inválido")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;


    [Range(0.01, 9999.99, ErrorMessage = "El precio debe ser mayor que cero")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Indique una categoría válida")]
    public int CategoriaId { get; set; }


    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres")]
    public string Password { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }
}
