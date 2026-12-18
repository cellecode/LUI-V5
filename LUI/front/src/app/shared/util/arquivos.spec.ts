import { montarCsv } from './arquivos';

describe('montarCsv', () => {
  it('usa ";" e quebra de linha do Windows, com aspas só quando precisa', () => {
    expect(
      montarCsv(
        ['Placa', 'Obs'],
        [
          ['AAA1234', 'tudo ok'],
          ['BBB', 'a;b "x"'],
        ],
      ),
    ).toBe('Placa;Obs\r\nAAA1234;tudo ok\r\nBBB;"a;b ""x"""');
  });

  it.each(['=1+1', '+SOMA(A1)', '-2+3', '@cmd', '\tx'])(
    'neutraliza fórmula vinda do usuário: %j',
    (texto) => {
      const linha = montarCsv(['c'], [[texto]]).split('\r\n')[1]!;
      expect(linha.replace(/^"/, '').startsWith("'")).toBe(true);
    },
  );

  it('números negativos continuam números', () => {
    expect(montarCsv(['n'], [[-5], [12.5]])).toBe('n\r\n-5\r\n12.5');
  });
});
