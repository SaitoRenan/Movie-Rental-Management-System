// A prateleira: cada filme é a lombada de uma fita, separada por gênero. É a tela que o visitante vê.
import { ler, criar, alterar, apagar } from './api.js';
import { $, esc, conta, seEntrou, opcoes, avisar, abrirFormulario, confirmar } from './util.js';

const GENEROS = ['Ação', 'Animação', 'Comédia', 'Drama', 'Ficção', 'Romance', 'Terror'];
const IDADES = [[0, 'Livre'], ...[10, 12, 14, 16, 18].map(n => [n, n + ' anos'])];
const simples = t => t.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase();   // "acao" acha "Ação"
const duracao = m => `${Math.floor(m / 60)}h${String(m % 60).padStart(2, '0')}`;

export async function telaFilmes() {
    const filmes = await ler('filmes');
    $('#tela').innerHTML = `
        <div class="cabeca"><h1>O que vai ser hoje?</h1>${seEntrou('<button id="novo">Novo filme</button>')}</div>
        <div class="filtros"><label>Procurar<input id="busca" type="search" placeholder="Título ou diretor"></label>
            <label>Mostrar<select id="mostrar"><option value="">Todos os filmes</option><option value="1">Só o que está na prateleira</option></select></label></div>
        <div id="lista"></div>`;
    const mostrar = () => {
        const busca = simples($('#busca').value), so = $('#mostrar').value;
        const achados = filmes.filter(f => simples(f.titulo + ' ' + f.diretor).includes(busca) && (!so || f.disponiveis > 0));
        $('#lista').innerHTML = GENEROS.filter(g => achados.some(f => f.genero === g)).map(g => `<section class="genero"><h2>${g}</h2><div class="prateleira">
            ${achados.filter(f => f.genero === g).map(f => `<button class="fita ${g} ${f.disponiveis ? '' : 'fora'}" data-id="${f.id}" title="${esc(f.titulo)}"><span>${esc(f.titulo)}</span><small>${f.disponiveis ? `${f.disponiveis}<br>${f.disponiveis === 1 ? 'sobra' : 'sobram'}` : 'na<br>rua'}</small></button>`).join('')}</div></section>`).join('')
            || '<div class="vazio"><p>Nenhum filme encontrado.</p></div>';
    };
    $('#busca').oninput = $('#mostrar').onchange = mostrar;
    $('#novo')?.addEventListener('click', () => editar());
    $('#lista').onclick = e => { const b = e.target.closest('.fita'); if (b) abrir(filmes.find(f => f.id == b.dataset.id)); };
    mostrar();
}

function abrir(f) {
    const janela = $('#janela');
    janela.innerHTML = `<form method="dialog"><h2>${esc(f.titulo)}</h2>
        <dl class="ficha"><dt>Diretor</dt><dd>${esc(f.diretor)}</dd><dt>Ano</dt><dd>${f.ano}</dd><dt>Duração</dt><dd>${duracao(f.duracaoMin)}</dd>
            <dt>Gênero</dt><dd>${f.genero}</dd><dt>Idade</dt><dd><span class="idade">${f.classificacao || 'Livre'}</span></dd><dt>Cópias</dt><dd>${f.disponiveis} de ${f.copias} na prateleira</dd></dl>
        <div class="acoes">${conta.usuario ? `<button type="button" data-fazer="alugar" ${f.disponiveis ? '' : 'disabled'}>Alugar</button><button type="button" class="claro" data-fazer="editar">Editar</button><button type="button" class="perigo" data-fazer="apagar">Apagar</button>` : ''}
            <button class="${conta.usuario ? 'claro' : ''}">Fechar</button></div></form>`;
    janela.onclick = e => {
        const fazer = e.target.dataset?.fazer;
        if (!fazer) return;
        janela.onclick = null;
        janela.close();
        ({ alugar, editar, apagar: tirar })[fazer](f);
    };
    janela.showModal();
}

const pronto = texto => { avisar(texto); return telaFilmes(); };
const tirar = f => confirmar(`Apagar ${f.titulo}?`, 'Só dá para apagar filme que nunca foi alugado.', 'Apagar', async () => { await apagar('filmes/' + f.id); pronto('Filme apagado.'); });

async function alugar(f) {
    const [clientes, atendentes] = await Promise.all([ler('clientes'), ler('atendentes')]).catch(erro => { avisar(erro.message); return []; });
    if (!clientes) return;
    const escolher = lista => opcoes([['', 'Escolha'], ...lista.map(x => [x.id, x.nome])]);
    abrirFormulario(`Alugar ${f.titulo}`, `
        <label>Cliente<select name="clienteId" required>${escolher(clientes)}</select></label>
        <label>Atendente<select name="atendenteId" required>${escolher(atendentes)}</select></label>
        <label>Prazo<select name="dias">${opcoes([1, 2, 3, 5, 7].map(n => [n, n === 1 ? '1 dia' : n + ' dias']), 3)}</select></label>
        <div class="conta"><b>R$ 25,00</b><span id="volta"></span><span>Multa de R$ 5,00 por dia de atraso, até R$ 100,00.</span></div>`, 'Alugar', async d => {
        await criar('locacoes', { filmeId: f.id, clienteId: +d.get('clienteId'), atendenteId: +d.get('atendenteId'), dias: +d.get('dias') });
        pronto('Filme alugado.');
    });
    const form = $('#janela form'), volta = () => {
        const dia = new Date();
        dia.setDate(dia.getDate() + +form.dias.value);
        $('#volta').textContent = 'Devolver até ' + dia.toLocaleDateString('pt-BR', { weekday: 'long', day: 'numeric', month: 'long' }) + '.';
    };
    form.oninput = volta;
    volta();
}

function editar(f) {
    abrirFormulario(f ? 'Editar filme' : 'Novo filme', `
        <label>Título<input name="titulo" required maxlength="80" value="${esc(f?.titulo)}"></label>
        <label>Diretor<input name="diretor" required maxlength="80" value="${esc(f?.diretor)}"></label>
        <div class="dupla"><label>Gênero<select name="genero">${opcoes(GENEROS.map(g => [g, g]), f?.genero)}</select></label><label>Ano<input name="ano" type="number" min="1888" max="2100" required value="${f?.ano ?? ''}"></label></div>
        <div class="dupla"><label>Duração (min)<input name="duracaoMin" type="number" min="1" max="900" required value="${f?.duracaoMin ?? ''}"></label><label>Idade<select name="classificacao">${opcoes(IDADES, f?.classificacao)}</select></label></div>
        <label>Cópias na loja<input name="copias" type="number" min="1" max="500" required value="${f?.copias ?? 1}"></label>`, 'Salvar', async d => {
        const x = Object.fromEntries(d);
        const dados = { ...x, ano: +x.ano, duracaoMin: +x.duracaoMin, classificacao: +x.classificacao, copias: +x.copias };
        if (f) await alterar('filmes/' + f.id, dados); else await criar('filmes', dados);
        pronto('Salvo.');
    });
}
