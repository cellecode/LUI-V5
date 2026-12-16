import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { MAX_AGENTES, MAX_NOME_AGENTE } from '../../../../core/data/escala-motorista';
import { JornadaService } from '../../../../core/data/jornada.service';
import { IconeMotorista } from '../../../componentes/icone/icone.component';

/**
 * "Equipe da coleta", na etapa de check-in: o motorista digita o nome dos agentes que estão
 * com ele hoje. Não vem da escala; vale só para esta viagem e sai no documento do histórico.
 */
@Component({
  selector: 'lui-equipe-coleta',
  standalone: true,
  imports: [IconeMotorista],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './equipe-coleta.component.html',
  styleUrl: './equipe-coleta.component.scss',
})
export class EquipeColeta {
  private static seq = 0;
  protected readonly idCampo = `novo-agente-${++EquipeColeta.seq}`;
  private readonly jornada = inject(JornadaService);

  protected readonly max = MAX_AGENTES;
  protected readonly maxNome = MAX_NOME_AGENTE;

  /** Lista em edição (começa com o que está salvo na escala). */
  protected readonly agentes = signal<string[]>([]);
  protected readonly novo = signal('');

  private readonly salvos = this.jornada.equipe;
  protected readonly alterado = computed(
    () => JSON.stringify(this.agentes()) !== JSON.stringify(this.salvos()),
  );

  constructor() {
    // Ao salvar (ou trocar de usuário) a edição volta a refletir o que está gravado.
    effect(() => this.agentes.set([...this.salvos()]));
  }

  protected adicionar(): void {
    const nome = this.novo().trim().replace(/\s+/g, ' ');
    if (!nome || this.agentes().length >= this.max) return;
    const repetido = this.agentes().some((a) => a.toLowerCase() === nome.toLowerCase());
    if (!repetido) this.agentes.update((l) => [...l, nome]);
    this.novo.set('');
  }

  protected remover(i: number): void {
    this.agentes.update((l) => l.filter((_, j) => j !== i));
  }

  protected aoDigitar(evento: Event): void {
    this.novo.set((evento.target as HTMLInputElement).value);
  }

  protected salvar(): void {
    // Nome digitado e não adicionado também entra.
    if (this.novo().trim()) this.adicionar();
    this.jornada.definirEquipe(this.agentes());
  }
}
