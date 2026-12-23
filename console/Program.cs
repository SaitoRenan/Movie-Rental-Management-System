using System;

namespace ProvaPOO
{
    class Program
    {
        static Cliente cliente;
        static Atendente atendente;
        static Filme filme;
        static Locacao locacao;

        static void Main(string[] args)
        {
            int menu;

            do
            {
                Console.WriteLine("Sistema da locadora");
                Console.WriteLine("1 - Cadastrar Cliente");
                Console.WriteLine("2 - Cadastrar Atendente");
                Console.WriteLine("3 - Cadastrar Filme");
                Console.WriteLine("4 - Realizar Locação");
                Console.WriteLine("5 - Mostrar Dados");
                Console.WriteLine("0 - Sair");

                Console.Write("Escolha: ");
                menu = Convert.ToInt32(Console.ReadLine());

                switch (menu)
                {
                    case 1:
                        CadastrarCliente();
                        break;

                    case 2:
                        CadastrarAtendente();
                        break;

                    case 3:
                        CadastrarFilme();
                        break;

                    case 4:
                        RealizarLocacao();
                        break;

                    case 5:
                        MostrarDados();
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opção inválida");
                        break;
                }

            } while (menu != 0);
        }

        static void CadastrarCliente()
        {
            cliente = new Cliente();
            Endereco endereco = new Endereco();

            Console.Write("Diga o nome do cliente:");
            cliente.NomeCompleto = Console.ReadLine();

            Console.Write("Diga o CPF; ");
            cliente.CPF = Console.ReadLine();

            Console.Write("Diga a Data de nascimento: ");
            cliente.DataNascimento = DateTime.Parse(Console.ReadLine());

            Console.Write("Diga o Telefone: ");
            cliente.Telefone = Console.ReadLine();

            Console.Write("Diga a cidade: ");
            endereco.Cidade = Console.ReadLine();

            Console.Write("Diga o bairro: ");
            endereco.Bairro = Console.ReadLine();

            Console.Write("Diga a rua: ");
            endereco.Logradouro = Console.ReadLine();

            Console.Write("Diga o número: ");
            endereco.Numero = Console.ReadLine();

            Console.Write("Diga o CEP: ");
            endereco.CEP = Console.ReadLine();

            cliente.EnderecoResidencial = endereco;

            Console.WriteLine("Cliente cadastrado!");
        }

        static void CadastrarAtendente()
        {
            atendente = new Atendente();
            Endereco endereco = new Endereco();

            Console.Write("Diga o nome do atendente: ");
            atendente.NomeCompleto = Console.ReadLine();

            Console.Write("Diga o CPF: ");
            atendente.CPF = Console.ReadLine();

            Console.Write("Data de nascimento: ");
            atendente.DataNascimento = DateTime.Parse(Console.ReadLine());

            Console.Write("Diga o Telefone: ");
            atendente.Telefone = Console.ReadLine();

            Console.Write("Diga o salário: ");
            atendente.Salario = decimal.Parse(Console.ReadLine());

            Console.Write("Diga a cidade: ");
            endereco.Cidade = Console.ReadLine();

            Console.Write("Diga o bairro: ");
            endereco.Bairro = Console.ReadLine();

            Console.Write("Diga a rua: ");
            endereco.Logradouro = Console.ReadLine();

            Console.Write("Diga o número: ");
            endereco.Numero = Console.ReadLine();

            Console.Write("Diga o CEP: ");
            endereco.CEP = Console.ReadLine();

            atendente.EnderecoResidencial = endereco;

            Console.WriteLine("Atendente cadastrado!");
        }

        static void CadastrarFilme()
        {
            filme = new Filme();

            Console.Write("Diga o título do filme: ");
            filme.Titulo = Console.ReadLine();

            Console.Write("Diga o gênero: ");
            filme.Genero = Console.ReadLine();

            Console.Write("Diga o ano de lançamento: ");
            filme.AnoLancamento = int.Parse(Console.ReadLine());

            Console.Write("Diga o diretor: ");
            filme.Diretor = Console.ReadLine();

            Console.Write("Diga o duração: ");
            filme.DuracaoMinutos = int.Parse(Console.ReadLine());

            Console.WriteLine("Filme cadastrado!");
        }

        static void RealizarLocacao()
        {
            if (cliente == null || atendente == null || filme == null)
            {
                Console.WriteLine("Cadastre cliente, atendente e filme primeiro");
                return;
            }

            locacao = new Locacao();
            Console.WriteLine($"'informações:");
            Console.WriteLine($"Cliente: {cliente.NomeCompleto}");
            Console.WriteLine($"Filme: {filme.Titulo}");

            Console.Write("Diga a data da locação: ");
            locacao.DataLocacao = DateTime.Parse(Console.ReadLine());

            Console.Write("Diga a data de devolução: ");
            locacao.DataLocacaoPrevista = DateTime.Parse(Console.ReadLine());

            Console.Write("O valor a cobrar é 25R$ ");
            locacao.ValorCobrado = 25;

            locacao.ClienteLocador = cliente;
            locacao.Atendente = atendente;
            locacao.FilmeAlugado = filme;

            Console.WriteLine("Locação realizada!");
        }

        static void MostrarDados()
        {
            Console.WriteLine("Dados");

            if (cliente == null)
                Console.WriteLine("Cliente não cadastrado");
            else
                Console.WriteLine($"Cliente: {cliente.NomeCompleto}");

            if (atendente == null)
                Console.WriteLine("Atendente não cadastrado");
            else
                Console.WriteLine($"Atendente: {atendente.NomeCompleto}");

            if (filme == null)
                Console.WriteLine("Filme não cadastrado");
            else
                Console.WriteLine($"Filme: {filme.Titulo}");

            if (locacao == null)
                Console.WriteLine("Locação não realizada");
            else
            {
                Console.WriteLine("Informações da locação:");
                Console.WriteLine($"Cliente: {locacao.ClienteLocador.NomeCompleto}");
                Console.WriteLine($"Filme: {locacao.FilmeAlugado.Titulo}");
                Console.WriteLine($"Valor: {locacao.ValorCobrado}");
                Console.WriteLine($"Devolução: {locacao.DataLocacaoPrevista}");
            }

            Console.ReadKey();
        }
    }
}
