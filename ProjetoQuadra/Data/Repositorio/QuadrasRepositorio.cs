using Microsoft.EntityFrameworkCore;
using ProjetoQuadra.Data.Repositorio.Interfaces;
using ProjetoQuadra.Models;

namespace ProjetoQuadra.Data.Repositorio
{
    public class QuadrasRepositorio : IQuadrasRepositorio
    {
        private readonly BancoContexto _bancoContext;

        public QuadrasRepositorio(BancoContexto bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public List<Quadras> BuscarTodasQuadras()
        {
            return _bancoContext.Quadras.ToList();
        }

        public void AdicionarQuadra(Quadras quadras)
        {
            _bancoContext.Quadras.Add(quadras);
            _bancoContext.SaveChanges();
        }
        public void RemoverQuadra(int id)
        {
            var quadra = _bancoContext.Quadras.Find(id);
            if (quadra != null)
            {
                _bancoContext.Quadras.Remove(quadra);
                _bancoContext.SaveChanges();
            }
        }
        public async Task<Quadras> GetQuadraPorId(int quadraId)
        {
            return await _bancoContext.Quadras
                .FirstOrDefaultAsync(q => q.id_quadra == quadraId);
        }
        public async Task<List<Quadras>> GetAllQuadras()
        {
            return await _bancoContext.Quadras.ToListAsync();
        }
    }
}
