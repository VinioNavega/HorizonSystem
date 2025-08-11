using System.ComponentModel.DataAnnotations;

namespace HorizonSystem.Models
{
    public class TipoPessoa
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Ds_tipo_pessoa { get; set; }
    }
}
