import { lerNumero } from './comum';

describe('lerNumero', () => {
  it.each([
    ['1.234,56', 1234.56],
    ['1234.56', 1234.56],
    ['  12 ', 12],
    ['0,5', 0.5],
  ])('%j → %d', (texto, esperado) => expect(lerNumero(texto)).toBe(esperado));

  it('vazio é null e texto inválido é NaN', () => {
    expect(lerNumero('   ')).toBeNull();
    expect(lerNumero('abc')).toBeNaN();
  });
});
