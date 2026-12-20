import { ehAnexoPdf, nomeParaBaixar } from './anexos';

describe('ehAnexoPdf', () => {
  it('reconhece PDF no armazenamento e em data URL', () => {
    expect(ehAnexoPdf('https://pub-1.r2.dev/viagens/v-1/bafometro-abc.pdf')).toBe(true);
    expect(ehAnexoPdf('https://pub-1.r2.dev/viagens/v-1/bafometro-abc.PDF?v=1')).toBe(true);
    expect(ehAnexoPdf('data:application/pdf;base64,JVBERi0=')).toBe(true);
  });

  it('fotos não são PDF', () => {
    expect(ehAnexoPdf('https://pub-1.r2.dev/viagens/v-1/f-1-abc.jpg')).toBe(false);
    expect(ehAnexoPdf('data:image/jpeg;base64,/9j/')).toBe(false);
    expect(ehAnexoPdf('https://pub-1.r2.dev/pdf/f-1.jpg')).toBe(false);
  });
});

describe('nomeParaBaixar', () => {
  it('só dá nome para data URL', () => {
    expect(nomeParaBaixar('https://pub-1.r2.dev/a.pdf', 'Comprovante')).toBeNull();
    expect(nomeParaBaixar('data:application/pdf;base64,JVBERi0=', 'Comprovante do bafômetro')).toBe(
      'comprovante-do-bafometro.pdf',
    );
    expect(nomeParaBaixar('data:image/jpeg;base64,/9j/', '')).toBe('anexo.jpg');
  });
});
