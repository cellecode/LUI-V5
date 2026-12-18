import { Icone } from '../../../../icones';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { secoesDaEtapa } from '../../../../core/data/checklist-viagem';
import { PESO_MAXIMO_KG, pesoValido } from '../../../../core/data/jornada.service';
import { ChecklistStatus } from '../checklist/etapa-checklist.component';

@Component({
  selector: 'app-step-checklist-retorno',
  standalone: true,
  imports: [Icone, CommonModule],
  templateUrl: './etapa-checklist-retorno.component.html',
  styleUrl: './etapa-checklist-retorno.component.scss',
})
export class EtapaChecklistRetorno {
  @Input() checklist: Record<string, ChecklistStatus> = {};
  @Output() checklistChange = new EventEmitter<Record<string, ChecklistStatus>>();
  /** Peso coletado (kg): vai para o documento da viagem e para o painel do gestor. */
  @Input() pesoColetadoKg: number | null = null;
  @Output() pesoColetadoKgChange = new EventEmitter<number | null>();

  readonly pesoMaximo = PESO_MAXIMO_KG;
  /** Só mostra o erro depois que o motorista mexe no campo. */
  pesoTocado = false;

  /** Seções e perguntas iguais às do documento de checklist do tráfego. */
  readonly secoes = secoesDaEtapa('retorno');
  readonly opcoes: {
    valor: Exclude<ChecklistStatus, null>;
    rotulo: string;
    descricao: string;
    classe: string;
  }[] = [
    { valor: 'ok', rotulo: 'OK', descricao: 'OK', classe: 'btn-ok' },
    { valor: 'defeito', rotulo: 'Defeito', descricao: 'Defeito', classe: 'btn-defeito' },
    { valor: 'na', rotulo: 'N/A', descricao: 'Não se aplica', classe: 'btn-na' },
  ];

  get done(): number {
    return this.secoes.flatMap((s) => s.itens).filter((i) => this.checklist[i.id]).length;
  }

  get total(): number {
    return this.secoes.reduce((n, s) => n + s.itens.length, 0);
  }

  get pesoOk(): boolean {
    return pesoValido(this.pesoColetadoKg);
  }

  /** "12.350" kg → "12,35 t", para o motorista conferir a unidade. */
  get pesoEmToneladas(): string {
    return ((this.pesoColetadoKg ?? 0) / 1000).toLocaleString('pt-BR', {
      maximumFractionDigits: 2,
    });
  }

  /** Peso em quilos inteiros: aceita só dígitos (ignora pontos e espaços digitados). */
  onPeso(campo: HTMLInputElement) {
    const digitos = campo.value.replace(/\D/g, '').slice(0, 6);
    if (campo.value !== digitos) campo.value = digitos;
    this.pesoColetadoKgChange.emit(digitos === '' ? null : Number(digitos));
  }

  statusOf(id: string): ChecklistStatus {
    return this.checklist[id] ?? null;
  }

  setStatus(id: string, value: Exclude<ChecklistStatus, null>) {
    this.checklistChange.emit({ ...this.checklist, [id]: value });
  }
}
