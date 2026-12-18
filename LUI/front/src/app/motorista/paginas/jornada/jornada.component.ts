import { Icone } from '../../../icones';
import { Component, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { EtapaCheckin } from './check-in/etapa-checkin.component';
import { EtapaBafometro } from './bafometro/etapa-bafometro.component';
import { EtapaChecklist, ChecklistStatus } from './checklist/etapa-checklist.component';
import { JornadaService } from '../../../core/data/jornada.service';
import { EtapaColeta } from './coleta/etapa-coleta.component';
import { EtapaChecklistRetorno } from './checklist-retorno/etapa-checklist-retorno.component';
import { EtapaManutencao, TipoDefeito } from './manutencao/etapa-manutencao.component';

interface StepDef {
  id: number;
  label: string;
  short: string;
}

// Ordem real do fluxo: o Checklist de Retorno acontece ANTES da Manutenção,
// pois a Manutenção precisa cruzar os defeitos registrados na entrada e no retorno.
const STEPS: StepDef[] = [
  { id: 0, label: 'Check-in', short: '0' },
  { id: 1, label: 'Bafômetro', short: '1' },
  { id: 2, label: 'Checklist', short: '2' },
  { id: 3, label: 'Coleta', short: '3' },
  { id: 4, label: 'Retorno', short: '4' },
  { id: 5, label: 'Manutenção', short: '5' },
];

@Component({
  selector: 'app-journey-flow',
  standalone: true,
  imports: [
    Icone,
    CommonModule,
    EtapaCheckin,
    EtapaBafometro,
    EtapaChecklist,
    EtapaColeta,
    EtapaChecklistRetorno,
    EtapaManutencao,
  ],
  templateUrl: './jornada.component.html',
  styleUrl: './jornada.component.scss',
})
export class JornadaMotorista {
  private readonly router = inject(Router);
  private readonly j = inject(JornadaService);
  /** Pontos de coleta da rota, vindos do servidor com a jornada. */
  readonly pontosRota = this.j.pontosRota;

  readonly steps = STEPS;
  /** Etapa atual: vem do JornadaService, então sobrevive a trocar de tela ou recarregar. */
  readonly step = computed(() => this.j.estado().etapa);

  // Estado por etapa (derivado do serviço, no formato que os passos esperam)
  readonly checkedIn = this.j.emAndamento;
  readonly bafometroNome = computed(() => this.j.estado().bafometro);
  readonly bafometroArquivo = computed(() => this.j.estado().bafometroArquivo ?? null);
  readonly checklistEntrada = computed(
    () => this.j.estado().entrada as Record<string, ChecklistStatus>,
  );
  readonly pontosColetados = computed(
    () =>
      new Set(
        Object.entries(this.j.estado().pontos)
          .filter(([, p]) => p.coletado)
          .map(([id]) => +id),
      ),
  );
  readonly fotosPonto = computed(() => {
    const fotos: Record<number, string> = {};
    for (const [id, p] of Object.entries(this.j.estado().pontos)) if (p.foto) fotos[+id] = p.foto;
    return fotos;
  });
  readonly observacoesColeta = computed(() => {
    const obs: Record<number, string> = {};
    for (const [id, p] of Object.entries(this.j.estado().pontos))
      if (p.observacao) obs[+id] = p.observacao;
    return obs;
  });
  readonly checklistRetorno = computed(
    () => this.j.estado().retorno as Record<string, ChecklistStatus>,
  );
  readonly obsEntrada = computed(() => this.j.estado().obsEntrada ?? '');
  readonly tiposDefeito = computed(() => this.j.estado().tiposDefeito ?? []);
  readonly descricaoDefeito = computed(() => this.j.estado().descricaoDefeito);
  readonly pesoColetadoKg = computed(() => this.j.estado().pesoColetadoKg ?? null);

  readonly progressPercent = computed(() => (this.step() / (this.steps.length - 1)) * 100);

  /** Seta de voltar: some no checklist de retorno (não dá para voltar à coleta). */
  readonly podeVoltar = computed(() => this.step() === 0 || this.step() > this.j.etapaMinima());

  readonly canAdvance = computed(() => this.j.podeAvancar() && !this.j.enviando());

  onCheckedInChange(value: boolean) {
    if (value) void this.j.fazerCheckin();
  }

  onBafometroChange(anexo: { nome: string; arquivo: string }) {
    this.j.definirBafometro(anexo.nome, anexo.arquivo);
  }

  onChecklistEntradaChange(value: Record<string, ChecklistStatus>) {
    this.j.definirChecklist('entrada', value);
  }

  onPontosColetadosChange(value: Set<number>) {
    this.j.definirColetados(value);
  }

  onFotosPontoChange(value: Record<number, string>) {
    this.j.definirFotos(value);
  }

  onObservacoesColetaChange(value: Record<number, string>) {
    this.j.definirObservacoes(value);
  }

  onChecklistRetornoChange(value: Record<string, ChecklistStatus>) {
    this.j.definirChecklist('retorno', value);
  }

  onPesoColetadoChange(kg: number | null) {
    this.j.definirPesoColetado(kg);
  }

  onObservacaoSaidaChange(texto: string) {
    this.j.definirObservacaoSaida(texto);
  }

  onTipoDefeitoToggle(value: TipoDefeito) {
    this.j.alternarTipoDefeito(value);
  }

  onDescricaoDefeitoChange(value: string) {
    this.j.definirDescricaoDefeito(value);
  }

  handleBack() {
    if (!this.podeVoltar()) return;
    if (this.step() === 0) {
      this.router.navigate(['/motorista']);
    } else {
      this.j.voltar();
    }
  }

  /** Atalho para a tela inicial; o andamento da jornada fica salvo. */
  irParaInicio() {
    this.j.sairParaInicio();
    this.router.navigate(['/motorista']);
  }

  async handleNext() {
    if (this.step() < this.steps.length - 1) {
      this.j.avancar();
    } else if (await this.j.finalizar()) {
      this.router.navigate(['/motorista/mission-complete']);
    }
  }

  isDone(i: number): boolean {
    return i < this.step();
  }

  isActive(i: number): boolean {
    return i === this.step();
  }
}
