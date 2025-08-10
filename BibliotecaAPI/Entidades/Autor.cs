using BibliotecaAPI.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.Entidades
{
    public class Autor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        // esto es una validacion por atributo
        [StringLength(150, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        [PrimeraLetraMayuscula]
        public required string Nombres { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        [PrimeraLetraMayuscula]
        public required string Apellidos { get; set; }

        [StringLength(20, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public string? Identificacion { get; set; }
        public List<Libro> Libros { get; set; } = new List<Libro>();

        //----------------------------------------------------------------------------------

        // Relación con la entidad Libro
        // Un autor puede tener varios libros
        // Por lo tanto, se define una colección de libros
        // que pertenecen a este autor
        // Esto permite que se pueda acceder a los libros de un autor
        // desde la entidad Autor
        // y viceversa, se puede acceder al autor de un libro



        // este método se usa para validar el modelo es una validacion personalizada por modelo

        //[Range(18, 120, ErrorMessage = "La edad debe estar entre {1} y {2}")]
        //public int Edad { get; set; }

        //[CreditCard]
        //public string? TarjetaDeCredito { get; set; }

        //[Url(ErrorMessage = "El campo {0} debe ser una URL válida")]
        //public string? URL { get; set; }
    }
}
