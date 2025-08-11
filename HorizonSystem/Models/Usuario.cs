using System;
using System.ComponentModel.DataAnnotations;

namespace HorizonSystem.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Login { get; set; }
        [Required]
        [StringLength(255)]
        public string Senha { get; set; }  // Hash BCrypt
        [Required]
        public int Pessoa_Id { get; set; }
        public Pessoa Pessoa { get; set; }
        [Required]
        public DateTime Data_Cadastro { get; set; } = DateTime.Now;
        public DateTime? Data_Ultimo_Login { get; set; }
        [Required]
        public bool Ativo { get; set; } = true;
    }
}
