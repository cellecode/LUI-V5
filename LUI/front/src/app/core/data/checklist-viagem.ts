/**
 * Catálogo único do checklist de viagem. É a mesma lista que o tráfego vê no
 * documento do "Histórico de viagens"; o app do motorista e o serviço de jornada usam
 * este arquivo. Os ids (`id`) são enviados à API em `FimJornada.checklistEntrada/Retorno`:
 * a API ASP.NET Core deve ter o mesmo catálogo para montar `Viagem.checklist`.
 */
export interface PerguntaChecklist {
  id: string;
  pergunta: string;
  icone: string;
}

export interface SecaoChecklistViagem {
  titulo: string;
  /** Em qual checklist do app a seção aparece (saída, retorno ou os dois). */
  etapa: 'entrada' | 'retorno' | 'ambas';
  itens: PerguntaChecklist[];
}

export const SECOES_CHECKLIST: SecaoChecklistViagem[] = [
  {
    titulo: 'Documentação e segurança',
    etapa: 'ambas',
    itens: [
      { id: 'crlv', pergunta: 'CRLV do veículo a bordo', icone: '📄' },
      { id: 'extintor', pergunta: 'Extintor de incêndio dentro da validade', icone: '🧯' },
      { id: 'triangulo', pergunta: 'Triângulo de sinalização', icone: '⚠️' },
      { id: 'cinto', pergunta: 'Cintos de segurança funcionando', icone: '🔗' },
    ],
  },
  {
    titulo: 'Pneus e rodas',
    etapa: 'ambas',
    itens: [
      { id: 'calibragem', pergunta: 'Calibragem dos pneus', icone: '⚫' },
      { id: 'banda-rodagem', pergunta: 'Estado da banda de rodagem', icone: '🛞' },
      { id: 'estepe', pergunta: 'Estepe em condições de uso', icone: '🛞' },
      { id: 'porcas-rodas', pergunta: 'Porcas e parafusos das rodas', icone: '🔩' },
    ],
  },
  {
    titulo: 'Iluminação e sinalização',
    etapa: 'ambas',
    itens: [
      { id: 'farois', pergunta: 'Faróis', icone: '💡' },
      { id: 'lanternas', pergunta: 'Lanternas e luz de freio', icone: '🔴' },
      { id: 'setas', pergunta: 'Setas', icone: '↔️' },
      { id: 'giroflex', pergunta: 'Giroflex e alarme sonoro de ré', icone: '🚨' },
    ],
  },
  {
    titulo: 'Mecânica',
    etapa: 'ambas',
    itens: [
      { id: 'oleo', pergunta: 'Nível do óleo do motor', icone: '🛢️' },
      { id: 'radiador', pergunta: 'Nível da água do radiador', icone: '💧' },
      { id: 'freios', pergunta: 'Freios', icone: '🛑' },
      { id: 'vazamentos', pergunta: 'Vazamentos aparentes', icone: '💦' },
    ],
  },
  {
    titulo: 'Equipamento de coleta',
    etapa: 'ambas',
    itens: [
      { id: 'compactador', pergunta: 'Compactador / caçamba operando', icone: '🚛' },
      { id: 'parada-emergencia', pergunta: 'Botões de parada de emergência', icone: '⏹️' },
      { id: 'estribos', pergunta: 'Estribos e alças traseiras', icone: '🪜' },
    ],
  },
  {
    titulo: 'Encerramento da viagem',
    etapa: 'retorno',
    itens: [
      { id: 'hodometro', pergunta: 'Hodômetro de chegada registrado', icone: '📟' },
      { id: 'limpeza', pergunta: 'Veículo entregue limpo', icone: '🧽' },
    ],
  },
];

export const secoesDaEtapa = (etapa: 'entrada' | 'retorno') =>
  SECOES_CHECKLIST.filter((s) => s.etapa === etapa || s.etapa === 'ambas');

export const itensDaEtapa = (etapa: 'entrada' | 'retorno') =>
  secoesDaEtapa(etapa).flatMap((s) => s.itens);

const POR_ID = new Map(SECOES_CHECKLIST.flatMap((s) => s.itens).map((i) => [i.id, i]));

export const perguntaChecklist = (id: string): PerguntaChecklist | undefined => POR_ID.get(id);

/** Itens cujo defeito torna a manutenção grave. */
export const ITENS_CRITICOS = new Set(['freios', 'calibragem', 'banda-rodagem', 'porcas-rodas']);
