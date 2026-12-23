namespace ProvaPOO;

public class Endereco
{
    public string Logradouro { get; set; }
    public string Numero { get; set; }
    public string Cidade { get; set; }
    public string Bairro { get; set; }
    public string CEP { get; set; }
    
    public Endereco()
    {}

    public Endereco(string logradouro, string numero, string cidade, string bairro, string cep)
    {
        Logradouro = logradouro;
        Numero = numero;
        Cidade = cidade;
        Bairro = bairro;
        CEP = cep;
    }
}