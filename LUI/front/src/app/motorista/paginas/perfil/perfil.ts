import { Component, ElementRef, ViewChild, computed, effect, inject } from '@angular/core';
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
import { ToastService } from '../../../core/ui/toast.service';
import { Anexo } from '../../../shared/ui/anexo';
import { redimensionar } from '../../../shared/util/imagem';
import { IconeMotorista } from '../../componentes/icone/icone.component';
import { signal } from '@angular/core';

interface Badge {
  id: string;
  icon: string;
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
  imports: [CommonModule, ReactiveFormsModule, IconeMotorista, Anexo],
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

  private readonly fb = inject(NonNullableFormBuilder);

  editandoFoto = signal(false);

  // ─── Alterar dados pessoais (mesmas regras do perfil do tráfego) ───
  /** Bloco "Alterar dados pessoais" começa recolhido. */
  readonly dadosAbertos = signal(false);
  readonly mostrarSenhas = signal(false);
  readonly salvandoNome = signal(false);
  readonly salvandoSenha = signal(false);

  readonly formNome = this.fb.group({
    nome: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(80)]],
  });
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
      .map(p => p[0])
      .join('')
      .toUpperCase(),
  );

  /** Mesma estrutura do app original, agora com os dados reais do usuário. */
  get dados() {
    const u = this.auth.usuario();
    return {
      nome: u?.nome ?? '',
      matricula: u?.matricula ?? '',
      nivelXP: u?.nivel ?? 1,
      xpAtual: u?.xp ?? 0,
      xpProximo: u?.xpProximoNivel ?? 500,
      viagensRealizadas: this.jornada.historico().length,
      pontuacao: this.perfil.estatisticas()?.pontuacao ?? 0,
      // Conquistas calculadas pelo back-end (GET /usuarios/me/estatisticas).
      badges: (this.perfil.estatisticas()?.conquistas ?? []).map<Badge>((c) => ({
        id: c.id,
        icon: c.icone,
        label: c.titulo,
        desc: c.descricao,
      })),
      historicoJornadas: this.jornada.historico().map<Jornada>(v => {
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

  get xpPercent(): number {
    const d = this.dados;
    return Math.min(100, Math.round((d.xpAtual / d.xpProximo) * 100));
  }

  constructor() {
    this.perfil.carregarEstatisticas();
    this.jornada.carregarHistorico();
    effect(() => {
      const nome = this.auth.usuario()?.nome ?? '';
      if (!this.formNome.dirty) this.formNome.reset({ nome });
    });
  }

  abrirViagem(id: string) {
    this.router.navigate(['/motorista/viagens', id]);
  }

  async salvarNome() {
    if (this.formNome.invalid) {
      this.formNome.markAllAsTouched();
      return;
    }
    this.salvandoNome.set(true);
    try {
      const u = await this.perfil.atualizar(
        { nome: this.formNome.getRawValue().nome.trim() },
        'Nome atualizado.',
      );
      this.formNome.reset({ nome: u.nome });
      this.jornada.carregarHistorico();
    } catch {
      // toast exibido pelo serviço
    } finally {
      this.salvandoNome.set(false);
    }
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
    this.editandoFoto.update(v => !v);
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
