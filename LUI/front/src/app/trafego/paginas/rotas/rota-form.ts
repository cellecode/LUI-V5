import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
  untracked,
} from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import {
  AbstractControl,
  FormArray,
  FormControl,
  FormGroup,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ComAlteracoesPendentes } from '../../../core/auth/auth.guards';
import { mensagemDeErro } from '../../../core/data/erros';
import { EscalasService } from '../../../core/data/escalas.service';
import { RotasService } from '../../../core/data/rotas.service';
import { PontoRota, Rota } from '../../../core/models';
import { ConfirmacaoService } from '../../../core/ui/confirmacao.service';
import { ToastService } from '../../../core/ui/toast.service';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../icones';

/** Ponto de coleta: bairro (`nome`) e rua onde fica a caçamba (`endereco`). */
type PontoForm = FormGroup<{
  nome: FormControl<string>;
  endereco: FormControl<string>;
}>;

/** Linha começada precisa dos dois campos; linha vazia é ignorada ao salvar. */
function pontoValido(g: AbstractControl): ValidationErrors | null {
  const { nome, endereco } = (g as PontoForm).getRawValue();
  const temBairro = !!nome.trim();
  const temRua = !!endereco.trim();
  if (temBairro === temRua) return null;
  return temBairro ? { semRua: true } : { semBairro: true };
}

/** Criação e edição de rota (rotas /rotas/nova e /rotas/:id/editar). */
@Component({
  selector: 'lui-rota-form',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    CabecalhoPagina,
    EstadoErro,
    EstadoVazio,
    Esqueleto,
    Icone,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './rota-form.html',
})
export class RotaForm implements ComAlteracoesPendentes {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly servico = inject(RotasService);
  private readonly router = inject(Router);
  private readonly confirmacao = inject(ConfirmacaoService);
  private readonly toast = inject(ToastService);
  private readonly escalas = inject(EscalasService);

  /** Setores usados nas escalas: a rota precisa ter o mesmo nome para chegar ao motorista. */
  protected readonly setoresDasEscalas = computed(() => {
    const setores = new Map<string, string>();
    for (const e of this.escalas.itens())
      for (const l of e.linhas) {
        const s = l.setor.trim();
        if (s) setores.set(s.toLocaleLowerCase('pt-BR'), s);
      }
    return [...setores.values()].sort((a, b) => a.localeCompare(b, 'pt-BR'));
  });

  /** Presente apenas na edição. */
  readonly id = input<string>();

  protected readonly form = this.fb.group({
    nome: ['', [Validators.required, Validators.maxLength(120)]],
    setor: ['', [Validators.required, Validators.maxLength(120)]],
    pontos: this.fb.array<PontoForm>([]),
  });

  protected readonly estado = signal<'carregando' | 'pronto' | 'nao-encontrada' | 'erro'>('pronto');
  protected readonly erroCarga = signal('');
  protected readonly original = signal<Rota | null>(null);
  protected readonly salvando = signal(false);
  protected readonly excluindo = signal(false);
  private salvo = false;

  constructor() {
    this.escalas.carregar();
    effect(() => {
      const id = this.id();
      untracked(() => (id ? this.carregar(id) : this.iniciarNova()));
    });
  }

  get pontos(): FormArray<PontoForm> {
    return this.form.controls.pontos;
  }

  /** Mensagem de erro da linha (só depois de tocada). */
  protected erroDoPonto(p: PontoForm): string {
    if (!p.touched && !p.dirty) return '';
    if (p.hasError('semRua')) return 'Informe a rua da caçamba.';
    if (p.hasError('semBairro')) return 'Informe o bairro.';
    return '';
  }

  protected carregar(id: string): void {
    this.estado.set('carregando');
    this.servico.obter(id).subscribe({
      next: (r) => {
        this.original.set(r);
        this.form.controls.nome.setValue(r.nome);
        this.form.controls.setor.setValue(r.setor);
        this.pontos.clear();
        r.pontos.forEach((p) => this.pontos.push(this.novoPonto(p)));
        if (this.pontos.length === 0) this.adicionarPonto();
        this.form.markAsPristine();
        this.estado.set('pronto');
      },
      error: (e: unknown) => {
        if (e instanceof HttpErrorResponse && e.status === 404) this.estado.set('nao-encontrada');
        else {
          this.erroCarga.set(mensagemDeErro(e, 'Não foi possível carregar a rota.'));
          this.estado.set('erro');
        }
      },
    });
  }

  private iniciarNova(): void {
    this.original.set(null);
    this.pontos.clear();
    for (let i = 0; i < 3; i++) this.adicionarPonto();
    this.form.markAsPristine();
  }

  private novoPonto(p?: Partial<PontoRota>): PontoForm {
    return this.fb.group(
      {
        nome: [p?.nome ?? '', Validators.maxLength(120)],
        endereco: [p?.endereco ?? '', Validators.maxLength(200)],
      },
      { validators: pontoValido },
    );
  }

  protected adicionarPonto(): void {
    this.pontos.push(this.novoPonto());
    this.pontos.markAsDirty();
  }

  protected removerPonto(i: number): void {
    this.pontos.removeAt(i);
    this.pontos.markAsDirty();
    if (this.pontos.length === 0) this.adicionarPonto();
  }

  /** Sobe ou desce o ponto na ordem de passagem. */
  protected mover(i: number, direcao: -1 | 1): void {
    const j = i + direcao;
    if (j < 0 || j >= this.pontos.length) return;
    const ponto = this.pontos.at(i);
    this.pontos.removeAt(i);
    this.pontos.insert(j, ponto);
    this.pontos.markAsDirty();
  }

  protected async salvar(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.controls.nome.invalid || this.form.controls.setor.invalid) {
      this.toast.erro('Informe o nome da rota e o setor.');
      return;
    }

    if (this.pontos.invalid) {
      this.toast.erro('Preencha o bairro e a rua da caçamba de cada ponto.');
      return;
    }

    this.salvando.set(true);
    try {
      const v = this.form.getRawValue();
      const pontos = v.pontos
        .map((p) => ({ nome: p.nome.trim(), endereco: p.endereco.trim() }))
        .filter((p) => p.nome || p.endereco);

      await this.servico.salvar(this.original()?.id ?? null, {
        nome: v.nome.trim(),
        setor: v.setor.trim(),
        pontos,
      });
      this.salvo = true;
      await this.router.navigate(['/rotas']);
    } catch {
      // erro exibido em toast
    } finally {
      this.salvando.set(false);
    }
  }

  protected async excluir(): Promise<void> {
    const rota = this.original();
    if (!rota) return;
    const ok = await this.confirmacao.perguntar({
      titulo: 'Excluir rota?',
      mensagem: `A rota "${rota.nome}" e os pontos de coleta dela serão apagados. Jornadas já abertas não mudam.`,
      confirmar: 'Excluir',
      perigo: true,
    });
    if (!ok) return;
    this.excluindo.set(true);
    try {
      await this.servico.remover(String(rota.id));
      this.salvo = true;
      await this.router.navigate(['/rotas']);
    } catch {
      // erro exibido em toast
    } finally {
      this.excluindo.set(false);
    }
  }

  async podeSair(): Promise<boolean> {
    if (this.salvo || !this.form.dirty) return true;
    return this.confirmacao.perguntar({
      titulo: 'Descartar alterações?',
      mensagem: 'Há informações preenchidas que ainda não foram salvas.',
      confirmar: 'Descartar',
      perigo: true,
    });
  }
}
