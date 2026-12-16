import { HttpClient } from '@angular/common/http';
import { Injectable, WritableSignal, inject, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth/auth.service';
import { RankingMes, SetorRanking } from '../models';
import { EstadoCarga } from './colecao.store';
import { mensagemDeErro } from './erros';
import { mesDe } from './pontuacao';
import { RegistroEstadoService } from './registro-estado.service';

type PorSetor<T> = Record<SetorRanking, T>;

/**
 * Rankings "Melhores do mês". A API só entrega o ranking do setor do usuário
 * (o administrador recebe os dois). O último ranking recebido fica guardado no
 * aparelho para aparecer também sem internet.
 */
@Injectable({ providedIn: 'root' })
export class RankingService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  readonly rankings = signal<PorSetor<RankingMes | null>>({ motoristas: null, trafego: null });
  readonly estado = signal<PorSetor<EstadoCarga>>({ motoristas: 'ocioso', trafego: 'ocioso' });
  readonly erro = signal<PorSetor<string | null>>({ motoristas: null, trafego: null });

  constructor() {
    inject(RegistroEstadoService).registrar(() => {
      this.rankings.set({ motoristas: null, trafego: null });
      this.estado.set({ motoristas: 'ocioso', trafego: 'ocioso' });
      this.erro.set({ motoristas: null, trafego: null });
    });
  }

  carregar(setor: SetorRanking): void {
    if (this.estado()[setor] !== 'pronto') this.definir(this.estado, setor, 'carregando');
    this.http.get<RankingMes>(`${environment.apiUrl}/ranking/${setor}`).subscribe({
      next: (r) => {
        this.definir(this.rankings, setor, r);
        this.definir(this.estado, setor, 'pronto');
        this.definir(this.erro, setor, null);
        this.guardar(r);
      },
      error: (e: unknown) => {
        const salvo = this.lerSalvo(setor);
        if (salvo) {
          this.definir(this.rankings, setor, salvo);
          this.definir(this.estado, setor, 'pronto');
          return;
        }
        if (this.estado()[setor] === 'pronto') return;
        this.definir(this.erro, setor, mensagemDeErro(e, 'Não foi possível carregar o ranking.'));
        this.definir(this.estado, setor, 'erro');
      },
    });
  }

  private definir<T>(alvo: WritableSignal<PorSetor<T>>, setor: SetorRanking, valor: T): void {
    alvo.update((atual) => ({ ...atual, [setor]: valor }));
  }

  private chave(setor: SetorRanking): string {
    return `lui.ranking.${setor}.${this.auth.usuario()?.matricula ?? ''}`;
  }

  private guardar(r: RankingMes): void {
    try {
      localStorage.setItem(this.chave(r.setor), JSON.stringify(r));
    } catch {
      // sem espaço: o ranking só não fica disponível offline
    }
  }

  /** Ranking salvo, só se ainda for do mês atual (no mês novo ele recomeça do zero). */
  private lerSalvo(setor: SetorRanking): RankingMes | null {
    try {
      const bruto = localStorage.getItem(this.chave(setor));
      const r = bruto ? (JSON.parse(bruto) as RankingMes) : null;
      return r && r.mes === mesDe(new Date()) ? r : null;
    } catch {
      return null;
    }
  }
}
