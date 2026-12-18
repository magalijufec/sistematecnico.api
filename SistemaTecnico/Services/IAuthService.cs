using SistemaTecnico.DTO;

namespace SistemaTecnico.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDTO?> LoginAsync(LoginDTO dto, string ip, string navegador);

        Task CambiarPasswordAsync(int idUsuario, CambiarPasswordDTO dto);
    }
}
