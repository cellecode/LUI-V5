import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { LucideCircleCheck, LucidePencil, LucidePlus, LucideTrash2, LucideX } from '@lucide/angular';
import { ConfirmacaoService } from '../../core/ui/confirmacao.service';
import { ToastService } from '../../core/ui/toast.service';
import { numeroBr } from '../dados-admin';
import { IndicadoresService, mesLongo, nomeDoMes } from '../indicadores.service';
import { NavegadorMes } from '../ui/navegador-mes';
import { LuiButton, LuiInput, LuiLabel } from '../ui/ui';
import { MESES, lerNumero } from './comum';

/** Tabela de registro mensal de avarias e custos (alimenta o gráfico acima dela). */
@Component({
  selector: 'lui-tabela-custos',
  imports: [NavegadorMes, LuiButton, LuiInput, LuiLabel, LucideCircleCheck, LucidePencil, LucidePlus, LucideTrash2, LucideX],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tabela-custos.html',
})
export class TabelaCustos {
  protected readonly ind = inject(IndicadoresService);
  private readonly confirmacao = inject(ConfirmacaoService);
  private readonly toast = inject(ToastService);

  protected readonly numeroBr = numeroBr;
  protected readonly nomeDoMes = nomeDoMes;
  protected readonly meses = MESES;
  protected readonly Math = Math;

  /** Ano mostrado na tabela. */
  protected readonly ano = signal(new Date().getFullYear());
  protected readonly anoAtual = new Date().getFullYear();

  protected mudarAno(passo: number): void {
    this.ano.update((a) => a + passo);
    this.formCustoAberto.set(false);
  }

  private chave(mes: string): string {
    return `${this.ano()}-${mes}`;
  }

  // ─── Avarias e custos ───
  protected readonly linhasCusto = computed(() => {
    const porMes = new Map(this.ind.custos().map((r) => [r.mes, r]));
    return MESES.map((m) => ({ mes: m, chave: this.chave(m), registro: porMes.get(this.chave(m)) ?? null }));
  });

  protected readonly totaisCusto = computed(() => {
    const regs = this.linhasCusto().flatMap((l) => (l.registro ? [l.registro] : []));
    const avarias = regs.reduce((s, r) => s + r.avarias, 0);
    const custo = regs.reduce((s, r) => s + r.custo, 0);
    return { meses: regs.length, avarias, custo };
  });

  protected readonly formCustoAberto = signal(false);
  protected readonly formCusto = signal({ mes: '01', avarias: '', custo: '' });
  protected readonly salvandoCusto = signal(false);

  protected abrirCusto(mes?: string): void {
    const alvo = mes ?? this.proximoMesSemRegistro(this.ind.custos().map((r) => r.mes));
    const r = this.ind.custos().find((x) => x.mes === this.chave(alvo));
    this.formCusto.set({
      mes: alvo,
      avarias: r ? String(r.avarias) : '',
      custo: r ? String(r.custo).replace('.', ',') : '',
    });
    this.formCustoAberto.set(true);
  }

  protected campoCusto(campo: 'mes' | 'avarias' | 'custo', evento: Event): void {
    const valor = (evento.target as HTMLInputElement | HTMLSelectElement).value;
    if (campo === 'mes') {
      this.abrirCusto(valor);
      return;
    }
    this.formCusto.update((f) => ({ ...f, [campo]: valor }));
  }

  protected async salvarCusto(): Promise<void> {
    const f = this.formCusto();
    const avarias = lerNumero(f.avarias);
    const custo = lerNumero(f.custo);
    if (avarias === null || Number.isNaN(avarias) || avarias < 0 || !Number.isInteger(avarias)) {
      this.toast.erro('Informe o número de avarias (número inteiro, 0 ou mais).');
      return;
    }
    if (custo === null || Number.isNaN(custo) || custo < 0) {
      this.toast.erro('Informe o custo em reais (ex.: 10.400,00).');
      return;
    }
    this.salvandoCusto.set(true);
    try {
      await this.ind.salvarCusto(this.chave(f.mes), avarias, custo);
      this.formCustoAberto.set(false);
    } catch {
      // toast exibido pelo serviço
    } finally {
      this.salvandoCusto.set(false);
    }
  }

  protected async excluirCusto(chave: string): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Excluir registro?',
      mensagem: `As avarias e o custo de ${mesLongo(chave)} saem da tabela e do gráfico.`,
      confirmar: 'Excluir',
      perigo: true,
    });
    if (ok) await this.ind.removerCusto(chave);
  }

  /** Primeiro mês do ano ainda sem registro (ou janeiro). */
  private proximoMesSemRegistro(registrados: string[]): string {
    const usados = new Set(registrados);
    return MESES.find((m) => !usados.has(this.chave(m))) ?? '01';
  }
}
