using System.ComponentModel.DataAnnotations;

namespace Locadora.Models;

// O que a tela manda para a API. As regras em [ ] são conferidas antes de o Controller rodar.

public record FilmePedido(
    [Required(ErrorMessage = "Escreva o título."), StringLength(80, ErrorMessage = "Título longo demais.")] string Titulo,
    [Required(ErrorMessage = "Escolha o gênero."), AllowedValues("Ação", "Animação", "Comédia", "Drama", "Ficção", "Romance", "Terror", ErrorMessage = "Escolha um gênero da lista.")] string Genero,
    [Range(1888, 2100, ErrorMessage = "Confira o ano.")] int Ano,
    [Required(ErrorMessage = "Escreva o diretor."), StringLength(80, ErrorMessage = "Nome do diretor longo demais.")] string Diretor,
    [Range(1, 900, ErrorMessage = "Confira a duração, em minutos.")] int DuracaoMin,
    [AllowedValues(0, 10, 12, 14, 16, 18, ErrorMessage = "Escolha a classificação da lista.")] int Classificacao,
    [Range(1, 500, ErrorMessage = "A loja precisa ter pelo menos uma cópia.")] int Copias);

public record ClientePedido(
    [Required(ErrorMessage = "Escreva o nome."), StringLength(80, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva o CPF."), Cpf] string Cpf,
    DateOnly Nascimento,
    [Required(ErrorMessage = "Escreva o telefone."), StringLength(20, ErrorMessage = "Telefone longo demais.")] string Telefone,
    [Required(ErrorMessage = "Escreva o endereço."), StringLength(160, ErrorMessage = "Endereço longo demais.")] string Endereco) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        if (Nascimento >= hoje || Nascimento < hoje.AddYears(-120)) yield return new ValidationResult("Confira a data de nascimento.");
    }
}

public record AtendentePedido(
    [Required(ErrorMessage = "Escreva o nome."), StringLength(80, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva o CPF."), Cpf] string Cpf,
    [Required(ErrorMessage = "Escreva o telefone."), StringLength(20, ErrorMessage = "Telefone longo demais.")] string Telefone,
    [Range(0, 1_000_000, ErrorMessage = "Confira o salário.")] decimal Salario);

public record LocacaoPedido(
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o filme.")] int FilmeId,
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o cliente.")] int ClienteId,
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o atendente.")] int AtendenteId,
    [Range(1, 7, ErrorMessage = "O prazo vai de 1 a 7 dias.")] int Dias = 3);

public record EntrarPedido(
    [Required(ErrorMessage = "Escreva o usuário.")] string Usuario,
    [Required(ErrorMessage = "Escreva a senha.")] string Senha);
