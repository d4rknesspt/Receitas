using Receitas.Models.Dtos;

namespace Receitas.Services;

public interface IAuthService
{
    Task<AuthRespostaDto?> RegistarAsync(RegistoDto dto);
    Task<AuthRespostaDto?> LoginAsync(LoginDto dto);
    Task<PerfilDto?> ObterPerfilAsync(int utilizadorId);
    Task<AuthRespostaDto?> AtualizarPerfilAsync(int utilizadorId, PerfilAtualizarDto dto);
    Task AlterarPasswordAsync(int utilizadorId, AlterarPasswordDto dto);
}