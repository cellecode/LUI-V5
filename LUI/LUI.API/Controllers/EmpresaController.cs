using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Dados da empresa. Le: qualquer perfil (aparecem nos documentos de todos). Edita: so o administrador.
    [Route("api/empresa")]
    [ApiController]
    [Authorize]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _service;

        public EmpresaController(IEmpresaService service)
        {
            _service = service;
        }

        // GET /api/empresa  (campos vazios enquanto nao cadastrada)
        [HttpGet]
        public async Task<IActionResult> Obter() => Ok(await _service.Obter());

        // PATCH /api/empresa  { nome, cnpj, endereco, telefone, email }  ou  { logo }
        [HttpPatch]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Alterar([FromBody] EmpresaParcialDTO dto) =>
            Ok(await _service.Alterar(dto));
    }
}
