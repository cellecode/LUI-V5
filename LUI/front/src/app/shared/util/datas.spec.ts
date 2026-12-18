import { dataLocal, normalizar } from './datas';

describe('datas', () => {
  it('normalizar tira acento, caixa e espaços das pontas', () => {
    expect(normalizar('  Ação ÉRICA ')).toBe('acao erica');
  });

  it('dataLocal não desloca o dia por causa do fuso', () => {
    const d = dataLocal('2026-12-01');
    expect([d.getFullYear(), d.getMonth(), d.getDate()]).toEqual([2026, 11, 1]);
  });
});
