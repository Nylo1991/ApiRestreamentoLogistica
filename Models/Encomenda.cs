namespace ApiRestreamentoLogistica.Models
{
    public class Encomenda
    {
        public int Id { get; set; }
        public string NomeRemetente { get; set; }
        public string NomeDestinatario { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public string EnderecoEntrega { get; set; }
        public string Cidade { get; set; }
        public DateTime DataPedido { get; set; }
        public DateTime? DataEntrega { get; set; }
        public string Status { get; set; }
    }
}
