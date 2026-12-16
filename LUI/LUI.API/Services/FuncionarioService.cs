using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    // Cadastro de funcionarios feito pelo administrador.
    public class FuncionarioService : IFuncionarioService
    {
        private readonly IUsuarioRepository _repository;

        public FuncionarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FuncionarioDTO>> Listar() =>
            (await _repository.ListarFuncionarios()).Select(u => u.ParaFuncionarioDto()).ToList();

        public async Task<FuncionarioDTO> Obter(int id) =>
            (await BuscarFuncionario(id)).ParaFuncionarioDto();

        public async Task<FuncionarioDTO> Cadastrar(NovoFuncionarioDTO dto)
        {
            var matricula = dto.Matricula.Trim();
            var cpf = Cpf.SomenteDigitos(dto.Cpf);

            if (await _repository.ExisteMatricula(matricula))
                throw new ConflitoException("Já existe um funcionário com esta matrícula.");
            if (await _repository.ExisteCpf(cpf))
                throw new ConflitoException("Já existe um funcionário com este CPF.");

            var usuario = new Usuario
            {
                Matricula = matricula,
                Nome = dto.Nome.Trim(),
                Cpf = cpf,
                Perfil = dto.Setor,
                Cargo = Perfis.Rotulo(dto.Setor),
                SenhaHash = string.Empty,     // a senha so nasce no primeiro acesso, escolhida pelo funcionario
                PrimeiroAcesso = true,
                Ativo = true
            };

            await _repository.Adicionar(usuario);
            return usuario.ParaFuncionarioDto();
        }

        public async Task<FuncionarioDTO> Atualizar(int id, AtualizarFuncionarioDTO dto)
        {
            var usuario = await BuscarFuncionario(id);
            var matricula = dto.Matricula.Trim();

            if (await _repository.ExisteMatricula(matricula, id))
                throw new ConflitoException("Já existe um funcionário com esta matrícula.");

            // O perfil esta dentro do token: se mudou, as sessoes abertas precisam ser refeitas.
            if (usuario.Perfil != dto.Setor)
            {
                usuario.Perfil = dto.Setor;
                usuario.Cargo = Perfis.Rotulo(dto.Setor);
                usuario.VersaoToken++;
            }

            usuario.Nome = dto.Nome.Trim();
            usuario.Matricula = matricula;

            await _repository.Salvar();
            return usuario.ParaFuncionarioDto();
        }

        public async Task<FuncionarioDTO> DefinirAtivo(int id, bool ativo)
        {
            var usuario = await BuscarFuncionario(id);
            usuario.Ativo = ativo;

            // Bloquear derruba as sessoes abertas e elas nao voltam se o acesso for liberado depois.
            if (!ativo) usuario.VersaoToken++;

            await _repository.Salvar();
            return usuario.ParaFuncionarioDto();
        }

        // O administrador NUNCA define a senha de ninguem. Ele so devolve o funcionario ao
        // primeiro acesso: o hash e apagado e o funcionario escolhe uma senha nova.
        public async Task RedefinirAcesso(int id)
        {
            var usuario = await BuscarFuncionario(id);

            if (string.IsNullOrEmpty(usuario.Cpf))
                throw new RegraNegocioException("Este funcionário não tem CPF cadastrado para o primeiro acesso.");

            usuario.SenhaHash = string.Empty;
            usuario.PrimeiroAcesso = true;
            usuario.VersaoToken++;

            await _repository.Salvar();
        }

        public async Task Remover(int id)
        {
            var usuario = await BuscarFuncionario(id);

            // Quando existirem jornadas e viagens ligadas ao usuario, a exclusao passa a
            // responder 409 e o caminho correto e desativar (ver DefinirAtivo).
            await _repository.Remover(usuario);
        }

        // O administrador nao aparece na tela de funcionarios, entao tambem nao e editavel por ela.
        private async Task<Usuario> BuscarFuncionario(int id)
        {
            var usuario = await _repository.BuscarPorId(id);
            if (usuario == null || usuario.Perfil == Perfis.Administrador)
                throw new NaoEncontradoException("Funcionário não encontrado.");

            return usuario;
        }
    }
}
