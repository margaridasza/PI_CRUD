namespace ProjetoMVC.Models
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public String? Cnpj { get; set; }
        public String? Telefone { get; set; }
        public ICollection<Produto>? Produtos { get; set; }
    }
}
