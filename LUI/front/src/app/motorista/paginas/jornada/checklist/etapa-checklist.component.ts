import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { secoesDaEtapa } from '../../../../core/data/checklist-viagem';

/** 'na' = não se aplica. */
export type ChecklistStatus = 'ok' | 'defeito' | 'na' | null;

@Component({
  selector: 'app-step-checklist',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './etapa-checklist.component.html',
  styleUrl: './etapa-checklist.component.scss',
})
export class EtapaChecklist {
  @Input() checklist: Record<string, ChecklistStatus> = {};
  @Output() checklistChange = new EventEmitter<Record<string, ChecklistStatus>>();
  /** Observação opcional, escrita no fim da lista. */
  @Input() observacao = '';
  @Output() observacaoChange = new EventEmitter<string>();

  /** Seções e perguntas iguais às do documento de checklist do tráfego. */
  readonly secoes = secoesDaEtapa('entrada');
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

  statusOf(id: string): ChecklistStatus {
    return this.checklist[id] ?? null;
  }

  setStatus(id: string, value: Exclude<ChecklistStatus, null>) {
    this.checklistChange.emit({ ...this.checklist, [id]: value });
  }
}
