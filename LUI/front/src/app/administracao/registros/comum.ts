/** Meses do ano no formato mm. */
export const MESES = Array.from({ length: 12 }, (_, i) => String(i + 1).padStart(2, '0'));

/** Converte "1.234,56" ou "1234.56" em número (vazio → null, inválido → NaN). */
export function lerNumero(valor: string): number | null {
  const t = valor.trim();
  if (!t) return null;
  const normal = t.includes(',') ? t.replace(/\./g, '').replace(',', '.') : t;
  const n = Number(normal);
  return Number.isFinite(n) ? n : NaN;
}
