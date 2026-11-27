using System.ComponentModel.DataAnnotations;

namespace GestaoProjetos.Models.Enums;

// Prioridade de uma tarefa (ordenada da menos para a mais importante).
public enum Prioridade
{
    [Display(Name = "Baixa")] Baixa = 0,
    [Display(Name = "Média")] Media = 1,
    [Display(Name = "Alta")] Alta = 2,
    [Display(Name = "Urgente")] Urgente = 3
}
