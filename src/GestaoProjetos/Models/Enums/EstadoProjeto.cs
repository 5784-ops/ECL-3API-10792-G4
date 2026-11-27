using System.ComponentModel.DataAnnotations;

namespace GestaoProjetos.Models.Enums;

// Estado de um projeto. O [Display] define o texto em português mostrado nas dropdowns.
public enum EstadoProjeto
{
    [Display(Name = "Planeado")] Planeado = 0,
    [Display(Name = "Em curso")] EmCurso = 1,
    [Display(Name = "Concluído")] Concluido = 2,
    [Display(Name = "Cancelado")] Cancelado = 3
}
