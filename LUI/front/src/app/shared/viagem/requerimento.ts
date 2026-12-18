import { formatarCnpj } from '../../core/data/empresa.service';
import { DadosEmpresa, Viagem } from '../../core/models';
import { inconformidadesDaViagem } from './inconformidades';
import { CSS, blocoEmpresa, dataHora, esc, imprimirDocumento } from './relatorio-pdf';

/** Item marcado como defeito pelo motorista no checklist. */
export interface ItemDefeito {
  numero: string;
  etapa: 'Saída' | 'Retorno';
  secao: string;
  pergunta: string;
  observacao: string;
}

/**
 * Requerimento de manutenção montado a partir da viagem: o que o motorista informou,
 * sem nenhuma classificação de gravidade (isso fica com a manutenção).
 */
export interface Requerimento {
  viagem: Viagem;
  tipos: string[];
  descricao: string;
  observacaoSaida: string;
  itens: ItemDefeito[];
}

export function requerimentoDaViagem(v: Viagem): Requerimento {
  const [ida, volta] = inconformidadesDaViagem(v);
  return {
    viagem: v,
    tipos: v.requerimentoManutencao?.tipos ?? [],
    descricao: v.requerimentoManutencao?.descricao ?? '',
    observacaoSaida: ida.explicacao,
    itens: [
      ...ida.itens.map((i) => ({ ...i, etapa: 'Saída' as const })),
      ...volta.itens.map((i) => ({ ...i, etapa: 'Retorno' as const })),
    ],
  };
}

/** Número curto e estável para identificar o documento (a partir do id da viagem). */
export function numeroRequerimento(v: Viagem): string {
  const ano = v.fim.slice(0, 4);
  const codigo = v.id.replace(/^v-/, '').replace(/-/g, '').slice(0, 6).toUpperCase();
  return `RM-${ano}-${codigo}`;
}

export function nomeArquivoRequerimento(v: Viagem): string {
  return `requerimento-manutencao-${v.placa}-${v.fim.slice(0, 10)}`;
}

const CSS_REQUERIMENTO = `
  .tipos span { display: inline-block; border: 1px solid #fecaca; background: #fef2f2; color: #991b1b;
    border-radius: 999px; padding: 2px 8px; margin: 0 4px 4px 0; font-weight: 800; }
  .texto { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 8px 10px;
    white-space: pre-line; }
  .assinaturas { display: grid; grid-template-columns: 1fr 1fr; gap: 28px; margin-top: 42px; }
  .assinaturas div { border-top: 1px solid #94a3b8; padding-top: 4px; text-align: center; color: #64748b;
    font-size: 9px; font-weight: 800; text-transform: uppercase; letter-spacing: .08em; }
`;

function montarHtml(r: Requerimento, titulo: string, empresa: DadosEmpresa | null): string {
  const v = r.viagem;
  const tipos = r.tipos.length
    ? `<p class="tipos">${r.tipos.map((t) => `<span>${esc(t)}</span>`).join('')}</p>`
    : `<p class="muted">O motorista não marcou tipos de defeito.</p>`;
  const itens = r.itens.length
    ? `<table>
        <thead><tr><th>#</th><th>Etapa</th><th>Item</th><th>Observação</th></tr></thead>
        <tbody>${r.itens
          .map(
            (i) => `<tr class="nc">
              <td class="num">${esc(i.numero)}</td>
              <td class="resp">${esc(i.etapa)}</td>
              <td><b>${esc(i.pergunta)}</b><br><span class="muted">${esc(i.secao)}</span></td>
              <td>${esc(i.observacao)}</td>
            </tr>`,
          )
          .join('')}</tbody>
      </table>`
    : `<p class="muted">Nenhum item do checklist foi marcado como defeito.</p>`;

  return `<!DOCTYPE html><html lang="pt-BR"><head><meta charset="utf-8">
    <title>${esc(titulo)}</title><style>${CSS}${CSS_REQUERIMENTO}</style></head><body>
    <header>
      <div>${blocoEmpresa(empresa)}<h1>Requerimento de manutenção</h1>
        <p class="sub">${esc(numeroRequerimento(v))} · enviado pelo motorista ao fim da jornada</p></div>
      <div><p class="placa">${esc(v.placa)}</p><p class="sub">${dataHora(v.fim).slice(0, 10)}</p></div>
    </header>
    <dl>
      <div><dt>Motorista</dt><dd>${esc(v.motorista)}</dd></div>
      <div><dt>Matrícula</dt><dd>${esc(v.matriculaMotorista || '—')}</dd></div>
      <div><dt>Veículo</dt><dd>${esc(v.placa)} · ${esc(v.tipoVeiculo)}</dd></div>
      <div><dt>Rota</dt><dd>${esc(v.rota)}</dd></div>
      <div><dt>Início da jornada</dt><dd>${dataHora(v.inicio)}</dd></div>
      <div><dt>Fim da jornada</dt><dd>${dataHora(v.fim)}</dd></div>
      <div><dt>Enviado em</dt><dd>${dataHora(v.checklistEnviadoEm)}</dd></div>
      <div><dt>Itens com defeito</dt><dd>${r.itens.length}</dd></div>
    </dl>
    <h2>Tipos de defeito informados</h2>
    ${tipos}
    <h2>Descrição do motorista</h2>
    ${r.descricao ? `<p class="texto">${esc(r.descricao)}</p>` : '<p class="muted">O motorista não escreveu descrição.</p>'}
    <h2>Itens com defeito no checklist (${r.itens.length})</h2>
    ${itens}
    ${r.observacaoSaida ? `<h2>Observação do motorista na saída</h2><p class="texto">${esc(r.observacaoSaida)}</p>` : ''}
    <div class="assinaturas"><div>Agente de tráfego</div><div>Responsável pela manutenção</div></div>
    <footer>Requerimento enviado por ${esc(v.motorista)} pelo app LUI em ${dataHora(v.checklistEnviadoEm)}.
      Documento gerado em ${dataHora(new Date().toISOString())}${
        empresa?.nome
          ? ` · ${esc(empresa.nome)}${empresa.cnpj ? ` · CNPJ ${formatarCnpj(empresa.cnpj)}` : ''}`
          : ''
      }.</footer>
  </body></html>`;
}

/** Abre a impressão do requerimento; o usuário escolhe "Salvar como PDF". */
export function baixarRequerimentoPdf(
  v: Viagem,
  empresa: DadosEmpresa | null = null,
): Promise<void> {
  const titulo = nomeArquivoRequerimento(v);
  return imprimirDocumento(montarHtml(requerimentoDaViagem(v), titulo, empresa), titulo);
}
