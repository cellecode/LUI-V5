import {
  ChangeDetectionStrategy,
  Component,
  DOCUMENT,
  ElementRef,
  computed,
  effect,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import {
  LucideBellRing,
  LucideCircleDollarSign,
  LucideLogOut,
  LucideMenu,
  LucideX,
} from '@lucide/angular';
import { filter, map } from 'rxjs';
import { AuthService } from '../core/auth/auth.service';
import { AdministracaoService } from './administracao.service';
import { ITENS_MENU, PaginaAdmin } from './dados-admin';
import { IconeMenu } from './ui/icone';
import { LuiBadge, LuiButton } from './ui/ui';

/** Casca da área de administração: barra superior, menu lateral e menu mobile. */
@Component({
  selector: 'lui-shell-admin',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    IconeMenu,
    LuiBadge,
    LuiButton,
    LucideBellRing,
    LucideCircleDollarSign,
    LucideLogOut,
    LucideMenu,
    LucideX,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './shell-administracao.html',
  host: { style: 'display: block' },
})
export class ShellAdministracao {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  protected readonly admin = inject(AdministracaoService);

  protected readonly itens = ITENS_MENU;
  protected readonly sidebarAberta = signal(true);

  private readonly url = toSignal(
    this.router.events.pipe(
      filter((e): e is NavigationEnd => e instanceof NavigationEnd),
      map((e) => e.urlAfterRedirects.split(/[?#]/)[0]),
    ),
    { initialValue: this.router.url.split(/[?#]/)[0] },
  );

  /** Página atual: define o ícone da marca na barra superior. */
  protected readonly paginaAtual = computed<PaginaAdmin>(
    () => ITENS_MENU.find((item) => item.rota === this.url())?.id ?? 'home',
  );

  // ─── Menu hambúrguer (celular) ───
  protected readonly menuMobileAberto = signal(false);
  private readonly botaoMenuMobile = viewChild<ElementRef<HTMLButtonElement>>('botaoMenuMobile');
  private readonly botaoFecharMenu = viewChild<ElementRef<HTMLButtonElement>>('botaoFecharMenu');

  constructor() {
    const documento = inject(DOCUMENT);
    // Fecha a gaveta ao trocar de página.
    effect(() => {
      this.url();
      this.menuMobileAberto.set(false);
    });
    // Trava a rolagem da página por trás e põe o foco no botão de fechar.
    effect(() => {
      const aberto = this.menuMobileAberto();
      documento.body.style.overflow = aberto ? 'hidden' : '';
      if (aberto) setTimeout(() => this.botaoFecharMenu()?.nativeElement.focus());
    });
  }

  protected abrirMenuMobile(): void {
    this.menuMobileAberto.set(true);
  }

  protected fecharMenuMobile(): void {
    if (!this.menuMobileAberto()) return;
    this.menuMobileAberto.set(false);
    // Devolve o foco ao botão que abriu o menu.
    setTimeout(() => this.botaoMenuMobile()?.nativeElement.focus());
  }

  protected alternarMenu(): void {
    this.sidebarAberta.update((aberta) => !aberta);
  }

  protected sair(): void {
    void this.auth.logout();
  }
}
