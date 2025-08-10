using AutoMapper;
using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/libros")]
    public class LibrosController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;

        public LibrosController(ApplicationDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        // aqui se define el método para obtener todos los libros
        [HttpGet]
        // GET: /libros
        public async Task<IEnumerable<LibroDTO>> Get()
        {
            // Retornamos el resultado desde la base de datos
            var libros =  await context.Libros.ToListAsync();
            var librosDTO = mapper.Map<IEnumerable<LibroDTO>>(libros);
            return librosDTO;
        }
        // aqui se define el método para obtener un libro por su ID
        [HttpGet("{id:int}", Name = "ObtenerLibro")] // GET: api/libros/{id}
        public async Task<ActionResult<LibroConAutorDTO>> Get(int id)
        {
            // Buscar el libro por su ID
            var libro = await context.Libros
                .Include(x => x.Autor) // Incluir la entidad Autor
                .FirstOrDefaultAsync(x => x.Id == id);
            // Si no se encuentra, retornar NotFound
            if (libro is null)
            {
                return NotFound();
            }
            // Retornar el libro encontrado
            var libroDTO = mapper.Map<LibroConAutorDTO>(libro);
            return libroDTO;
        }
        // aqui se define el método para agregar un libro
        [HttpPost]
        // POST: /libros
        public async Task<ActionResult> Post(LibroCreacionDTO libroCreacionDTO)
        {
            var libro = mapper.Map<Libro>(libroCreacionDTO);
            var existeAutor = await context.Autores.AnyAsync(x => x.Id == libro.AutorId);
            if (!existeAutor)
            {
                ModelState.AddModelError(nameof(libro.AutorId), $"El autor con ID {libro.AutorId} no existe.");
                return ValidationProblem();
                //return BadRequest($"El autor con ID {libro.AutorId} no existe.");
            }

            // Agregar el libro a la base de datos
            context.Add(libro);
            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            // Retornar el resultado de la operación
            // aqui mapeo hacia libro DTO
            // aqui el mapper.Map hace la conversión de un objeto Libro a un objeto LibroDTO y lo asigna a la variable libroDTO el mapper lo que hace es mapear las propiedades de un objeto a otro objeto
            // explicado mas facil, el mapper toma un objeto Libro y lo convierte en un objeto LibroDTO
            var libroDTO = mapper.Map<LibroDTO>(libro);
            return CreatedAtRoute("ObtenerLibro", new { id = libro.Id }, libroDTO);
        }

        // aqui se define el método para actualizar un libro
        [HttpPut("{id:int}")] // PUT: api/libros/{id}
        public async Task<ActionResult> Put(int id, LibroCreacionDTO libroCreacionDTO)
        {
            var libro = mapper.Map<Libro>(libroCreacionDTO);
            libro.Id = id; // Asignar el ID del libro a actualizar
            // Verificar si el autor existe
            var existeAutor = await context.Autores.AnyAsync(x => x.Id == libro.AutorId);
            // Si el autor no existe, retornar BadRequest
            if (!existeAutor)
            {
                return BadRequest($"El autor con ID {libro.AutorId} no existe.");
            }
            // Actualizar el libro en la base de datos
            context.Update(libro);
            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            // Retornar el resultado de la operación
            return NoContent();
        }

        // aqui se define el método para eliminar un libro
        [HttpDelete("{id:int}")] // DELETE: api/libros/{id}
        public async Task<ActionResult> Delete(int id)
        {
            // Buscar el libro por su ID
            var RegistrosBorrados = await context.Libros.Where(x => x.Id == id).ExecuteDeleteAsync();
            // Si no se encuentra, retornar NotFound
            if (RegistrosBorrados == 0)
            {
                return NotFound();
            }
            /*
            // Eliminar el libro de la base de datos
            context.Remove(RegistrosBorrados);
            */
            /*
            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            */
            // Retornar el resultado de la operación
            return NoContent();
        }
    }
}
