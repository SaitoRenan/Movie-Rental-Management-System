import { ler, criar } from './api.js';
import { $, esc, dataBr, reais, avisar, confirmar } from './util.js';

const situacao = l => l.diasDeAtraso ? `<span class="selo ruim">${l.diasDeAtraso} ${l.diasDeAtraso === 1 ? 'dia' : 'dias'} de atraso</span>` : `<span class="selo bom">No prazo</span>`;

export async function telaLocacoes(aba) {
    const voltaram = aba === 'devolvidas', lista = await ler('locacoes?abertas=' + !voltaram);
    $('#tela').innerHTML = `
        <div class="cabeca"><h1>Locações</h1><a class="botao" href="#filmes">Alugar um filme</a></div>
        <nav class="abas" aria-label="Locações"><a href="#locacoes" ${voltaram ? '' : 'aria-current="page"'}>Na rua</a><a href="#locacoes/devolvidas" ${voltaram ? 'aria-current="page"' : ''}>Devolvidas</a></nav>
        ${lista.length ? `<div class="rolar"><table><thead><tr><th>Filme</th><th>Cliente</th><th class="some">Atendente</th><th class="some"></th><th class="num">Valor</th>${voltaram ? '' : '<th></th>'}</tr></thead><tbody>
        ${lista.map(l => `<tr><td><b>${esc(l.filme)}</b><br><small>${voltaram ? 'Voltou em ' + dataBr(l.devolvidaEm) : 'Volta até ' + dataBr(l.prevista)}</small></td><td>${esc(l.cliente)}<br><small class="some">${esc(l.telefone)}</small></td><td class="some">${esc(l.atendente)}</td>
            <td class="some">${situacao(l)}</td>
            <td class="num">${reais(l.valor)}${l.multa ? `<br><small class="ruim">mais ${reais(l.multa)}</small>` : ''}</td>
            ${voltaram ? '' : `<td><div class="acoes"><button class="mini" data-id="${l.id}">Devolver</button></div></td>`}</tr>`).join('')}</tbody></table></div>`
        : `<div class="vazio"><p>${voltaram ? 'Nenhuma devolução ainda.' : 'Nenhum filme na rua.'}</p></div>`}`;
    $('#tela').onclick = e => {
        const l = !voltaram && lista.find(x => x.id == e.target.dataset?.id);
        if (l) confirmar(`Receber ${l.filme}?`, l.multa ? `${l.cliente} atrasou ${l.diasDeAtraso} dias. A multa é de ${reais(l.multa)}.` : `${l.cliente} devolveu no prazo. Não tem multa.`, 'Receber', async () => {
            const { multa } = await criar(`locacoes/${l.id}/devolucao`);
            avisar(multa ? `Devolvido. Cobre ${reais(multa)} de multa.` : 'Devolvido.');
            telaLocacoes();
        });
    };
}
