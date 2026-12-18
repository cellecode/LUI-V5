import { ICONES, ehNomeIcone } from './catalogo';

describe('catálogo de ícones', () => {
  it('todo ícone do catálogo tem desenho', () => {
    for (const [nome, no] of Object.entries(ICONES)) {
      expect(Array.isArray(no) && no.length > 0, nome).toBe(true);
    }
  });

  it('reconhece só nomes do catálogo', () => {
    expect(ehNomeIcone('Truck')).toBe(true);
    expect(ehNomeIcone('truck')).toBe(false);
    expect(ehNomeIcone('toString')).toBe(false);
  });
});
