import { EventoPontos } from '../models';
import { defeitosNovosNaVolta, faixaTop, montarRanking, pontosDaJornada } from './pontuacao';

// Horários locais, como o app calcula sem internet (o motorista está no Brasil).
const em = (h: number, m = 0, dia = 18) => new Date(2026, 11, dia, h, m).toISOString();

describe('pontosDaJornada (cálculo offline, mesmas regras da API)', () => {
  const base = { horario: '06:00', horarioRetorno: '12:00', entrada: {}, retorno: {} };

  it('jornada no horário e sem defeito novo rende os 4 pontos (370)', () => {
    const r = pontosDaJornada({ ...base, iniciadaEm: em(6, 5), finalizadaEm: em(12, 10) });
    expect(r.map((g) => g.regra)).toEqual([
      'jornada-concluida',
      'saida-no-horario',
      'retorno-no-horario',
      'retorno-sem-novo-defeito',
    ]);
    expect(r.reduce((s, g) => s + g.pontos, 0)).toBe(370);
  });

  it('passou da tolerância de 10 minutos na saída e na volta: só conclusão e cuidado', () => {
    const r = pontosDaJornada({ ...base, iniciadaEm: em(6, 11), finalizadaEm: em(12, 11) });
    expect(r.map((g) => g.regra)).toEqual(['jornada-concluida', 'retorno-sem-novo-defeito']);
  });

  it('turno que vira a noite: a volta prevista é no dia seguinte', () => {
    const r = pontosDaJornada({
      ...base,
      horario: '22:00',
      horarioRetorno: '06:00',
      iniciadaEm: em(22, 0),
      finalizadaEm: em(5, 50, 19),
    });
    expect(r.some((g) => g.regra === 'retorno-no-horario')).toBe(true);
  });

  it('defeito que já existia na saída não tira o ponto de cuidado; defeito novo tira', () => {
    expect(defeitosNovosNaVolta({ freios: 'defeito' }, { freios: 'defeito' })).toEqual([]);
    expect(defeitosNovosNaVolta({ freios: 'ok' }, { freios: 'defeito', setas: 'ok' })).toEqual([
      'freios',
    ]);
    const r = pontosDaJornada({
      ...base,
      iniciadaEm: em(6),
      finalizadaEm: em(12),
      retorno: { freios: 'defeito' },
    });
    expect(r.some((g) => g.regra === 'retorno-sem-novo-defeito')).toBe(false);
  });

  it('horário inválido na escala não dá ponto de horário', () => {
    const r = pontosDaJornada({
      ...base,
      horario: 'xx',
      horarioRetorno: '',
      iniciadaEm: em(6),
      finalizadaEm: em(12),
    });
    expect(r.map((g) => g.regra)).toEqual(['jornada-concluida', 'retorno-sem-novo-defeito']);
  });
});

describe('montarRanking', () => {
  const p = (matricula: string, nome: string) => ({ matricula, nome, foto: null });
  const ev = (matricula: string, pontos: number, iso: string): EventoPontos =>
    ({ matricula, pontos, em: iso }) as EventoPontos;

  it('ordena por pontos e desempata por quem chegou primeiro', () => {
    const r = montarRanking(
      [p('a', 'Ana'), p('b', 'Bia'), p('c', 'Caio')],
      [ev('a', 100, em(9)), ev('b', 100, em(8)), ev('c', 300, em(10))],
      '2026-12',
      'a',
      new Date(2026, 11, 18, 12),
    );
    expect(r.map((x) => [x.nome, x.posicao])).toEqual([
      ['Caio', 1],
      ['Bia', 2],
      ['Ana', 3],
    ]);
    expect(r.find((x) => x.eu)?.nome).toBe('Ana');
    expect(r[0]!.pontosHoje).toBe(300);
  });

  it('ignora pontos de outros meses', () => {
    const r = montarRanking(
      [p('a', 'Ana')],
      [ev('a', 50, em(9, 0, 1).replace('2026-12', '2026-11'))],
      '2026-12',
      'a',
    );
    expect(r[0]!.pontos).toBe(0);
  });
});

describe('faixaTop', () => {
  it.each([
    [1, 'Top 1', 'ouro'],
    [2, 'Top 2', 'prata'],
    [3, 'Top 3', 'bronze'],
    [4, 'Top 10', null],
    [26, 'Top 50', null],
    [100, 'Top 100', null],
  ])('posição %i → %s', (pos, rotulo, medalha) => {
    expect(faixaTop(pos, 10)).toEqual({ rotulo, medalha });
  });

  it('sem pontos ou fora do top 100 não tem selo', () => {
    expect(faixaTop(1, 0)).toBeNull();
    expect(faixaTop(101, 10)).toBeNull();
    expect(faixaTop(null, 10)).toBeNull();
  });
});
