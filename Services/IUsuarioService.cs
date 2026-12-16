using BackofficeApi.Dtos;

namespace BackofficeApi.Services;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioDto>> ListarAsync(bool incluirTelefono);
    Task<UsuarioDto?> ObtenerPorIdAsync(int id, bool incluirTelefono);
    Task<UsuarioDto?> CrearAsync(UsuarioCrearDto dto);
}
