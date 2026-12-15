using BackofficeApi.Dtos;

namespace BackofficeApi.Services;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioDto>> ListarAsync();
    Task<UsuarioDto?> ObtenerPorIdAsync(int id, bool incluirTelefono = false);
    Task<UsuarioDto?> CrearAsync(UsuarioCrearDto dto);
}