using System.ComponentModel.DataAnnotations;

namespace ControleDeLivros.Models
{
    public class Livro
    {

        public int Id { get; set; }

        [Display(Name = "Título")]
        [Required(ErrorMessage = "O título é obrigatório.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "O autor é obrigatório.")]
        public string Autor { get; set; }


        [Display(Name = "Ano de Publicação")]
        [Required(ErrorMessage = "O ano de publicação é obrigatório.")]
        [Range(0, 2025, ErrorMessage = "O ano de publicação não pode ultrapassar 2025")]
        public int AnoPublicacao { get; set; }

        [Required(ErrorMessage = "O estoque é obrigatório.")]
        [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
        public int Estoque { get; set; }


        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}
