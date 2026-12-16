using BackofficeApi.Dtos;

namespace BackofficeApi.Services;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioDto>> ListarAsync();
    Task<IEnumerable<UsuarioDto>> ListarSinNumeroAsync();
    Task<UsuarioDto?> ObtenerPorIdAsync(int id);
    Task<UsuarioDto?> CrearAsync(UsuarioCrearDto dto);
}
