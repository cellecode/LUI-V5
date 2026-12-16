/** Regras puras da escala do motorista (a API deve aplicar as mesmas ao receber a equipe). */

/** Máximo de agentes por equipe e de caracteres por nome. */
export const MAX_AGENTES = 10;
export const MAX_NOME_AGENTE = 60;

const normalizar = (nome: string) =>
  nome
    .normalize('NFD')
    .replace(/[̀-ͯ]/g, '')
    .toLowerCase()
    .replace(/[^a-z0-9 ]/g, ' ')
    .split(/\s+/)
    .filter(Boolean);

/**
 * O condutor escrito na escala é o motorista? Compara sem acento/caixa e aceita nome
 * abreviado: todas as palavras do nome mais curto precisam estar no mais longo
 * ("Fulano Silva" ↔ "FULANO DA SILVA").
 */
export function mesmoCondutor(condutor: string, nome: string): boolean {
  const a = normalizar(condutor);
  const b = normalizar(nome);
  if (!a.length || !b.length) return false;
  const [curto, longo] = a.length <= b.length ? [a, b] : [b, a];
  return curto.every((p) => longo.includes(p));
}

/** Nomes de agentes limpos: sem vazios, sem repetidos, dentro dos limites. */
export function limparAgentes(valor: unknown): string[] {
  if (!Array.isArray(valor)) return [];
  const vistos = new Set<string>();
  const nomes: string[] = [];
  for (const v of valor) {
    if (typeof v !== 'string') continue;
    const nome = v.trim().replace(/\s+/g, ' ').slice(0, MAX_NOME_AGENTE);
    const chave = normalizar(nome).join(' ');
    if (!nome || vistos.has(chave)) continue;
    vistos.add(chave);
    nomes.push(nome);
  }
  return nomes.slice(0, MAX_AGENTES);
}
