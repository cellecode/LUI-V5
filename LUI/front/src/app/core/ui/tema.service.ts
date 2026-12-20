import { DOCUMENT } from '@angular/common';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router } from '@angular/router';
import { filter, map } from 'rxjs';

export type Tema = 'escuro' | 'claro';

/** Chave da escolha no localStorage. O script do index.html lê a mesma chave antes do Angular. */
export const CHAVE_TEMA = 'lui.tema';

/** Cor da barra do navegador no celular, uma por tema. */
const COR_BARRA: Record<Tema, string> = { escuro: '#020e07', claro: '#f6f6f0' };

/** Login e primeiro acesso mantêm o visual neon nos dois temas. */
const ROTAS_SEM_TEMA = ['/login', '/primeiro-acesso'];

/**
 * Tema claro/escuro do app. A escolha fica salva no navegador e vale para as três áreas
 * (administração, tráfego e motorista). As cores ficam em src/styles/tema.css; aqui só
 * se liga e desliga o atributo data-tema="claro" no <html>.
 */
@Injectable({ providedIn: 'root' })
export class TemaService {
  private readonly documento = inject(DOCUMENT);
  private readonly router = inject(Router);

  private readonly _tema = signal<Tema>(lerEscolha());
  readonly tema = this._tema.asReadonly();
  readonly claro = computed(() => this._tema() === 'claro');

  private readonly url = toSignal(
    this.router.events.pipe(
      filter((e): e is NavigationEnd => e instanceof NavigationEnd),
      map((e) => e.urlAfterRedirects),
    ),
    { initialValue: this.documento.location?.pathname ?? '/' },
  );

  /** Tema que está na tela agora (no login é sempre o escuro). */
  readonly temaNaTela = computed<Tema>(() =>
    ROTAS_SEM_TEMA.some((r) => this.url().startsWith(r)) ? 'escuro' : this._tema(),
  );

  constructor() {
    effect(() => this.aplicar(this.temaNaTela()));
  }

  alternar(): void {
    this.definir(this.claro() ? 'escuro' : 'claro');
  }

  definir(tema: Tema): void {
    const html = this.documento.documentElement;
    html.classList.add('trocando-tema');
    setTimeout(() => html.classList.remove('trocando-tema'), 300);
    this._tema.set(tema);
    try {
      localStorage.setItem(CHAVE_TEMA, tema);
    } catch {
      // Sem armazenamento (modo privado restrito): o tema vale só nesta visita.
    }
  }

  private aplicar(tema: Tema): void {
    const html = this.documento.documentElement;
    if (tema === 'claro') html.setAttribute('data-tema', 'claro');
    else html.removeAttribute('data-tema');
    this.documento
      .querySelector('meta[name="theme-color"]')
      ?.setAttribute('content', COR_BARRA[tema]);
    this.documento
      .querySelector('meta[name="color-scheme"]')
      ?.setAttribute('content', tema === 'claro' ? 'light' : 'dark');
  }
}

function lerEscolha(): Tema {
  try {
    return localStorage.getItem(CHAVE_TEMA) === 'claro' ? 'claro' : 'escuro';
  } catch {
    return 'escuro';
  }
}
