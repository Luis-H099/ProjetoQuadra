using ProjetoQuadra.Models;

namespace ProjetoQuadra.Data.Repositorio.Interfaces
{
    public interface IQuadrasRepositorio
    {
        void AdicionarQuadra(Quadras quadras);
        List<Quadras> BuscarTodasQuadras();
        void RemoverQuadra(int id);
        Task<Quadras> GetQuadraPorId(int quadraId);
        Task<List<Quadras>> GetAllQuadras();
    }
}
