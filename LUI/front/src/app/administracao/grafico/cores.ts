/**
 * O Chart.js desenha num <canvas>, que não entende `var(--tm-...)`. Estas funções trocam as
 * variáveis do tema (src/styles/tema.css) pela cor calculada no momento do desenho.
 */

/** Cor final de um valor CSS (ex.: `var(--tm-neon)` ou `color-mix(...)`). */
export function corDoTema(elemento: HTMLElement, valor: string): string {
  if (!valor.includes('var(') && !valor.includes('color-mix(')) return valor;
  const { color, transition } = elemento.style;
  // Sem transição: durante a troca de tema o navegador devolveria a cor no meio do caminho.
  elemento.style.setProperty('transition', 'none', 'important');
  elemento.style.color = valor;
  const cor = getComputedStyle(elemento).color;
  elemento.style.color = color;
  elemento.style.transition = transition;
  return cor || valor;
}

/** Copia a configuração do gráfico resolvendo as cores; funções e plugins ficam como estão. */
export function resolverCores<T>(elemento: HTMLElement, valor: T): T {
  if (typeof valor === 'string') return corDoTema(elemento, valor) as T;
  if (Array.isArray(valor)) return valor.map((v) => resolverCores(elemento, v)) as T;
  if (valor && typeof valor === 'object' && Object.getPrototypeOf(valor) === Object.prototype) {
    const copia: Record<string, unknown> = {};
    for (const [chave, v] of Object.entries(valor)) copia[chave] = resolverCores(elemento, v);
    return copia as T;
  }
  return valor;
}
