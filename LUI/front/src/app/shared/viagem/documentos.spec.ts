import { Viagem } from '../../core/models';
import { esc } from './relatorio-pdf';
import { nomeArquivoRequerimento, numeroRequerimento } from './requerimento';

describe('documentos da viagem', () => {
  it('esc escapa todo HTML vindo do usuário', () => {
    expect(esc(`<img src=x onerror="alert('x')">&`)).toBe(
      '&lt;img src=x onerror=&quot;alert(&#39;x&#39;)&quot;&gt;&amp;',
    );
    expect(esc(null)).toBe('');
  });

  it('número e nome do arquivo do requerimento são estáveis', () => {
    const v = {
      id: 'v-04afc4ab-edbf-45a7',
      placa: 'AAA1234',
      fim: '2026-12-17T10:00:00Z',
    } as Viagem;
    expect(numeroRequerimento(v)).toBe('RM-2026-04AFC4');
    expect(nomeArquivoRequerimento(v)).toBe('requerimento-manutencao-AAA1234-2026-12-17');
  });
});
