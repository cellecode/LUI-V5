import { Injectable } from '@angular/core';
import { Operacao } from '../models';
import { ColecaoStore } from './colecao.store';

@Injectable({ providedIn: 'root' })
export class OperacoesService extends ColecaoStore<Operacao> {
  protected readonly recurso = 'operacoes';

  /**
   * A jornada é do motorista: o tráfego só a acompanha. A única ação possível é marcar
   * como atendido o chamado (acidente ou atraso) que o motorista enviou.
   */
  atenderChamado(o: Operacao): Promise<Operacao> {
    return this.atualizarOtimista(
      o.id,
      { alerta: null },
      o.alerta === 'acidente'
        ? 'Chamado de acidente atendido. +200 pontos no ranking.'
        : 'Chamado atendido.',
    );
  }
}
