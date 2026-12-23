import { ler } from './api.js';
import { $, esc, reais } from './util.js';

const barras = (itens, texto) => {
    const maior = Math.max(...itens.map(i => i.valor));
    return itens.length ? `<div class="barras">${itens.map(i => `<div><span>${esc(i.nome)}</span><i style="width:${i.valor / maior * 100}%"></i><span>${texto(i.valor)}</span></div>`).join('')}</div>` : '<p>Nenhuma locação ainda.</p>';
};

export async function telaPainel() {
    const p = await ler('painel');
    $('#tela').innerHTML = `<h1>Como vai a loja</h1>
        <div class="numeros"><p><b>${reais(p.faturado)}</b>de locações e multas</p><p><b>${p.naRua}</b>filmes na rua</p>
            <p><b class="${p.atrasadas ? 'ruim' : ''}">${p.atrasadas}</b>${p.atrasadas === 1 ? 'atrasado' : 'atrasados'}</p><p><b>${p.fitas}</b>fitas no acervo</p></div>
        <div class="duas"><section><h2>Os mais alugados</h2>${barras(p.filmes.map(f => ({ nome: f.titulo, valor: f.vezes })), n => n === 1 ? '1 vez' : n + ' vezes')}</section>
        <section><h2>Faturamento por gênero</h2>${barras(p.generos.map(g => ({ nome: g.genero, valor: g.total })), reais)}</section></div>`;
}
