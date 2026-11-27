using System.ComponentModel.DataAnnotations;
using GestaoProjetos.Models.Enums;

namespace GestaoProjetos.Models;

// Entidade Tarefa: pertence sempre a um projeto e pode (ou não) ter um responsável.
public class Tarefa
{
    public int Id { get; set; }

    // FK obrigatória para o projeto.
    [Required(ErrorMessage = "O projeto é obrigatório.")]
    [Display(Name = "Projeto")]
    public int ProjetoId { get; set; }

    // FK opcional (int?): null significa "tarefa por atribuir".
    [Display(Name = "Responsável")]
    public int? MembroId { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "O título deve ter entre {2} e {1} caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A prioridade é obrigatória.")]
    [Display(Name = "Prioridade")]
    public Prioridade Prioridade { get; set; } = Prioridade.Media;

    [Required(ErrorMessage = "O estado é obrigatório.")]
    [Display(Name = "Estado")]
    public EstadoTarefa Estado { get; set; } = EstadoTarefa.PorFazer;

    // A regra "prazo dentro das datas do projeto" é validada no TarefaService (etapa 4).
    [Required(ErrorMessage = "O prazo é obrigatório.")]
    [DataType(DataType.Date)]
    [Display(Name = "Prazo")]
    public DateTime Prazo { get; set; } = DateTime.Today;

    // Propriedades de navegação (nullable porque não vêm no POST do formulário).
    [Display(Name = "Projeto")]
    public Projeto? Projeto { get; set; }

    [Display(Name = "Responsável")]
    public Membro? Membro { get; set; }
}
