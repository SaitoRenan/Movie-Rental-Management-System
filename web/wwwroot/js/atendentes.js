import { esc, cpfBr, reais } from './util.js';
import { telaCadastro } from './cadastro.js';

export const telaAtendentes = () => telaCadastro({
    caminho: 'atendentes', titulo: 'Atendentes', novo: 'Novo atendente', nome: a => a.nome,
    aoApagar: 'Só dá para apagar quem nunca registrou uma locação.',
    colunas: [
        ['Nome', a => `<b>${esc(a.nome)}</b>`],
        ['CPF', a => cpfBr(a.cpf), 'some'],
        ['Telefone', a => esc(a.telefone)],
        ['Salário', a => reais(a.salario), 'num some']
    ],
    campos: a => `<label>Nome<input name="nome" required maxlength="80" value="${esc(a?.nome)}"></label>
        <div class="dupla"><label>CPF<input name="cpf" required inputmode="numeric" maxlength="14" value="${a ? cpfBr(a.cpf) : ''}"></label><label>Telefone<input name="telefone" type="tel" required maxlength="20" value="${esc(a?.telefone)}"></label></div>
        <label>Salário (R$)<input name="salario" type="number" min="0" step="0.01" required value="${a?.salario ?? ''}"></label>`,
    dados: d => ({ ...d, salario: +d.salario })
});
