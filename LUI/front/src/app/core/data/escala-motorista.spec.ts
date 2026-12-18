import { MAX_AGENTES, limparAgentes, mesmoCondutor } from './escala-motorista';

describe('mesmoCondutor', () => {
  it('aceita nome abreviado, sem acento e sem diferença de caixa', () => {
    expect(mesmoCondutor('JOSENILDO SILVA', 'Josenildo Santos Silva')).toBe(true);
    expect(mesmoCondutor('José', 'jose da silva')).toBe(true);
  });

  it('nomes diferentes ou vazios não batem', () => {
    expect(mesmoCondutor('Kelvin Martinez', 'Josenildo Silva')).toBe(false);
    expect(mesmoCondutor('', 'Josenildo')).toBe(false);
  });
});

describe('limparAgentes', () => {
  it('tira vazios e repetidos (sem acento/caixa) e junta espaços', () => {
    expect(limparAgentes(['  José  Gomez ', 'jose gomez', '', 3, 'Ana'])).toEqual([
      'José Gomez',
      'Ana',
    ]);
  });

  it('limita a quantidade e ignora o que não é lista', () => {
    expect(limparAgentes(Array.from({ length: 15 }, (_, i) => `Agente ${i}`))).toHaveLength(
      MAX_AGENTES,
    );
    expect(limparAgentes('Ana')).toEqual([]);
  });
});
