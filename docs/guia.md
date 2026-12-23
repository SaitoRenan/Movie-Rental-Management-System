# Guia de estudo: Locadora

Este guia é para entender o projeto e conseguir explicar cada parte dele.

## 1. Como abrir

1. No Rider, abra o arquivo `Locadora.slnx`.
2. Escolha `Locadora.Web: web` ao lado do botão verde e clique nele.
3. Na primeira vez, digite a senha do MySQL na tela que aparece. O banco é criado sozinho.
4. O site fica em http://localhost:5082 enquanto o Rider estiver rodando. Para mudar os dados, entre com `admin` e `rebobine`.

## 2. O caminho de um clique

```text
Tela (navegador)  →  Controller  →  Service  →  Repository  →  MySQL
   wwwroot/js         recebe o      confere     faz o SQL
                      pedido        a regra
```

A tela nunca fala com o banco. Quando não há regra, o Controller chama direto o Repository.

## 3. O que virou o quê

| No console | Na web |
| --- | --- |
| `Filme.cs`, `Cliente.cs`, `Atendente.cs`, `Locacao.cs` | `Models/Modelos.cs` |
| `Atendente : Cliente : Endereco` | Três tabelas separadas, porque um atendente não *é* um cliente |
| Um cliente, um filme e uma locação na memória | Quantos quiser, guardados no MySQL |
| `locacao.ValorCobrado = 25` | `LocacaoService.Valor`, com os mesmos 25 reais |
| Data de devolução digitada, sem multa | Prazo em dias e multa calculada |
| Menu com `Console.ReadLine` | Telas em `wwwroot/` |

## 4. Por onde começar a ler

Comece pelos atendentes, que são a parte mais simples:

1. `web/Banco/01-tabelas.sql`: a tabela `atendentes`.
2. `web/Models/Pedidos.cs`: o `AtendentePedido`, com as conferências.
3. `web/Repositories/AtendenteRepository.cs`: o SQL.
4. `web/Controllers/AtendentesController.cs`: os endereços da API.
5. `web/wwwroot/js/atendentes.js`: a tela.

Depois leia os filmes, que têm `LEFT JOIN` com `COUNT`. Deixe `web/Services/LocacaoService.cs` por último, porque é onde estão as regras.

## 5. As regras que importam

**Quantas fitas sobram é uma conta, não uma coluna.** A tabela guarda só o total de cópias. O que está disponível é o total menos as locações em aberto. Assim o número nunca fica errado.

**A última fita.** Em `AlugarAsync`, o `FOR UPDATE` segura a linha do filme. Se dois atendentes clicarem juntos, o segundo espera o primeiro terminar e só então conta as cópias. O teste `Dois_atendentes_e_uma_fita_so` prova.

**A multa.** São 5 reais por dia de atraso, até 100. Os números ficam no começo do `LocacaoService.cs`, então mudar a regra é mudar uma linha.

**Devolver duas vezes não cobra duas multas.** O `UPDATE` só vale se `devolvida_em` ainda estiver vazio.

## 6. Exercícios

Faça na ordem. Cada um é um commit.

1. **Fácil:** mude a multa para 3 reais por dia. Rode os testes e veja quais falham. Depois arrume os testes.
2. **Médio:** faça o preço ser de 15 reais para filmes com mais de 20 anos.
3. **Médio:** mostre no painel qual atendente mais alugou, com `GROUP BY`.
4. **Difícil:** crie uma lista de espera para quando todas as cópias estiverem na rua.

## 7. Se perguntarem em uma entrevista

- **"O que acontece se duas pessoas alugarem a última cópia ao mesmo tempo?"** A linha do filme fica travada durante a transação. A segunda pessoa espera e recebe o aviso de que acabou.
- **"Por que a quantidade disponível não é uma coluna?"** Porque ela pode ser calculada. Se eu guardasse, teria de lembrar de atualizar em todo lugar.
- **"Por que separar Controller, Service e Repository?"** O Controller recebe o pedido, o Service decide se pode e o Repository faz o SQL. Assim dá para testar a regra sem abrir o site.
- **"Como você testou?"** As contas têm testes sem banco. O resto roda com um MySQL de verdade, criado e apagado a cada teste.
