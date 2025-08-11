using System.ComponentModel.DataAnnotations;

namespace HorizonSystem.Models { 

    public class Pessoa
    {
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Nome { get; set; }
        [StringLength(500)]
        public string Endereco { get; set; }
        [StringLength(100)]
        public string Cidade { get; set; }
        [StringLength(20)]
        public string Telefone { get; set; }
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public int Tipo_Pessoa_Id { get; set; }
        public TipoPessoa TipoPessoa { get; set; }  // Navigation property
    }
}
