using Microsoft.Extensions.Options;
using Receitas.DAL.Repositories;
using Receitas.Models;
using Receitas.Models.Dtos;
using Receitas.Services;

namespace Receitas.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly BaseDadosTeste _bd = new();
    private readonly AuthService _servico;

    public AuthServiceTests()
    {
        var definicoes = new JwtSettings
        {
            Key = "chave-de-teste-com-mais-de-32-caracteres-0123456789",
            Issuer = "Receitas.Testes",
            Audience = "Receitas.Testes",
            ExpiraEmMinutos = 5
        };

        _servico = new AuthService(new UtilizadorRepository(_bd.Db), Options.Create(definicoes));
    }

    public void Dispose() => _bd.Dispose();

    private Task<AuthRespostaDto?> Registar(string nome, string email, string password = "Segredo123")
    {
        return _servico.RegistarAsync(new RegistoDto { Nome = nome, Email = email, Password = password });
    }

    [Fact]
    public async Task Registar_CriaUtilizadorComPerfilUtilizadorEPasswordCifrada()
    {
        var resposta = await Registar("  Ana  ", "  ANA@Teste.PT ");

        Assert.NotNull(resposta);
        Assert.Equal("Ana", resposta.Nome);
        Assert.Equal("ana@teste.pt", resposta.Email);
        Assert.Equal("Utilizador", resposta.Perfil);
        Assert.False(string.IsNullOrWhiteSpace(resposta.Token));

        var guardado = await new UtilizadorRepository(_bd.Db).ObterPorEmailAsync("ana@teste.pt");
        Assert.NotNull(guardado);
        Assert.Equal(Perfil.Utilizador, guardado.Perfil);
        Assert.NotEqual("Segredo123", guardado.PasswordHash);
    }

    [Fact]
    public async Task Registar_EmailJaExistente_DevolveNulo()
    {
        await Registar("Ana", "ana@teste.pt");

        Assert.Null(await Registar("Outra Ana", "ANA@teste.pt"));
    }

    [Fact]
    public async Task Login_CredenciaisCertas_DevolveTokenEId()
    {
        var registo = await Registar("Ana", "ana@teste.pt");

        var login = await _servico.LoginAsync(new LoginDto { Email = "ana@teste.pt", Password = "Segredo123" });

        Assert.NotNull(login);
        Assert.NotNull(registo);
        Assert.Equal(registo.Id, login.Id);
        Assert.False(string.IsNullOrWhiteSpace(login.Token));
    }

    [Fact]
    public async Task Login_PasswordErrada_DevolveNulo()
    {
        await Registar("Ana", "ana@teste.pt");

        Assert.Null(await _servico.LoginAsync(new LoginDto { Email = "ana@teste.pt", Password = "errada" }));
    }

    [Fact]
    public async Task Login_EmailInexistente_DevolveNulo()
    {
        Assert.Null(await _servico.LoginAsync(new LoginDto { Email = "ninguem@teste.pt", Password = "Segredo123" }));
    }

    [Fact]
    public async Task Login_UtilizadorBloqueado_DevolveNulo()
    {
        var registo = await Registar("Ana", "ana@teste.pt");
        Assert.NotNull(registo);
        await new UtilizadorRepository(_bd.Db).DefinirBloqueioAsync(registo.Id, true);

        Assert.Null(await _servico.LoginAsync(new LoginDto { Email = "ana@teste.pt", Password = "Segredo123" }));
    }

    [Fact]
    public async Task AlterarPassword_ComAAtualErrada_LancaExcecao()
    {
        var registo = await Registar("Ana", "ana@teste.pt");
        Assert.NotNull(registo);

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _servico.AlterarPasswordAsync(
                registo.Id,
                new AlterarPasswordDto { PasswordAtual = "errada", NovaPassword = "NovaSegredo456" }));
    }

    [Fact]
    public async Task AlterarPassword_ComAAtualCerta_PermiteEntrarComANova()
    {
        var registo = await Registar("Ana", "ana@teste.pt");
        Assert.NotNull(registo);

        await _servico.AlterarPasswordAsync(
            registo.Id,
            new AlterarPasswordDto { PasswordAtual = "Segredo123", NovaPassword = "NovaSegredo456" });

        Assert.Null(await _servico.LoginAsync(new LoginDto { Email = "ana@teste.pt", Password = "Segredo123" }));
        Assert.NotNull(await _servico.LoginAsync(new LoginDto { Email = "ana@teste.pt", Password = "NovaSegredo456" }));
    }

    [Fact]
    public async Task AtualizarPerfil_EmailDeOutroUtilizador_LancaExcecao()
    {
        await Registar("Ana", "ana@teste.pt");
        var rui = await Registar("Rui", "rui@teste.pt");
        Assert.NotNull(rui);

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _servico.AtualizarPerfilAsync(rui.Id, new PerfilAtualizarDto { Nome = "Rui", Email = "ana@teste.pt" }));
    }

    [Fact]
    public async Task AtualizarPerfil_MantendoOProprioEmail_FuncionaEDevolveSessaoNova()
    {
        var ana = await Registar("Ana", "ana@teste.pt");
        Assert.NotNull(ana);

        var resposta = await _servico.AtualizarPerfilAsync(
            ana.Id, new PerfilAtualizarDto { Nome = "Ana Maria", Email = "ana@teste.pt" });

        Assert.NotNull(resposta);
        Assert.Equal("Ana Maria", resposta.Nome);
        Assert.False(string.IsNullOrWhiteSpace(resposta.Token));
    }
}