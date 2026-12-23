import { esc, dataBr, cpfBr } from './util.js';
import { telaCadastro } from './cadastro.js';

export const telaClientes = () => telaCadastro({
    caminho: 'clientes', titulo: 'Clientes', novo: 'Novo cliente', nome: c => c.nome,
    aoApagar: 'Só dá para apagar quem nunca alugou.',
    colunas: [
        ['Nome', c => `<b>${esc(c.nome)}</b><br><small>${esc(c.telefone)}</small>`],
        ['CPF', c => cpfBr(c.cpf), 'some'],
        ['Nascimento', c => dataBr(c.nascimento), 'some'],
        ['Endereço', c => esc(c.endereco), 'some'],
        ['Com ele', c => c.comEle ? `${c.comEle} ${c.comEle === 1 ? 'filme' : 'filmes'}` : 'nada']
    ],
    campos: c => `<label>Nome<input name="nome" required maxlength="80" value="${esc(c?.nome)}"></label>
        <div class="dupla"><label>CPF<input name="cpf" required inputmode="numeric" maxlength="14" value="${c ? cpfBr(c.cpf) : ''}"></label><label>Nascimento<input name="nascimento" type="date" required value="${c?.nascimento ?? ''}"></label></div>
        <label>Telefone<input name="telefone" type="tel" required maxlength="20" value="${esc(c?.telefone)}"></label>
        <label>Endereço<input name="endereco" required maxlength="160" value="${esc(c?.endereco)}"></label>`,
    dados: d => d
});
