import { Icone } from '../../../../icones';
import { Component, EventEmitter, Input, Output, computed, inject } from '@angular/core';
import { JornadaService } from '../../../../core/data/jornada.service';
import { MinhaEscalaService } from '../../../../core/data/minha-escala.service';
import { EquipeColeta } from '../equipe-coleta/equipe-coleta.component';
import { CommonModule } from '@angular/common';

interface ResumoItem {
  icon: 'truck' | 'route' | 'users' | 'clock';
  label: string;
  value: string;
}

@Component({
  selector: 'app-step-checkin',
  standalone: true,
  imports: [Icone, CommonModule, EquipeColeta],
  templateUrl: './etapa-checkin.component.html',
  styleUrl: './etapa-checkin.component.scss',
})
export class EtapaCheckin {
  @Input() checkedIn = false;
  @Output() checkedInChange = new EventEmitter<boolean>();

  private readonly minhaEscala = inject(MinhaEscalaService);
  private readonly jornada = inject(JornadaService);
  /** Caminhão e rota vêm só da escala: sem escala publicada, não há como fazer o check-in. */
  protected readonly semEscala = computed(() => !this.minhaEscala.missao());
  protected readonly podeConfirmar = computed(() => !this.semEscala());

  /** Resumo do turno: veículo, rota e turno vêm da escala; a equipe é a que o motorista digitou. */
  readonly resumo = computed<ResumoItem[]>(() => {
    const m = this.minhaEscala.missao();
    const vazio = 'Sem escala';
    const n = this.jornada.equipe().length;
    return [
      { icon: 'truck', label: 'Veículo', value: m?.veiculo ?? vazio },
      { icon: 'route', label: 'Rota', value: m?.rota ?? vazio },
      {
        icon: 'users',
        label: 'Equipe',
        value: n ? `${n} agente${n > 1 ? 's' : ''}` : 'Não informada',
      },
      { icon: 'clock', label: 'Turno', value: m ? `${m.turno} · ${m.horario}` : vazio },
    ];
  });

  constructor() {
    this.minhaEscala.carregar();
  }

  handleCheckin() {
    if (!this.checkedIn && this.podeConfirmar()) {
      this.checkedInChange.emit(true);
    }
  }
}
