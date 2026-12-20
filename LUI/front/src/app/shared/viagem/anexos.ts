/** Anexos da viagem: fotos dos pontos de coleta e o comprovante do bafômetro (foto ou PDF). */

/** O anexo é um PDF? (URL do armazenamento terminada em .pdf, ou data URL de PDF.) */
export function ehAnexoPdf(url: string): boolean {
  return url.startsWith('data:application/pdf') || /\.pdf(?:[?#].*)?$/i.test(url);
}

/**
 * Nome para baixar o anexo quando ele é uma data URL (o navegador não abre data URL em outra aba).
 * Com URL comum, abre direto e não precisa de nome.
 */
export function nomeParaBaixar(url: string, legenda: string): string | null {
  if (!url.startsWith('data:')) return null;
  const base = legenda
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/[^\w]+/g, '-')
    .toLowerCase();
  return `${base || 'anexo'}.${ehAnexoPdf(url) ? 'pdf' : 'jpg'}`;
}
