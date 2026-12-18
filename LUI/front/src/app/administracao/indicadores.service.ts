import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment';
import { EstadoCarga } from '../core/data/colecao.store';
import { mensagemDeErro } from '../core/data/erros';
import { IndicadorMensal, RegistroCustoMensal, RegistroHorasExtrasMensal } from '../core/models';
import { ToastService } from '../core/ui/toast.service';
import { RegistroEstadoService } from '../core/data/registro-estado.service';

/**
 * Setores sugeridos para horas extras. Começa vazio: os setores aparecem conforme a
 * administração registra horas (ou podem vir de um cadastro de setores no back-end).
 */
export const SETORES_HORAS_EXTRAS: string[] = [];

const MESES_CURTOS = [
  'Jan',
  'Fev',
  'Mar',
  'Abr',
  'Mai',
  'Jun',
  'Jul',
  'Ago',
  'Set',
  'Out',
  'Nov',
  'Dez',
];
const MESES_LONGOS = [
  'janeiro',
  'fevereiro',
  'março',
  'abril',
  'maio',
  'junho',
  'julho',
  'agosto',
  'setembro',
  'outubro',
  'novembro',
  'dezembro',
];

/** "2026-03" → "Mar/26" (rótulo do eixo dos gráficos). */
export function mesCurto(mes: string): string {
  const [a, m] = mes.split('-');
  return `${MESES_CURTOS[+m - 1]}/${a.slice(2)}`;
}

/** "2026-03" → "março de 2026". */
export function mesLongo(mes: string): string {
  const [a, m] = mes.split('-');
  return `${MESES_LONGOS[+m - 1]} de ${a}`;
}

/** "2026-03" → "Março". */
export function nomeDoMes(mes: string): string {
  const nome = MESES_LONGOS[+mes.split('-')[1] - 1] ?? '';
  return nome.charAt(0).toUpperCase() + nome.slice(1);
}

/**
 * Base dos gráficos da administração: avarias/custos e horas extras registrados mês a mês
 * na página "Custos e horas extras". Nada aqui é inventado: sem registro, o gráfico fica vazio.
 */
@Injectable({ providedIn: 'root' })
export class IndicadoresService {
  private readonly http = inject(HttpClient);
  private readonly toast = inject(ToastService);
  private readonly url = environment.apiUrl;

  readonly custos = signal<RegistroCustoMensal[]>([]);
  readonly horasExtras = signal<RegistroHorasExtrasMensal[]>([]);
  readonly estado = signal<EstadoCarga>('ocioso');
  readonly erro = signal<string | null>(null);

  constructor() {
    // Ao sair da conta, nada fica em memória para o próximo usuário.
    inject(RegistroEstadoService).registrar(() => {
      this.custos.set([]);
      this.horasExtras.set([]);
      this.estado.set('ocioso');
      this.produtividade.set([]);
      this.estadoProdutividade.set('ocioso');
    });
  }

  /** Setores já usados nos registros, mais os sugeridos. */
  readonly setores = computed(() => {
    const usados = this.horasExtras().flatMap((r) => Object.keys(r.setores));
    return [...new Set([...SETORES_HORAS_EXTRAS, ...usados])];
  });

  async carregar(): Promise<void> {
    if (this.estado() === 'carregando') return;
    if (this.estado() !== 'pronto') this.estado.set('carregando');
    this.erro.set(null);
    try {
      const [custos, horas] = await Promise.all([
        firstValueFrom(this.http.get<RegistroCustoMensal[]>(`${this.url}/custos-avarias`)),
        firstValueFrom(this.http.get<RegistroHorasExtrasMensal[]>(`${this.url}/horas-extras`)),
      ]);
      this.custos.set(custos);
      this.horasExtras.set(horas);
      this.estado.set('pronto');
    } catch (e) {
      this.erro.set(mensagemDeErro(e, 'Não foi possível carregar os registros.'));
      this.estado.set('erro');
    }
  }

  /** Produtividade consolidada por mês (visão geral). Calculada pelo back-end. */
  readonly produtividade = signal<IndicadorMensal[]>([]);
  readonly estadoProdutividade = signal<EstadoCarga>('ocioso');

  carregarProdutividade(): void {
    if (this.estadoProdutividade() !== 'pronto') this.estadoProdutividade.set('carregando');
    this.http.get<IndicadorMensal[]>(`${this.url}/indicadores/produtividade`).subscribe({
      next: (lista) => {
        this.produtividade.set([...lista].sort((a, b) => a.mes.localeCompare(b.mes)));
        this.estadoProdutividade.set('pronto');
      },
      error: (e: unknown) => {
        this.erro.set(mensagemDeErro(e, 'Não foi possível carregar os indicadores.'));
        this.estadoProdutividade.set('erro');
      },
    });
  }

  async salvarCusto(mes: string, avarias: number, custo: number): Promise<void> {
    try {
      const r = await firstValueFrom(
        this.http.put<RegistroCustoMensal>(`${this.url}/custos-avarias/${mes}`, { avarias, custo }),
      );
      this.custos.update((l) =>
        [...l.filter((x) => x.mes !== mes), r].sort((a, b) => a.mes.localeCompare(b.mes)),
      );
      this.toast.sucesso(`Custos de ${mesLongo(mes)} registrados.`);
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível salvar o registro.'));
      throw e;
    }
  }

  async removerCusto(mes: string): Promise<void> {
    try {
      await firstValueFrom(this.http.delete(`${this.url}/custos-avarias/${mes}`));
      this.custos.update((l) => l.filter((x) => x.mes !== mes));
      this.toast.sucesso(`Registro de ${mesLongo(mes)} excluído.`);
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível excluir o registro.'));
    }
  }

  async salvarHoras(mes: string, setores: Record<string, number>): Promise<void> {
    try {
      const r = await firstValueFrom(
        this.http.put<RegistroHorasExtrasMensal>(`${this.url}/horas-extras/${mes}`, { setores }),
      );
      this.horasExtras.update((l) =>
        [...l.filter((x) => x.mes !== mes), r].sort((a, b) => a.mes.localeCompare(b.mes)),
      );
      this.toast.sucesso(`Horas extras de ${mesLongo(mes)} registradas.`);
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível salvar o registro.'));
      throw e;
    }
  }

  async removerHoras(mes: string): Promise<void> {
    try {
      await firstValueFrom(this.http.delete(`${this.url}/horas-extras/${mes}`));
      this.horasExtras.update((l) => l.filter((x) => x.mes !== mes));
      this.toast.sucesso(`Registro de ${mesLongo(mes)} excluído.`);
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível excluir o registro.'));
    }
  }
}
