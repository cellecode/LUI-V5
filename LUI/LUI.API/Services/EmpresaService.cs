using System.ComponentModel.DataAnnotations;
using LUI.API.Armazenamento;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.API.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaRepository _repository;
        private readonly IArmazenamentoImagens _imagens;
        private static readonly EmailAddressAttribute ValidadorEmail = new();

        public EmpresaService(IEmpresaRepository repository, IArmazenamentoImagens imagens)
        {
            _repository = repository;
            _imagens = imagens;
        }

        public async Task<EmpresaDTO> Obter() => (await _repository.Obter()).ParaDto();

        // PATCH parcial: aplica so o que veio. O registro e criado no primeiro salvamento.
        public async Task<EmpresaDTO> Alterar(EmpresaParcialDTO dto)
        {
            var empresa = await _repository.Obter();
            var nova = empresa == null;
            empresa ??= new Empresa();

            if (dto.Nome != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Nome))
                    throw new RegraNegocioException("O nome da empresa é obrigatório.");
                empresa.Nome = dto.Nome.Trim();
            }

            if (dto.Cnpj != null)
            {
                var cnpj = Utilitarios.Cnpj.SomenteDigitos(dto.Cnpj);
                if (!Utilitarios.Cnpj.EhValido(cnpj))
                    throw new RegraNegocioException("CNPJ inválido.");
                empresa.Cnpj = cnpj;
            }

            if (dto.Endereco != null) empresa.Endereco = dto.Endereco.Trim();
            if (dto.Telefone != null) empresa.Telefone = dto.Telefone.Trim();

            if (dto.Email != null)
            {
                var email = dto.Email.Trim();
                if (email.Length > 0 && !ValidadorEmail.IsValid(email))
                    throw new RegraNegocioException("E-mail inválido.");
                empresa.Email = email;
            }

            string? logoAntiga = null;
            if (dto.LogoInformada)
            {
                if (dto.Logo != null && !Utilitarios.ImagemDataUrl.EhDataUrl(dto.Logo))
                    throw new RegraNegocioException("A logo deve ser uma imagem.");
                // A imagem vai para o armazenamento; o banco guarda so a URL.
                logoAntiga = empresa.Logo;
                empresa.Logo = dto.Logo == null ? null : await _imagens.Guardar(dto.Logo, "empresa", "logo");
            }

            // Nome e CNPJ identificam a empresa nos documentos: sem eles o cadastro nao vale.
            if (string.IsNullOrEmpty(empresa.Nome) || string.IsNullOrEmpty(empresa.Cnpj))
                throw new RegraNegocioException("Informe o nome e o CNPJ da empresa.");

            empresa.AtualizadaEm = DateTime.UtcNow;

            if (nova) await _repository.Adicionar(empresa);
            else await _repository.Salvar();

            // So apaga a logo antiga depois que a nova foi salva.
            if (dto.LogoInformada) await _imagens.Remover(logoAntiga);

            return empresa.ParaDto();
        }
    }
}
