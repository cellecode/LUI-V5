import { SecaoChecklist, Viagem } from '../../core/models';

export interface ItemInconforme {
  numero: string;
  secao: string;
  pergunta: string;
  observacao: string;
}

export interface GrupoInconformidades {
  titulo: string;
  rotuloExplicacao: string;
  itens: ItemInconforme[];
  /** Texto escrito pelo motorista que explica as inconformidades desse trecho. */
  explicacao: string;
  /** Tipos de defeito marcados no requerimento de manutenção (só na volta). */
  tipos: string[];
}

/** Seções sem a marcação de etapa (viagens antigas) são deduzidas pelo título. */
function etapaDaSecao(s: SecaoChecklist): 'ida' | 'volta' {
  if (s.etapa) return s.etapa;
  return s.titulo.startsWith('Retorno') || s.titulo === 'Encerramento da viagem' ? 'volta' : 'ida';
}

/**
 * Itens "Não conforme" separados em ida (checklist de saída) e volta (checklist de
 * retorno), com a explicação do motorista. Usado no documento da tela e no PDF.
 */
export function inconformidadesDaViagem(v: Viagem): GrupoInconformidades[] {
  const ida: GrupoInconformidades = {
    titulo: 'Inconformidades na ida',
    rotuloExplicacao: 'Observação do motorista na saída',
    itens: [],
    explicacao: (v.observacoesChecklist ?? []).map((o) => o.texto).join('\n'),
    tipos: [],
  };
  const volta: GrupoInconformidades = {
    titulo: 'Inconformidades na volta',
    rotuloExplicacao: 'Requerimento de manutenção',
    itens: [],
    explicacao: v.requerimentoManutencao?.descricao ?? '',
    tipos: v.requerimentoManutencao?.tipos ?? [],
  };
  v.checklist.forEach((secao, s) => {
    const destino = etapaDaSecao(secao) === 'ida' ? ida : volta;
    secao.itens.forEach((item, i) => {
      if (item.resposta !== 'nao-conforme') return;
      destino.itens.push({
        numero: `${s + 1}.${i + 1}`,
        secao: secao.titulo.replace(/^(Saída|Retorno) · /, ''),
        pergunta: item.pergunta,
        observacao: item.observacao,
      });
    });
  });
  return [ida, volta];
}
