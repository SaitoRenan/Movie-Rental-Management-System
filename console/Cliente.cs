namespace ProvaPOO;

public class Cliente : Endereco
{
    public string NomeCompleto { get; set; }
    public string CPF { get; set; }
    public DateTime DataNascimento { get; set; }
    public string Telefone { get; set; }
    public Endereco EnderecoResidencial { get; set; }
    
    public Cliente()
    {}

    public Cliente(string logradouro, string numero, string cidade, string bairro, string cep, string nomeCompleto, string cpf, DateTime dataNascimento, string telefone, Endereco enderecoResidencial) : base(logradouro, numero, cidade, bairro, cep)
    {
        NomeCompleto = nomeCompleto;
        CPF = cpf;
        DataNascimento = dataNascimento;
        Telefone = telefone;
        EnderecoResidencial = enderecoResidencial;
    }

    public override string ToString()
    {
        return
            $"{nameof(NomeCompleto)}: {NomeCompleto}, {nameof(CPF)}: {CPF}, {nameof(DataNascimento)}: {DataNascimento}, {nameof(Telefone)}: {Telefone}, {nameof(EnderecoResidencial)}: {EnderecoResidencial}";
    }
    
}