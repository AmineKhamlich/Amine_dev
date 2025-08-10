
using BibliotecaAPI.Validaciones;
using System.ComponentModel.DataAnnotations;
using AutoMapper;

namespace BibliotecaAPI.Entidades
{
    public class Libro
    {
        public int Id { get; set; }
        [Required]
        [StringLength(250, ErrorMessage ="El campo {0} debe tener {1} caracteres o menos")]
        //[PrimeraLetraMayuscula]
        public required string Titulo { get; set; }
        public int AutorId { get; set; }
        // Relación con la entidad Autor
        public Autor? Autor { get; set; }
        public List<Comentario> comentarios { get; set; } = [];
        
    }
}
