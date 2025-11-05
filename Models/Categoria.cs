using System.ComponentModel.DataAnnotations;

namespace ControleDeLivros.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Categorias")]
        public string Nome { get; set; }
    }
}
