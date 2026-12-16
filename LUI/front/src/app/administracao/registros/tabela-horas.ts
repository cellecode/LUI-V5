import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { LucideCircleCheck, LucidePencil, LucidePlus, LucideTrash2, LucideX } from '@lucide/angular';
import { ConfirmacaoService } from '../../core/ui/confirmacao.service';
import { ToastService } from '../../core/ui/toast.service';
import { numeroBr } from '../dados-admin';
import { IndicadoresService, mesLongo, nomeDoMes } from '../indicadores.service';
import { NavegadorMes } from '../ui/navegador-mes';
import { LuiButton, LuiInput, LuiLabel } from '../ui/ui';
import { MESES, lerNumero } from './comum';

/** Tabela de registro mensal de horas extras por setor (alimenta o gráfico acima dela). */
@Component({
  selector: 'lui-tabela-horas',
  imports: [NavegadorMes, LuiButton, LuiInput, LuiLabel, LucideCircleCheck, LucidePencil, LucidePlus, LucideTrash2, LucideX],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tabela-horas.html',
})
export class TabelaHoras {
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
    this.formHorasAberto.set(false);
  }

  private chave(mes: string): string {
    return `${this.ano()}-${mes}`;
  }

  // ─── Horas extras ───
  protected readonly setoresAno = computed(() => {
    const doAno = this.ind
      .horasExtras()
      .filter((r) => r.mes.startsWith(`${this.ano()}-`))
      .flatMap((r) => Object.keys(r.setores));
    return doAno.length ? [...new Set(doAno)] : this.ind.setores();
  });

  protected readonly linhasHoras = computed(() => {
    const porMes = new Map(this.ind.horasExtras().map((r) => [r.mes, r]));
    return MESES.map((m) => {
      const registro = porMes.get(this.chave(m)) ?? null;
      const total = registro ? Object.values(registro.setores).reduce((s, h) => s + h, 0) : 0;
      return { mes: m, chave: this.chave(m), registro, total };
    });
  });

  protected readonly totaisHoras = computed(() => {
    const porSetor: Record<string, number> = {};
    let total = 0;
    let meses = 0;
    for (const l of this.linhasHoras()) {
      if (!l.registro) continue;
      meses++;
      for (const [s, h] of Object.entries(l.registro.setores)) {
        porSetor[s] = (porSetor[s] ?? 0) + h;
        total += h;
      }
    }
    return { porSetor, total, meses };
  });

  protected readonly formHorasAberto = signal(false);
  protected readonly formHoras = signal<{ mes: string; valores: Record<string, string> }>({
    mes: '01',
    valores: {},
  });
  protected readonly setoresForm = signal<string[]>([]);
  protected readonly novoSetor = signal('');
  protected readonly salvandoHoras = signal(false);

  protected abrirHoras(mes?: string): void {
    const alvo = mes ?? this.proximoMesSemRegistro(this.ind.horasExtras().map((r) => r.mes));
    const r = this.ind.horasExtras().find((x) => x.mes === this.chave(alvo));
    const setores = [...new Set([...this.ind.setores(), ...Object.keys(r?.setores ?? {})])];
    this.setoresForm.set(setores);
    this.formHoras.set({
      mes: alvo,
      valores: Object.fromEntries(
        setores.map((s) => [s, r?.setores[s] !== undefined ? String(r.setores[s]).replace('.', ',') : '']),
      ),
    });
    this.novoSetor.set('');
    this.formHorasAberto.set(true);
  }

  protected mesHoras(evento: Event): void {
    this.abrirHoras((evento.target as HTMLSelectElement).value);
  }

  protected horasSetor(setor: string, evento: Event): void {
    const valor = (evento.target as HTMLInputElement).value;
    this.formHoras.update((f) => ({ ...f, valores: { ...f.valores, [setor]: valor } }));
  }

  protected digitarSetor(evento: Event): void {
    this.novoSetor.set((evento.target as HTMLInputElement).value);
  }

  protected incluirSetor(): void {
    const nome = this.novoSetor().trim().replace(/\s+/g, ' ').slice(0, 40);
    if (!nome) return;
    if (!this.setoresForm().some((s) => s.toLowerCase() === nome.toLowerCase())) {
      this.setoresForm.update((l) => [...l, nome]);
      this.formHoras.update((f) => ({ ...f, valores: { ...f.valores, [nome]: '' } }));
    }
    this.novoSetor.set('');
  }

  protected async salvarHoras(): Promise<void> {
    const f = this.formHoras();
    const setores: Record<string, number> = {};
    for (const s of this.setoresForm()) {
      const n = lerNumero(f.valores[s] ?? '');
      if (n === null) continue;
      if (Number.isNaN(n) || n < 0) {
        this.toast.erro(`Horas inválidas em ${s}.`);
        return;
      }
      setores[s] = n;
    }
    if (!Object.keys(setores).length) {
      this.toast.erro('Informe as horas extras de pelo menos um setor.');
      return;
    }
    this.salvandoHoras.set(true);
    try {
      await this.ind.salvarHoras(this.chave(f.mes), setores);
      this.formHorasAberto.set(false);
    } catch {
      // toast exibido pelo serviço
    } finally {
      this.salvandoHoras.set(false);
    }
  }

  protected async excluirHoras(chave: string): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Excluir registro?',
      mensagem: `As horas extras de ${mesLongo(chave)} saem da tabela e do gráfico.`,
      confirmar: 'Excluir',
      perigo: true,
    });
    if (ok) await this.ind.removerHoras(chave);
  }

  /** Primeiro mês do ano ainda sem registro (ou janeiro). */
  private proximoMesSemRegistro(registrados: string[]): string {
    const usados = new Set(registrados);
    return MESES.find((m) => !usados.has(this.chave(m))) ?? '01';
  }
}
