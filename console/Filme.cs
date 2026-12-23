namespace ProvaPOO;

public class Filme
{
    public string Titulo { get; set; }
    public string Genero { get; set; }
    public int AnoLancamento { get; set; }
    public string Diretor { get; set; }
    public int DuracaoMinutos { get; set; }
    
    public Filme()
    {}

    public Filme(string titulo, string genero, int anoLancamento, string diretor, int duracaoMinutos)
    {
        Titulo = titulo;
        Genero = genero;
        AnoLancamento = anoLancamento;
        Diretor = diretor;
        DuracaoMinutos = duracaoMinutos;
    }

    public override string ToString()
    {
        return
            $"{nameof(Titulo)}: {Titulo}, {nameof(Genero)}: {Genero}, {nameof(AnoLancamento)}: {AnoLancamento}, {nameof(Diretor)}: {Diretor}, {nameof(DuracaoMinutos)}: {DuracaoMinutos}";
    }
}