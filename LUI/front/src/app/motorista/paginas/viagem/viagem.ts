import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, effect, inject, input, signal, untracked } from '@angular/core';
import { Router } from '@angular/router';
import { mensagemDeErro } from '../../../core/data/erros';
import { JornadaService } from '../../../core/data/jornada.service';
import { Viagem } from '../../../core/models';
import { DocumentoChecklist } from '../../../shared/viagem/documento-checklist';
import { duracaoViagem } from '../../../shared/viagem/relatorio';
import { AcoesViagem } from '../../../shared/viagem/acoes-viagem';
import { IconeMotorista } from '../../componentes/icone/icone.component';

/**
 * Viagem anterior do motorista: o mesmo documento de checklist que o tráfego vê no
 * "Histórico de viagens". A API só devolve viagens do próprio motorista.
 */
@Component({
  selector: 'lui-viagem-motorista',
  standalone: true,
  imports: [DatePipe, DocumentoChecklist, IconeMotorista],
  templateUrl: './viagem.html',
  styleUrl: './viagem.scss',
})
export class ViagemMotorista {
  private readonly router = inject(Router);
  private readonly jornada = inject(JornadaService);
  private readonly acoes = inject(AcoesViagem);

  readonly id = input.required<string>();

  protected readonly viagem = signal<Viagem | null>(null);
  protected readonly estado = signal<'carregando' | 'pronto' | 'nao-encontrada' | 'erro'>(
    'carregando',
  );
  protected readonly erro = signal('');
  protected readonly duracao = duracaoViagem;

  constructor() {
    effect(() => {
      const id = this.id();
      untracked(() => void this.carregar(id));
    });
  }

  protected async carregar(id = this.id()): Promise<void> {
    this.estado.set('carregando');
    try {
      this.viagem.set(await this.jornada.obterViagem(id));
      this.estado.set('pronto');
    } catch (e) {
      if (e instanceof HttpErrorResponse && e.status === 404) this.estado.set('nao-encontrada');
      else {
        this.erro.set(mensagemDeErro(e, 'Não foi possível carregar a viagem.'));
        this.estado.set('erro');
      }
    }
  }

  protected voltar(): void {
    this.router.navigate(['/motorista/perfil']);
  }

  protected baixar(v: Viagem): void {
    void this.acoes.baixar(v);
  }
}
