import { CdkDrag, CdkDragDrop, CdkDropList, CdkDropListGroup } from '@angular/cdk/drag-drop';
import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { FrotaService } from '../../../core/data/frota.service';
import { StatusManutencao, VeiculoManutencao } from '../../../core/models';
import { ConfirmacaoService } from '../../../core/ui/confirmacao.service';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { Dialogo } from '../../../shared/ui/dialogo';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../icones';
import { dataLocal, hojeISO, normalizar } from '../../../shared/util/datas';

const PLACA = /^[A-Za-z]{3}-?\d[A-Za-z0-9]\d{2}$/;

@Component({
  selector: 'lui-frota',
  imports: [
    RouterLink,
    ReactiveFormsModule,
    DatePipe,
    CdkDropListGroup,
    CdkDropList,
    CdkDrag,
    CabecalhoPagina,
    Dialogo,
    EstadoErro,
    EstadoVazio,
    Esqueleto,
    Icone,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './frota.html',
})
export class Frota {
  protected readonly frota = inject(FrotaService);
  private readonly confirmacao = inject(ConfirmacaoService);

  protected readonly equipamentos = [
    'Truck 12t',
    'Toco 8t',
    'Agilix 4t',
    'Compactador 15m³',
    'Basculante 6m³',
    'Varredeira mecânica',
  ];
  protected readonly colunas: { status: StatusManutencao; titulo: string; cor: string }[] = [
    { status: 'parado', titulo: 'Parado', cor: 'var(--tm-perigo)' },
    { status: 'manutencao', titulo: 'Em manutenção', cor: 'var(--tm-ambar-2)' },
    { status: 'resolvido', titulo: 'Resolvido', cor: 'var(--tm-verde)' },
  ];

  protected readonly busca = signal('');

  protected readonly filtrados = computed(() => {
    const termo = normalizar(this.busca());
    return this.frota
      .itens()
      .filter(
        (v) => !termo || normalizar(`${v.placa} ${v.equipamento} ${v.defeito}`).includes(termo),
      );
  });

  /** Mais tempo parado primeiro. */
  protected readonly porStatus = computed(() => {
    const grupos: Record<StatusManutencao, VeiculoManutencao[]> = {
      parado: [],
      manutencao: [],
      resolvido: [],
    };
    for (const v of [...this.filtrados()].sort((a, b) =>
      a.registradoEm.localeCompare(b.registradoEm),
    ))
      grupos[v.status]?.push(v);
    return grupos;
  });

  /** Dias desde o registro (veículo parado). */
  protected diasParado(v: VeiculoManutencao): number {
    const inicio = dataLocal(v.registradoEm).getTime();
    return Math.max(0, Math.floor((Date.now() - inicio) / 86_400_000));
  }

  protected readonly dialogoAberto = signal(false);
  protected readonly editando = signal<VeiculoManutencao | null>(null);
  protected readonly salvando = signal(false);
  protected readonly form = inject(NonNullableFormBuilder).group({
    placa: ['', [Validators.required, Validators.pattern(PLACA)]],
    equipamento: ['Truck 12t', Validators.required],
    defeito: ['', [Validators.required, Validators.maxLength(500)]],
    registradoEm: [hojeISO(), Validators.required],
  });

  protected dataLocal = dataLocal;
  protected readonly dataMaxima = hojeISO();

  constructor() {
    this.frota.carregar();
  }

  protected limparFiltros(): void {
    this.busca.set('');
  }

  protected soltar(
    evento: CdkDragDrop<StatusManutencao, StatusManutencao, VeiculoManutencao>,
  ): void {
    if (evento.previousContainer === evento.container) return;
    void this.frota.mover(evento.item.data.id, evento.container.data).catch(() => undefined);
  }

  protected mover(v: VeiculoManutencao, evento: Event): void {
    void this.frota
      .mover(v.id, (evento.target as HTMLSelectElement).value as StatusManutencao)
      .catch(() => undefined);
  }

  protected abrirNovo(): void {
    this.editando.set(null);
    this.form.reset({
      placa: '',
      equipamento: 'Truck 12t',
      defeito: '',
      registradoEm: hojeISO(),
    });
    this.dialogoAberto.set(true);
  }

  protected abrirEdicao(v: VeiculoManutencao): void {
    this.editando.set(v);
    this.form.reset({
      placa: v.placa,
      equipamento: v.equipamento,
      defeito: v.defeito,
      registradoEm: v.registradoEm,
    });
    this.dialogoAberto.set(true);
  }

  protected formatarPlaca(evento: Event): void {
    const campo = evento.target as HTMLInputElement;
    let v = campo.value
      .toUpperCase()
      .replace(/[^A-Z0-9]/g, '')
      .slice(0, 7);
    if (v.length > 3) v = `${v.slice(0, 3)}-${v.slice(3)}`;
    if (v !== campo.value) this.form.controls.placa.setValue(v);
  }

  protected async salvar(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.salvando.set(true);
    try {
      const dados = this.form.getRawValue();
      const alvo = this.editando();
      if (alvo) await this.frota.editar(alvo.id, dados);
      else await this.frota.registrar(dados);
      this.dialogoAberto.set(false);
    } catch {
      // erro exibido em toast
    } finally {
      this.salvando.set(false);
    }
  }

  protected async remover(v: VeiculoManutencao): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Remover registro?',
      mensagem: `O registro de manutenção do veículo ${v.placa} será excluído.`,
      confirmar: 'Remover',
      perigo: true,
    });
    if (ok) await this.frota.remover(v.id).catch(() => undefined);
  }

  protected invalido(campo: 'placa' | 'defeito' | 'registradoEm'): boolean {
    const c = this.form.controls[campo];
    return c.invalid && c.touched;
  }
}
