export const environment = {
  /**
   * Prefixo de todas as chamadas HTTP à API ASP.NET Core.
   *
   * - Produção: o build do Angular é servido pelo próprio ASP.NET Core (wwwroot), então
   *   '/api' aponta para a mesma origem (sem CORS).
   * - Desenvolvimento: `npm start` repassa '/api' para o Kestrel via proxy.conf.json.
   *
   * Se a API ficar em outro domínio, use a URL completa, ex.: 'https://api.suaempresa.com.br/api'
   * (e libere CORS no ASP.NET Core).
   */
  apiUrl: '/api',
  /** Chave da sessão (token + usuário) no localStorage/sessionStorage. */
  chaveSessao: 'lui.sessao',
};
