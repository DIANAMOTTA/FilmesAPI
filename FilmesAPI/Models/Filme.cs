using System.ComponentModel.DataAnnotations;

namespace FilmesAPI.Models;

public class Filme
{
    [Key]
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "O titulo do filme é obrigatorio")]
    public string Titulo { get; set; }
    [Required(ErrorMessage = "O gênero do filme ée obrigadorio")]
    [MaxLength(50, ErrorMessage = "O tamanho do gênero pode exeder 50 caracteres")]
    public string Genero { get; set; }
    [Required(ErrorMessage = "O nome do diretor deve conter letras e não números.")]
    public string Diretor { get; set; }
    [Required]
    [Range(70, 600, ErrorMessage = "A duração deve ter entre 70 e 600 minutos")]
    public int Duracao { get; set; }

    
   
}
