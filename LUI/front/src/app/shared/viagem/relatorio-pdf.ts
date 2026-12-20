import { formatarCnpj } from '../../core/data/empresa.service';
import { DadosEmpresa, RespostaChecklist, Viagem } from '../../core/models';
import { inconformidadesDaViagem } from './inconformidades';
import { ehAnexoPdf } from './anexos';
import { duracaoViagem } from './relatorio';

/**
 * Relatório da viagem em PDF, sem bibliotecas: monta uma página A4 num iframe oculto
 * e abre a impressão do navegador, que oferece "Salvar como PDF". O nome sugerido do
 * arquivo vem do título da página.
 */

export const esc = (t: unknown) =>
  String(t ?? '').replace(
    /[&<>"']/g,
    (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]!,
  );

export const dataHora = (iso: string) =>
  new Date(iso).toLocaleString('pt-BR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });

const RESPOSTA: Record<RespostaChecklist, { rotulo: string; cor: string }> = {
  conforme: { rotulo: 'Conforme', cor: '#047857' },
  'nao-conforme': { rotulo: 'Não conforme', cor: '#dc2626' },
  'nao-se-aplica': { rotulo: 'Não se aplica', cor: '#64748b' },
};

export const CSS = `
  @page { size: A4; margin: 14mm 12mm; }
  * { box-sizing: border-box; }
  body { margin: 0; font-family: 'Nunito', Arial, Helvetica, sans-serif; color: #0f172a; font-size: 11px;
    -webkit-print-color-adjust: exact; print-color-adjust: exact; }
  header { display: flex; justify-content: space-between; align-items: flex-start;
    border-bottom: 3px solid #00c853; padding-bottom: 10px; margin-bottom: 12px; }
  .empresa { display: flex; align-items: center; gap: 10px; margin-bottom: 6px; }
  .logo { max-height: 48px; max-width: 120px; object-fit: contain; }
  .empresa-nome { font-size: 14px; font-weight: 900; margin: 0; color: #047857; }
  .empresa .sub { margin: 0; font-size: 9px; }
  .marca { font-size: 20px; font-weight: 900; letter-spacing: .2em; color: #047857; margin: 0; }
  h1 { font-size: 16px; margin: 2px 0 0; }
  .sub { color: #64748b; margin: 2px 0 0; font-weight: 600; }
  .placa { font-size: 16px; font-weight: 900; text-align: right; margin: 0; }
  dl { display: grid; grid-template-columns: repeat(4, 1fr); gap: 8px 12px; margin: 0 0 12px;
    background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 10px; }
  dt { font-size: 9px; font-weight: 900; text-transform: uppercase; letter-spacing: .08em; color: #64748b; }
  dd { margin: 1px 0 0; font-weight: 700; }
  h2 { font-size: 10px; font-weight: 900; text-transform: uppercase; letter-spacing: .12em; color: #047857;
    border-bottom: 1px solid #e2e8f0; padding-bottom: 4px; margin: 16px 0 6px; break-after: avoid; }
  .totais span { display: inline-block; margin-right: 10px; font-weight: 800; }
  table { width: 100%; border-collapse: collapse; margin-bottom: 4px; }
  thead { display: table-header-group; }
  th { text-align: left; font-size: 9px; text-transform: uppercase; letter-spacing: .06em; color: #64748b;
    border-bottom: 1px solid #cbd5e1; padding: 4px 6px; }
  td { border-bottom: 1px solid #f1f5f9; padding: 4px 6px; vertical-align: top; }
  tr { break-inside: avoid; }
  tr.nc td { background: #fef2f2; }
  .num { color: #94a3b8; width: 36px; }
  .resp { font-weight: 800; white-space: nowrap; width: 90px; }
  .grupos { display: grid; grid-template-columns: 1fr 1fr; gap: 10px; }
  .grupo { border: 1px solid #e2e8f0; background: #f8fafc; border-radius: 8px; padding: 10px; break-inside: avoid; }
  .grupo.alerta { border-color: #fecaca; background: #fef2f2; }
  .grupo h3 { font-size: 12px; margin: 0 0 6px; }
  .grupo ul { margin: 0; padding-left: 16px; }
  .grupo li { margin-bottom: 3px; }
  .grupo li b { color: #991b1b; }
  .muted { color: #64748b; }
  .explic { margin-top: 8px; background: #fff; border-left: 3px solid #cbd5e1; padding: 6px 8px; }
  .explic p { margin: 2px 0 0; white-space: pre-line; }
  .rot { font-size: 9px; font-weight: 900; text-transform: uppercase; letter-spacing: .08em; color: #64748b; }
  .fotos { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }
  .fotos .pdf { margin: 0; padding: 16px 8px; background: #f1f5f9; font-size: 11px; word-break: break-all; }
  figure { margin: 0; border: 1px solid #e2e8f0; border-radius: 6px; overflow: hidden; break-inside: avoid; }
  figure img { width: 100%; aspect-ratio: 4 / 3; object-fit: cover; display: block; }
  figcaption { padding: 4px 6px; font-size: 9px; }
  footer { margin-top: 18px; border-top: 1px solid #e2e8f0; padding-top: 6px; color: #64748b; font-size: 9px; }
`;

/** Cabeçalho do documento: logo, nome, CNPJ e contato da empresa (ou a marca LUI). */
export function blocoEmpresa(e: DadosEmpresa | null): string {
  if (!e?.nome) return `<p class="marca">LUI</p>`;
  const contato = [e.endereco, [e.telefone, e.email].filter(Boolean).join(' · ')].filter(Boolean);
  return `<div class="empresa">
    ${e.logo ? `<img class="logo" src="${esc(e.logo)}" alt="Logo ${esc(e.nome)}">` : ''}
    <div><p class="empresa-nome">${esc(e.nome)}</p>
      ${e.cnpj ? `<p class="sub">CNPJ ${formatarCnpj(e.cnpj)}</p>` : ''}
      ${contato.map((c) => `<p class="sub">${esc(c)}</p>`).join('')}</div>
  </div>`;
}

function montarHtml(v: Viagem, titulo: string, empresa: DadosEmpresa | null): string {
  const itens = v.checklist.flatMap((s) => s.itens);
  const contar = (r: RespostaChecklist) => itens.filter((i) => i.resposta === r).length;
  const abs = (url: string) => new URL(url, document.baseURI).href;

  const secoes = v.checklist
    .map(
      (secao, s) => `
      <h2>${s + 1}. ${esc(secao.titulo)}</h2>
      <table>
        <thead><tr><th>#</th><th>Item</th><th>Resposta</th><th>Observação</th></tr></thead>
        <tbody>${secao.itens
          .map((item, i) => {
            const r = RESPOSTA[item.resposta];
            return `<tr class="${item.resposta === 'nao-conforme' ? 'nc' : ''}">
              <td class="num">${s + 1}.${i + 1}</td>
              <td>${esc(item.pergunta)}</td>
              <td class="resp" style="color:${r.cor}">${r.rotulo}</td>
              <td>${esc(item.observacao)}</td>
            </tr>`;
          })
          .join('')}</tbody>
      </table>`,
    )
    .join('');

  const grupos = inconformidadesDaViagem(v)
    .map((g) => {
      const lista = g.itens.length
        ? `<ul>${g.itens
            .map(
              (it) =>
                `<li><b>${it.numero} ${esc(it.pergunta)}</b> <span class="muted">· ${esc(it.secao)}</span>` +
                (it.observacao ? `<br><span>${esc(it.observacao)}</span>` : '') +
                `</li>`,
            )
            .join('')}</ul>`
        : `<p class="muted">Nenhuma inconformidade registrada.</p>`;
      const explic =
        g.explicacao || g.tipos.length
          ? `<div class="explic"><span class="rot">${esc(g.rotuloExplicacao)}</span>` +
            (g.tipos.length ? `<p><b>Tipo de defeito:</b> ${esc(g.tipos.join(', '))}</p>` : '') +
            (g.explicacao ? `<p>${esc(g.explicacao)}</p>` : '') +
            `</div>`
          : g.itens.length
            ? `<p class="muted"><i>O motorista não escreveu explicação.</i></p>`
            : '';
      return `<div class="grupo ${g.itens.length ? 'alerta' : ''}">
        <h3>${esc(g.titulo)} (${g.itens.length})</h3>${lista}${explic}</div>`;
    })
    .join('');

  const fotos = v.fotos.length
    ? `<div class="fotos">${v.fotos
        .map(
          (f) => `<figure>${
            ehAnexoPdf(f.url)
              ? `<p class="pdf">Comprovante em PDF${
                  f.url.startsWith('data:')
                    ? ' (anexado no app)'
                    : `:<br><a href="${esc(f.url)}">${esc(f.url)}</a>`
                }</p>`
              : `<img src="${esc(abs(f.url))}" alt="${esc(f.legenda)}">`
          }
            <figcaption><b>${esc(f.legenda)}</b><br>${dataHora(f.enviadaEm)}</figcaption></figure>`,
        )
        .join('')}</div>`
    : `<p class="muted">Nenhuma foto anexada a esta viagem.</p>`;

  return `<!DOCTYPE html><html lang="pt-BR"><head><meta charset="utf-8">
    <title>${esc(titulo)}</title><style>${CSS}</style></head><body>
    <header>
      <div>${blocoEmpresa(empresa)}<h1>Relatório de viagem</h1>
        <p class="sub">Checklist, inconformidades e fotos enviadas pelo motorista</p></div>
      <div><p class="placa">${esc(v.placa)}</p><p class="sub">${dataHora(v.inicio).slice(0, 10)}</p></div>
    </header>
    <dl>
      <div><dt>Motorista</dt><dd>${esc(v.motorista)}</dd></div>
      <div><dt>Veículo</dt><dd>${esc(v.placa)} · ${esc(v.tipoVeiculo)}</dd></div>
      <div><dt>Rota</dt><dd>${esc(v.rota)}</dd></div>
      <div><dt>Equipe da coleta</dt><dd>${esc(v.agentes?.length ? v.agentes.join(', ') : 'Não informada pelo motorista')}</dd></div>
      <div><dt>Local de encerramento</dt><dd>${esc(v.local)}</dd></div>
      <div><dt>Início</dt><dd>${dataHora(v.inicio)}</dd></div>
      <div><dt>Fim</dt><dd>${dataHora(v.fim)}</dd></div>
      <div><dt>Duração</dt><dd>${duracaoViagem(v)}</dd></div>
      <div><dt>Checklist enviado</dt><dd>${dataHora(v.checklistEnviadoEm)}</dd></div>
      <div><dt>Distância</dt><dd>${v.distanciaKm} km</dd></div>
      <div><dt>Peso coletado</dt><dd>${(v.pesoColetadoKg / 1000).toLocaleString('pt-BR', { maximumFractionDigits: 2 })} t</dd></div>
    </dl>
    <h2>Observações da viagem</h2>
    <p>${esc(v.observacoes) || '<span class="muted">Nenhuma observação registrada.</span>'}</p>
    <h2>Resumo do checklist</h2>
    <p class="totais">
      <span style="color:#047857">${contar('conforme')} conforme(s)</span>
      <span style="color:#dc2626">${contar('nao-conforme')} não conforme(s)</span>
      <span style="color:#64748b">${contar('nao-se-aplica')} não se aplica</span>
      <span class="muted">${itens.length} itens verificados</span>
    </p>
    ${secoes || '<p class="muted">O motorista não enviou o checklist desta viagem.</p>'}
    <h2>Inconformidades</h2>
    <div class="grupos">${grupos}</div>
    <h2>Fotos anexadas (${v.fotos.length})</h2>
    ${fotos}
    <footer>Checklist respondido por ${esc(v.motorista)} pelo app LUI em ${dataHora(v.checklistEnviadoEm)}.
      Relatório gerado em ${dataHora(new Date().toISOString())}${
        empresa?.nome
          ? ` · ${esc(empresa.nome)}${empresa.cnpj ? ` · CNPJ ${formatarCnpj(empresa.cnpj)}` : ''}`
          : ''
      }.</footer>
  </body></html>`;
}

/** Abre a impressão do relatório; o usuário escolhe "Salvar como PDF". */
export function baixarRelatorioPdf(v: Viagem, empresa: DadosEmpresa | null = null): Promise<void> {
  const titulo = `relatorio-viagem-${v.placa}-${v.inicio.slice(0, 10)}`;
  return imprimirDocumento(montarHtml(v, titulo, empresa), titulo);
}

/**
 * Imprime um documento HTML completo num iframe fora da tela. O título vira o nome
 * sugerido do arquivo ao escolher "Salvar como PDF".
 */
export function imprimirDocumento(html: string, titulo: string): Promise<void> {
  return new Promise((resolve, reject) => {
    const iframe = document.createElement('iframe');
    iframe.setAttribute('aria-hidden', 'true');
    // Fora da tela (e não "hidden"/tamanho zero, que alguns navegadores imprimem em branco).
    iframe.style.cssText =
      'position:fixed;left:-10000px;top:0;width:210mm;height:297mm;border:0;pointer-events:none';
    const tituloOriginal = document.title;
    let limpo = false;
    const limpar = () => {
      if (limpo) return;
      limpo = true;
      document.title = tituloOriginal;
      iframe.remove();
    };
    iframe.onload = () => {
      const janela = iframe.contentWindow;
      if (!janela) {
        limpar();
        reject(new Error('impressao'));
        return;
      }
      // Alguns navegadores usam o título da página principal como nome do arquivo.
      document.title = titulo;
      janela.addEventListener('afterprint', () => setTimeout(limpar, 100), { once: true });
      // Garantia caso o navegador não dispare "afterprint".
      setTimeout(limpar, 60_000);
      janela.focus();
      janela.print();
      resolve();
    };
    iframe.srcdoc = html;
    document.body.appendChild(iframe);
  });
}
