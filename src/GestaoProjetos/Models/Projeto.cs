using System.ComponentModel.DataAnnotations;
using GestaoProjetos.Models.Enums;

namespace GestaoProjetos.Models;

// Entidade Projeto: um projeto tem muitas tarefas (relação 1:N).
public class Projeto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A descrição não pode ter mais de {1} caracteres.")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de início")]
    public DateTime DataInicio { get; set; } = DateTime.Today;

    // A regra DataFim >= DataInicio é validada no servidor, no ProjetoService (etapa 4).
    [Required(ErrorMessage = "A data de fim é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de fim")]
    public DateTime DataFim { get; set; } = DateTime.Today.AddMonths(1);

    [Required(ErrorMessage = "O estado é obrigatório.")]
    [Display(Name = "Estado")]
    public EstadoProjeto Estado { get; set; } = EstadoProjeto.Planeado;

    // Propriedade de navegação: as tarefas deste projeto.
    [Display(Name = "Tarefas")]
    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
