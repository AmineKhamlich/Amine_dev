using System.ComponentModel.DataAnnotations;
using AutoMapper;


namespace BibliotecaAPI.DTOs
{
    public class LibroCreacionDTO
    {
        [Required]
        [StringLength(250, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Titulo { get; set; }
        public int AutorId { get; set; }
    }
}
