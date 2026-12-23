namespace ProvaPOO;

public class Locacao
{
    public Cliente ClienteLocador { get; set; }
    public Atendente Atendente { get; set; }
    public Filme FilmeAlugado  {get; set;}
    public DateTime DataLocacao { get; set; }
    public DateTime DataLocacaoPrevista { get; set; }
    public double ValorCobrado { get; set; }
    
    public Locacao()
    {}

    public Locacao(Cliente clienteLocador, Atendente atendente, Filme filmeAlugado, DateTime dataLocacao, DateTime dataLocacaoPrevista, double valorCobrado)
    {
        ClienteLocador = clienteLocador;
        Atendente = atendente;
        FilmeAlugado = filmeAlugado;
        DataLocacao = dataLocacao;
        DataLocacaoPrevista = dataLocacaoPrevista;
        ValorCobrado = valorCobrado;
    }

    public override string ToString()
    {
        return
            $"{nameof(ClienteLocador)}: {ClienteLocador}, {nameof(Atendente)}: {Atendente}, {nameof(FilmeAlugado)}: {FilmeAlugado}, {nameof(DataLocacao)}: {DataLocacao}, {nameof(DataLocacaoPrevista)}: {DataLocacaoPrevista}, {nameof(ValorCobrado)}: {ValorCobrado}";
    }
}