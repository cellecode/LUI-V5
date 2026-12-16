using LUI.API.DTOs;

namespace LUI.API.Services
{
    // Registros mensais da administracao: custos/avarias e horas extras.
    // (O calculo de produtividade GET /indicadores/produtividade entra aqui quando as viagens existirem.)
    public interface IIndicadorService
    {
        // ---- custos e avarias ----
        Task<List<RegistroCustoDTO>> ListarCustos();
        Task<RegistroCustoDTO> ObterCusto(string mes);
        Task<RegistroCustoDTO> CriarCusto(CustoCriacaoDTO dto);
        Task<RegistroCustoDTO> SalvarCusto(string mes, CustoEntradaDTO dto);   // cria ou substitui
        Task RemoverCusto(string mes);

        // ---- horas extras ----
        Task<List<RegistroHorasExtrasDTO>> ListarHorasExtras();
        Task<RegistroHorasExtrasDTO> ObterHorasExtras(string mes);
        Task<RegistroHorasExtrasDTO> CriarHorasExtras(HorasExtrasCriacaoDTO dto);
        Task<RegistroHorasExtrasDTO> SalvarHorasExtras(string mes, HorasExtrasEntradaDTO dto);   // cria ou substitui
        Task RemoverHorasExtras(string mes);
    }
}
