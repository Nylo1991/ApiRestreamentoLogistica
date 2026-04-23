using ApiRasteamentoLogistica.Data;
using ApiRestreamentoLogistica.Models;
using ApiRestreamentoLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiRestreamentoLogistica.Repositories
{
    public class EncomendaRepository: IEncomendaRepository
    {
        /// <summary>
        /// AppDbContext - Contexto do banco de dados 
        /// Responsável por gerenciar a conexão com o banco de dados e fornecer acesso
        /// às tabelas e entidades do banco de dados
        /// </summary>
        private readonly AppDbContext _context;

        /// <summary>
        /// Construtor da classe - Recebe o contexto do banco de dados
        /// </summary>
        /// <param name="context"></param>
        public EncomendaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Encomenda>> GetAll()
            => await _context.encomendas.ToListAsync();

        /// <summary>
        /// GetById - Responsável por retornar um produto específico
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Encomenda> GetById(int id)
            => await _context.encomendas.FindAsync(id);

        /// <summary>
        /// Add é responsável por adicionar um novo
        /// produto ao banco de dados
        /// </summary>
        /// <param name="encomenda"></param>
        /// <returns></returns>
        public async Task Add(Encomenda encomenda)
        {
            _context.encomendas.Add(encomenda);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Update é responsável por atualizar um produto 
        /// existente no banco de dados
        /// </summary>
        /// <param name="encomenda"></param>
        /// <returns></returns>
        public async Task Update(Encomenda encomenda)
        {
            var existente = await _context.encomendas.FindAsync(encomenda.Id);

            // Coloca um aviso genérico para não aparecer nenhuma informação importante
            if (existente == null)
                throw new Exception("Encomenda não encontrada!");

            // Atualiza os valores do objeto existente com os do novo objeto
            _context.Entry(existente).CurrentValues.SetValues(encomenda);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Delete é responsável por excluir um produto do
        /// banco de dados
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task Delete(int id)
        {
            var e = await GetById(id);
            _context.encomendas.Remove(e);
            await _context.SaveChangesAsync();
        }
    }
}

