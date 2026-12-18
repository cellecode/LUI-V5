import { Icone } from '../../../../icones';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChecklistStatus } from '../checklist/etapa-checklist.component';
import { perguntaChecklist } from '../../../../core/data/checklist-viagem';

export type TipoDefeito = 'mecanica' | 'eletrica' | 'hidraulico' | 'lataria' | 'outro';

interface DefeitoItem {
  id: string;
  label: string;
  icon: string;
  origem: 'entrada' | 'retorno';
}

const TIPOS_DEFEITO: { id: TipoDefeito; label: string }[] = [
  { id: 'mecanica', label: 'Mecânica' },
  { id: 'eletrica', label: 'Elétrica' },
  { id: 'hidraulico', label: 'Hidráulico' },
  { id: 'lataria', label: 'Lataria' },
  { id: 'outro', label: 'Outro' },
];

@Component({
  selector: 'app-step-manutencao',
  standalone: true,
  imports: [Icone, CommonModule, FormsModule],
  templateUrl: './etapa-manutencao.component.html',
  styleUrl: './etapa-manutencao.component.scss',
})
export class EtapaManutencao {
  @Input() checklistEntrada: Record<string, ChecklistStatus> = {};
  @Input() checklistRetorno: Record<string, ChecklistStatus> = {};
  /** Tipos marcados; o motorista pode escolher mais de um. */
  @Input() tiposDefeito: TipoDefeito[] = [];
  @Input() descricaoDefeito = '';

  /** Emite o tipo clicado para marcar ou desmarcar. */
  @Output() tipoDefeitoToggle = new EventEmitter<TipoDefeito>();
  @Output() descricaoDefeitoChange = new EventEmitter<string>();

  readonly tipos = TIPOS_DEFEITO;

  private calcularDefeitos(): DefeitoItem[] {
    const itens: DefeitoItem[] = [];
    const jaAdicionados = new Set<string>();

    for (const id of Object.keys(this.checklistEntrada)) {
      if (this.checklistEntrada[id] === 'defeito') {
        itens.push({
          id,
          label: perguntaChecklist(id)?.pergunta ?? id,
          icon: perguntaChecklist(id)?.icone ?? '⚠️',
          origem: 'entrada',
        });
        jaAdicionados.add(id);
      }
    }

    for (const id of Object.keys(this.checklistRetorno)) {
      if (this.checklistRetorno[id] === 'defeito' && !jaAdicionados.has(id)) {
        itens.push({
          id,
          label: perguntaChecklist(id)?.pergunta ?? id,
          icon: perguntaChecklist(id)?.icone ?? '⚠️',
          origem: 'retorno',
        });
      }
    }

    return itens;
  }

  get defeitos(): DefeitoItem[] {
    return this.calcularDefeitos();
  }

  get hasDefeitos(): boolean {
    return this.defeitos.length > 0;
  }

  selecionarTipo(id: TipoDefeito) {
    this.tipoDefeitoToggle.emit(id);
  }

  onDescricaoChange(valor: string) {
    this.descricaoDefeitoChange.emit(valor);
  }
}
