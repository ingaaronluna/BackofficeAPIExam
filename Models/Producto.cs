namespace BackofficeApi.Models;

public class Producto
{
    public string Codigo { get; set; } = string.Empty;

    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public bool Activo { get; set; } = true;

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}

