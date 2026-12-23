namespace Locadora.Models;

public class Filme
{
    public static readonly string[] Generos = ["Ação", "Animação", "Comédia", "Drama", "Ficção", "Romance", "Terror"];

    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Genero { get; set; } = "";
    public int Ano { get; set; }
    public string Diretor { get; set; } = "";
    public int DuracaoMin { get; set; }
    public int Classificacao { get; set; }
    public int Copias { get; set; }
    public int Disponiveis { get; set; } // calculado na consulta
}

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public DateOnly Nascimento { get; set; }
    public string Telefone { get; set; } = "";
    public string Endereco { get; set; } = "";
    public int ComEle { get; set; } // quantos filmes estão com o cliente agora
}

public class Atendente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Telefone { get; set; } = "";
    public decimal Salario { get; set; }
}

public class Locacao
{
    public int Id { get; set; }
    public string Filme { get; set; } = "";
    public string Cliente { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string Atendente { get; set; } = "";
    public DateOnly AlugadaEm { get; set; }
    public DateOnly Prevista { get; set; }
    public DateOnly? DevolvidaEm { get; set; }
    public decimal Valor { get; set; }
    public decimal Multa { get; set; }
    public int DiasDeAtraso { get; set; }
}

public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string SenhaHash { get; set; } = "";
}
