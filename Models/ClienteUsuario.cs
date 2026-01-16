using System.ComponentModel.DataAnnotations;

namespace PrevidenciaPrivada.Models
{
    public class ClienteUsuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome de usuário é obrigatório")]
        [StringLength(100)]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [StringLength(255)]
        public string SenhaHash { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [StringLength(14)]
        public string? CPF { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public bool Ativo { get; set; } = true;

        // Relação com Cliente (cadastro de previdência)
        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
    }
}
