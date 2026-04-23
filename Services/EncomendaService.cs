using ApiRestreamentoLogistica.Models;
using ApiRestreamentoLogistica.Repositories.Interfaces;

namespace ApiRestreamentoLogistica.Services
{
    /// <summary>
    /// Serviço responsável pelas regras de negócio de Encomendas
    /// </summary>
    public class EncomendaService
    {
        private readonly IEncomendaRepository _repo;

        public EncomendaService(IEncomendaRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Retorna todas as encomendas
        /// </summary>
        public async Task<List<Encomenda>> Listar()
        {
            return await _repo.GetAll();
        }

        /// <summary>
        /// Retorna uma encomenda por ID
        /// </summary>
        public async Task<Encomenda?> ObterPorId(int id)
        {
            return await _repo.GetById(id);
        }

        /// <summary>
        /// Cria uma nova encomenda
        /// </summary>
        public async Task Criar(Encomenda encomenda)
        {
            await _repo.Add(encomenda);
        }

        /// <summary>
        /// Atualiza uma encomenda existente
        /// </summary>
        public async Task Atualizar(Encomenda encomenda)
        {
            await _repo.Update(encomenda);
        }

        /// <summary>
        /// Remove uma encomenda
        /// </summary>
        public async Task Deletar(int id)
        {
            await _repo.Delete(id);
        }
    }
}