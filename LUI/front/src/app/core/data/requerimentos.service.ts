import { Injectable } from '@angular/core';
import { Viagem } from '../models';
import { ColecaoStore } from './colecao.store';

/**
 * Requerimentos de manutenção enviados pelos motoristas ao fim da jornada:
 * viagens com defeito no checklist ou requerimento preenchido (sem as fotos).
 */
@Injectable({ providedIn: 'root' })
export class RequerimentosService extends ColecaoStore<Viagem> {
  protected readonly recurso = 'requerimentos-manutencao';
}
