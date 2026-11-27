using System.ComponentModel.DataAnnotations;

namespace GestaoProjetos.Models;

// Entidade Membro: um membro pode ser responsável por muitas tarefas (relação 1:N).
public class Membro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    // O email é único: índice único no DbContext (etapa 2) + verificação no controller.
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não tem um formato válido.")]
    [StringLength(150, ErrorMessage = "O email não pode ter mais de {1} caracteres.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A função é obrigatória.")]
    [StringLength(50, ErrorMessage = "A função não pode ter mais de {1} caracteres.")]
    [Display(Name = "Função")]
    public string Funcao { get; set; } = string.Empty;

    // Propriedade de navegação: as tarefas atribuídas a este membro.
    [Display(Name = "Tarefas")]
    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
