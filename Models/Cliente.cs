using System.ComponentModel.DataAnnotations;

namespace PrevidenciaPrivada.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome completo é obrigatório")]
        [StringLength(200)]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "CPF é obrigatório")]
        [StringLength(14)]
        public string CPF { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefone é obrigatório")]
        [StringLength(20)]
        public string Telefone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data de nascimento é obrigatória")]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "Endereço é obrigatório")]
        [StringLength(300)]
        public string Endereco { get; set; } = string.Empty;

        [StringLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [StringLength(2)]
        public string Estado { get; set; } = string.Empty;

        [StringLength(10)]
        public string CEP { get; set; } = string.Empty;

        [Required(ErrorMessage = "Plano é obrigatório")]
        [StringLength(100)]
        public string PlanoEscolhido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Valor da contribuição é obrigatório")]
        [Range(100, 1000000, ErrorMessage = "Valor deve estar entre R$ 100 e R$ 1.000.000")]
        public decimal ValorContribuicao { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string StatusCadastro { get; set; } = "Pendente"; // Pendente, Aprovado, Rejeitado

        [StringLength(1000)]
        public string? Observacoes { get; set; }
    }
}
