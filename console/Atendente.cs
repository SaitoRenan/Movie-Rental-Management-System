namespace ProvaPOO;

public class Atendente : Cliente
{
    public decimal Salario { get; set; }
    
    public Atendente()
    {}

    public Atendente(string logradouro, string numero, string cidade, string bairro, string cep, string nomeCompleto, string cpf, DateTime dataNascimento, string telefone, Endereco enderecoResidencial, decimal salario) : base(logradouro, numero, cidade, bairro, cep, nomeCompleto, cpf, dataNascimento, telefone, enderecoResidencial)
    {
        Salario = salario;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, {nameof(Salario)}: {Salario}";
    }
}