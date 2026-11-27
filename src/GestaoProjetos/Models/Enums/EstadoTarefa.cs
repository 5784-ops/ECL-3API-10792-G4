using System.ComponentModel.DataAnnotations;

namespace GestaoProjetos.Models.Enums;

// Estado de uma tarefa. "Concluida" é o valor usado no cálculo da percentagem.
public enum EstadoTarefa
{
    [Display(Name = "Por fazer")] PorFazer = 0,
    [Display(Name = "Em curso")] EmCurso = 1,
    [Display(Name = "Concluída")] Concluida = 2
}
