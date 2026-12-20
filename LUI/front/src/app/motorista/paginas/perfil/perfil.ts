import { Component, ElementRef, ViewChild, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { JornadaService } from '../../../core/data/jornada.service';
import { PerfilService } from '../../../core/data/perfil.service';
import { COR_MEDALHA, faixaTop } from '../../../core/data/pontuacao';
import { RankingService } from '../../../core/data/ranking.service';
import { ToastService } from '../../../core/ui/toast.service';
import { Anexo } from '../../../shared/ui/anexo';
import { redimensionar } from '../../../shared/util/imagem';
import { Icone } from '../../../icones';
import { signal } from '@angular/core';
import { BotaoTema } from '../../../shared/ui/botao-tema';

interface Badge {
  id: string;
  icon: string;
  cor: string;
  label: string;
  desc: string;
}

interface Jornada {
  id: string;
  data: string;
  rota: string;
  placa: string;
  xpGanho: number;
}

function senhasIguais(grupo: AbstractControl): ValidationErrors | null {
  const nova = grupo.get('novaSenha')?.value as string | undefined;
  const confirmar = grupo.get('confirmar')?.value as string | undefined;
  return nova && confirmar && nova !== confirmar ? { diferentes: true } : null;
}

const MESES = ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez'];

@Component({
  selector: 'lui-perfil',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Icone, Anexo, BotaoTema],
  templateUrl: './perfil.html',
  styleUrl: './perfil.scss',
})
export class PerfilMotorista {
  @ViewChild('fileInput') fileInput?: ElementRef<HTMLInputElement>;

  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  private readonly perfil = inject(PerfilService);
  private readonly jornada = inject(JornadaService);
  private readonly toast = inject(ToastService);
  private readonly ranking = inject(RankingService);

  private readonly fb = inject(NonNullableFormBuilder);

  editandoFoto = signal(false);

  // ─── Alterar dados pessoais (mesmas regras do perfil do tráfego) ───
  /** Bloco "Alterar dados pessoais" começa recolhido. */
  readonly dadosAbertos = signal(false);
  readonly mostrarSenhas = signal(false);
  readonly salvandoSenha = signal(false);

  readonly formSenha = this.fb.group(
    {
      senhaAtual: ['', Validators.required],
      novaSenha: ['', [Validators.required, Validators.minLength(6)]],
      confirmar: ['', Validators.required],
    },
    { validators: senhasIguais },
  );

  readonly foto = computed(() => this.auth.usuario()?.foto ?? null);
  readonly iniciais = computed(() =>
    (this.auth.usuario()?.nome ?? '')
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((p) => p[0])
      .join('')
      .toUpperCase(),
  );

  /** Mesma estrutura do app original, agora com os dados reais do usuário. */
  get dados() {
    const u = this.auth.usuario();
    return {
      nome: u?.nome ?? '',
      matricula: u?.matricula ?? '',
      viagensRealizadas: this.jornada.historico().length,
      pontuacao: this.perfil.estatisticas()?.pontuacao ?? 0,
      // Conquistas calculadas pelo back-end (GET /usuarios/me/estatisticas).
      badges: (this.perfil.estatisticas()?.conquistas ?? []).map<Badge>((c) => ({
        id: c.id,
        icon: c.icone,
        cor: c.cor,
        label: c.titulo,
        desc: c.descricao,
      })),
      historicoJornadas: this.jornada.historico().map<Jornada>((v) => {
        const d = new Date(v.fim);
        return {
          id: v.id,
          data: `${String(d.getDate()).padStart(2, '0')} de ${MESES[d.getMonth()]} de ${d.getFullYear()}`,
          rota: v.rota,
          placa: v.placa,
          xpGanho: v.pontosRanking ?? 0,
        };
      }),
    };
  }

  /** Posição no ranking do mês (não existe mais "nível"). */
  readonly posicao = computed(() => {
    const eu = this.ranking.rankings().motoristas?.itens.find((i) => i.eu);
    const faixa = faixaTop(eu?.posicao ?? null, eu?.pontos ?? 0);
    return {
      posicao: eu && eu.pontos > 0 ? eu.posicao : null,
      pontos: eu?.pontos ?? 0,
      faixa: faixa?.rotulo ?? null,
      cor: faixa?.medalha ? COR_MEDALHA[faixa.medalha] : 'var(--tm-neon)',
    };
  });

  constructor() {
    this.perfil.carregarEstatisticas();
    this.jornada.carregarHistorico();
    this.ranking.carregar('motoristas');
  }

  abrirViagem(id: string) {
    this.router.navigate(['/motorista/viagens', id]);
  }

  async alterarSenha() {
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
      // toast exibido pelo serviço
    } finally {
      this.salvandoSenha.set(false);
    }
  }

  erroSenha(campo: 'senhaAtual' | 'novaSenha' | 'confirmar'): boolean {
    const c = this.formSenha.controls[campo];
    return c.invalid && c.touched;
  }

  onBack() {
    this.router.navigate(['/motorista']);
  }

  onLogout() {
    void this.auth.logout();
  }

  toggleEditandoFoto() {
    this.editandoFoto.update((v) => !v);
  }

  abrirSeletorDeArquivo() {
    this.fileInput?.nativeElement.click();
  }

  async onFotoChange(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;
    if (!file.type.startsWith('image/')) {
      this.toast.erro('Escolha um arquivo de imagem (JPG, PNG ou WEBP).');
      return;
    }
    try {
      const foto = await redimensionar(file);
      await this.perfil.atualizar({ foto }, 'Foto atualizada.');
      this.editandoFoto.set(false);
    } catch {
      this.toast.erro('Não foi possível usar essa foto. Tente outra.');
    }
  }
}
