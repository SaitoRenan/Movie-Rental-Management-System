using Locadora.Models;
using Locadora.Services;

namespace Locadora.Testes;

/// <summary>Testes só das contas. Não precisam de banco.</summary>
public class LocacaoServiceTests
{
    private static readonly DateOnly Prazo = new(2027, 2, 27);

    [Theory]
    [InlineData(-2, 0)]    // devolveu antes
    [InlineData(0, 0)]     // no dia
    [InlineData(1, 5)]
    [InlineData(3, 15)]    // passa de fevereiro para março
    [InlineData(20, 100)]
    [InlineData(365, 100)] // a multa tem limite
    public void Multa_por_atraso(int dias, int multa) => Assert.Equal(multa, LocacaoService.Multa(Prazo, Prazo.AddDays(dias)));

    [Theory]
    [InlineData("2010-06-15", 16)] // faz aniversário hoje
    [InlineData("2010-06-16", 15)] // só amanhã
    [InlineData("2008-02-29", 18)] // nasceu em ano bissexto
    public void Idade_conta_o_aniversario(string nascimento, int anos) => Assert.Equal(anos, LocacaoService.Idade(DateOnly.Parse(nascimento), new DateOnly(2026, 6, 15)));

    [Theory]
    [InlineData("529.982.247-25", true)]
    [InlineData("529.982.247-26", false)]
    [InlineData("111.111.111-11", false)]
    public void Confere_o_cpf(string cpf, bool certo) => Assert.Equal(certo, CpfAttribute.Certo(cpf));
}
