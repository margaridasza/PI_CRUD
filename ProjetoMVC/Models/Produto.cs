using System.ComponentModel.DataAnnotations;

namespace ProjetoMVC.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public  string Nome { get; set; }
        public  string Categoria { get; set; }
        public decimal Preco { get; set; }
        public int FornecedorId {  get; set; }
        public Fornecedor Fornecedor { get; set; }
        [DisplayFormat(DataFormatString ="{0:dd/MM/yyyy}", 
            ApplyFormatInEditMode =true)]
        public DateTime? DataVencimento { get; set; } = DateTime.Now;
    }
}
