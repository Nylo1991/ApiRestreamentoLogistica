using ApiRestreamentoLogistica.Models;

namespace ApiRestreamentoLogistica.Repositories.Interfaces
{
    public interface IEncomendaRepository
    {
        Task<List<Encomenda>> GetAll();
        Task<Encomenda> GetById(int id);
        Task Add(Encomenda encomenda);
        Task Update(Encomenda encomenda);
        Task Delete(int id);
    }
}