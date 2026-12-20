using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorId(int id) =>
            await _context.Usuarios.FindAsync(id);

        public async Task<Usuario?> BuscarPorMatricula(string matricula) =>
            await _context.Usuarios.FirstOrDefaultAsync(u => u.Matricula.ToLower() == matricula.ToLower());

        public async Task<List<Usuario>> ListarFuncionarios() =>
            await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Perfil != Perfis.Administrador)
                .OrderBy(u => u.Nome)
                .ToListAsync();

        public async Task<bool> ExisteMatricula(string matricula, int? ignorarId = null) =>
            await _context.Usuarios.AnyAsync(u => u.Matricula.ToLower() == matricula.ToLower() && u.Id != ignorarId);

        public async Task<bool> ExisteCpf(string cpf, int? ignorarId = null) =>
            await _context.Usuarios.AnyAsync(u => u.Cpf == cpf && u.Id != ignorarId);

        public async Task Adicionar(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        // As entidades buscadas acima sao "rastreadas" pelo EF: basta alterar e salvar.
        public async Task Salvar() => await _context.SaveChangesAsync();

        public async Task<List<Usuario>> ListarMotoristasAtivos() =>
            await _context.Usuarios.AsNoTracking()
                .Where(u => u.Perfil == Perfis.Motorista && u.Ativo)
                .OrderBy(u => u.Nome)
                .ToListAsync();

        public async Task<List<Usuario>> BuscarPorIds(IEnumerable<int> ids)
        {
            var lista = ids.Distinct().ToList();
            return await _context.Usuarios.AsNoTracking().Where(u => lista.Contains(u.Id)).ToListAsync();
        }
    }
}
