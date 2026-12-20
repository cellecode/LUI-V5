import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { AuthService } from '../../../core/auth/auth.service';
import { PerfilService } from '../../../core/data/perfil.service';
import { COR_MEDALHA, faixaTop } from '../../../core/data/pontuacao';
import { RankingService } from '../../../core/data/ranking.service';
import { ConfirmacaoService } from '../../../core/ui/confirmacao.service';
import { ToastService } from '../../../core/ui/toast.service';
import { Anexo } from '../../../shared/ui/anexo';
import { Avatar } from '../../../shared/ui/avatar';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../icones';
import { redimensionar } from '../../../shared/util/imagem';

const TAMANHO_MAX_BYTES = 5 * 1024 * 1024;

function senhasIguais(grupo: AbstractControl): ValidationErrors | null {
  const nova = grupo.get('novaSenha')?.value as string | undefined;
  const confirmar = grupo.get('confirmar')?.value as string | undefined;
  return nova && confirmar && nova !== confirmar ? { diferentes: true } : null;
}

@Component({
  selector: 'lui-perfil',
  imports: [
    ReactiveFormsModule,
    DecimalPipe,
    Anexo,
    Avatar,
    CabecalhoPagina,
    EstadoErro,
    Esqueleto,
    Icone,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './perfil.html',
})
export class PerfilTrafego {
  protected readonly auth = inject(AuthService);
  protected readonly perfil = inject(PerfilService);
  private readonly toast = inject(ToastService);
  private readonly confirmacao = inject(ConfirmacaoService);
  private readonly fb = inject(NonNullableFormBuilder);
  protected readonly ranking = inject(RankingService);
  protected readonly formSenha = this.fb.group(
    {
      senhaAtual: ['', Validators.required],
      novaSenha: ['', [Validators.required, Validators.minLength(6)]],
      confirmar: ['', Validators.required],
    },
    { validators: senhasIguais },
  );

  protected readonly salvandoSenha = signal(false);
  protected readonly enviandoFoto = signal(false);
  protected readonly mostrarSenhas = signal(false);
  /** Bloco "Alterar dados pessoais" começa recolhido. */
  protected readonly dadosAbertos = signal(false);

  /** Posição no ranking do mês do setor (não existe mais "nível"). */
  protected readonly posicao = computed(() => {
    const ranking = this.ranking.rankings().trafego;
    const eu = ranking?.itens.find((i) => i.eu);
    const faixa = faixaTop(eu?.posicao ?? null, eu?.pontos ?? 0);
    return {
      posicao: eu && eu.pontos > 0 ? eu.posicao : null,
      pontos: eu?.pontos ?? 0,
      total: ranking?.itens.filter((i) => i.pontos > 0).length ?? 0,
      faixa: faixa?.rotulo ?? null,
      cor: faixa?.medalha ? COR_MEDALHA[faixa.medalha] : 'var(--tm-neon)',
    };
  });

  constructor() {
    this.perfil.carregarEstatisticas();
    this.ranking.carregar('trafego');
  }

  protected async alterarSenha(): Promise<void> {
    if (this.formSenha.invalid) {
      this.formSenha.markAllAsTouched();
      return;
    }
    const { senhaAtual, novaSenha } = this.formSenha.getRawValue();
    this.salvandoSenha.set(true);
    try {
      await this.perfil.alterarSenha(senhaAtual, novaSenha);
      this.formSenha.reset();
    } catch {
      // toast exibido
    } finally {
      this.salvandoSenha.set(false);
    }
  }

  protected async escolherFoto(evento: Event): Promise<void> {
    const input = evento.target as HTMLInputElement;
    const arquivo = input.files?.[0];
    input.value = '';
    if (!arquivo) return;
    if (!arquivo.type.startsWith('image/')) {
      this.toast.erro('Escolha um arquivo de imagem (JPG, PNG ou WEBP).');
      return;
    }
    if (arquivo.size > TAMANHO_MAX_BYTES) {
      this.toast.erro('A imagem deve ter no máximo 5 MB.');
      return;
    }
    this.enviandoFoto.set(true);
    try {
      const foto = await redimensionar(arquivo);
      await this.perfil.atualizar({ foto }, 'Foto atualizada.');
    } catch (e) {
      if (e instanceof Error && (e.message === 'imagem' || e.message === 'canvas'))
        this.toast.erro('Não foi possível ler a imagem.');
    } finally {
      this.enviandoFoto.set(false);
    }
  }

  protected async removerFoto(): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Remover foto?',
      mensagem: 'Suas iniciais serão exibidas no lugar da foto.',
      confirmar: 'Remover',
      perigo: true,
    });
    if (!ok) return;
    this.enviandoFoto.set(true);
    await this.perfil.atualizar({ foto: null }, 'Foto removida.').catch(() => undefined);
    this.enviandoFoto.set(false);
  }

  protected async sair(): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Sair da conta?',
      mensagem: 'Você precisará informar matrícula e senha para entrar novamente.',
      confirmar: 'Sair',
      perigo: true,
    });
    if (ok) await this.auth.logout();
  }

  protected erroSenha(campo: 'senhaAtual' | 'novaSenha' | 'confirmar'): boolean {
    const c = this.formSenha.controls[campo];
    return c.invalid && c.touched;
  }
}
