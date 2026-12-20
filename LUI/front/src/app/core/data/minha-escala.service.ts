import { Injectable, computed, inject } from '@angular/core';
import { AuthService } from '../auth/auth.service';
import { Escala, LinhaEscala, NovaJornada, TipoVeiculo } from '../models';
import { EscalasService } from './escalas.service';
import { mesmoCondutor } from './escala-motorista';

export interface MinhaLinha {
  escala: Escala;
  indice: number;
  linha: LinhaEscala;
}

const hoje = () => {
  const d = new Date();
  const p = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`;
};

/**
 * A linha é deste motorista? Pela chave (id do usuário). Só linhas antigas, que não
 * foram ligadas a um motorista, ainda são comparadas pelo nome.
 */
export function ehMinhaLinha(
  linha: LinhaEscala,
  usuarioId: number | string,
  nome: string,
): boolean {
  // Compara como texto: o id pode vir como número (API) ou texto (sessão antiga salva).
  if (linha.condutorId != null) return String(linha.condutorId) === String(usuarioId);
  return mesmoCondutor(linha.condutor, nome);
}

/**
 * Linha do motorista na escala publicada: a de hoje; se não houver, a próxima.
 * Escalas de dias anteriores não contam.
 */
export function encontrarMinhaLinha(
  escalas: Escala[],
  usuarioId: string | number,
  nome: string,
): MinhaLinha | null {
  if (!usuarioId) return null;
  const dia = hoje();
  const candidatas = escalas
    .filter((e) => e.status === 'publicada' && e.data >= dia)
    .flatMap((escala) =>
      escala.linhas
        .map((linha, indice) => ({ escala, indice, linha }))
        .filter((m) => ehMinhaLinha(m.linha, usuarioId, nome)),
    )
    .sort(
      (x, y) =>
        x.escala.data.localeCompare(y.escala.data) ||
        (x.linha.saida || '').localeCompare(y.linha.saida || ''),
    );
  return candidatas[0] ?? null;
}

function tipoDoVeiculo(texto: string): TipoVeiculo {
  const t = texto.toLowerCase();
  if (t.includes('toco')) return 'Toco';
  if (t.includes('agilix')) return 'Agilix';
  return 'Truck';
}

/** Missão do motorista montada a partir da escala publicada pelo tráfego. */
@Injectable({ providedIn: 'root' })
export class MinhaEscalaService {
  private readonly auth = inject(AuthService);
  readonly escalas = inject(EscalasService);

  readonly atual = computed(() =>
    encontrarMinhaLinha(
      this.escalas.itens(),
      this.auth.usuario()?.id ?? '',
      this.auth.usuario()?.nome ?? '',
    ),
  );

  /** Textos prontos para a tela (caminhão, rota, turno, horário). */
  readonly missao = computed(() => {
    const m = this.atual();
    if (!m) return null;
    const { escala, linha } = m;
    const [a, mes, d] = escala.data.split('-');
    return {
      data: `${d}/${mes}/${a}`,
      ehHoje: escala.data === hoje(),
      turno: escala.turno,
      placa: linha.placa.toUpperCase(),
      tipoVeiculo: linha.tipoVeiculo || 'Veículo',
      veiculo: [linha.placa.toUpperCase(), linha.tipoVeiculo].filter(Boolean).join(' · '),
      // A rota é o Setor da escala; o caminhão, a Placa (o motorista não edita nenhum dos dois).
      rota: linha.setor || 'Rota não informada',
      horario:
        linha.saida && linha.chegada
          ? `${linha.saida} às ${linha.chegada}`
          : linha.saida || linha.chegada || 'Horário não informado',
      fiscal: linha.fiscal,
    };
  });

  /** Dados do check-in, vindos da linha da escala. */
  readonly novaJornada = computed((): NovaJornada | null => {
    const m = this.atual();
    if (!m) return null;
    const { linha } = m;
    return {
      placa: linha.placa.toUpperCase(),
      tipoVeiculo: tipoDoVeiculo(linha.tipoVeiculo),
      rota: linha.setor,
      horario: linha.saida,
      horarioRetorno: linha.chegada,
    };
  });

  carregar(): void {
    this.escalas.carregar();
  }
}
