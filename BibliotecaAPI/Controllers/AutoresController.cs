using Microsoft.AspNetCore.Mvc;
using BibliotecaAPI.Entidades;
using Microsoft.Identity.Client;
using BibliotecaAPI.Datos;
using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/autores")]
    public class AutoresController: ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;


        // aqui se define el constructor del controlador
        public AutoresController(ApplicationDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }


        // aqui se define el contexto de la base de datos

        //public ApplicationDbContext context { get; }


        // Este controlador maneja las operaciones CRUD para la entidad Autor
        //-----------------------------------------------------------

        // aqui se define el método para obtener todos los autores
        [HttpGet] // GET: /autores
        // GET: /autores
        public async Task<IEnumerable<AutorDTO>> Get()
        {
            var autores = await context.Autores.ToListAsync();
            var autoresDTO = mapper.Map<List<AutorDTO>>(autores);
            return autoresDTO;
        }

        //-----------------------------------------------------------

        // aqui se define el método para obtener un autor por su ID

        [HttpGet("{id:int}", Name = "ObtenerAutor")] // GET: api/autores/id

        // el id:int es un parametro de ruta, de tipo entero
        public async Task<ActionResult<AutorConLibrosDTO>> Get(int id)
        {
            // Buscar el autor por su ID
            var autor = await context.Autores
                .Include(x => x.Libros) // Incluir la entidad Libros
                .FirstOrDefaultAsync(x => x.Id == id);
            // Si no se encuentra, retornar NotFound
            if (autor == null)
            {
                return NotFound();
            }
            // Retornar el autor encontrado
            // Convertir el autor a un DTO (Data Transfer Object)
            var autorDTO = mapper.Map<AutorConLibrosDTO>(autor);
            return autorDTO;
        }

        //-----------------------------------------------------------


        //-----------------------------------------------------------

        //-----------------------------------------------------------

        // aqui se define el método para agregar un autor
        [HttpPost]
        // POST: /autores
        public async Task<ActionResult> Post(AutorCreacionDTO autorCreacionDTO)
        {
            var autor = mapper.Map<Autor>(autorCreacionDTO);
            // Simular una operación asíncrona
            context.Add(autor);
            // Simular una operación de guardado en la base de datos
            await context.SaveChangesAsync();
            // Retornar el resultado de la operación
            // El auttorDTO es un objeto de transferencia de datos que se utiliza para enviar datos entre el servidor y el cliente
            var autorDTO = mapper.Map<AutorDTO>(autor);
            return CreatedAtRoute("ObtenerAutor", new {id = autor.Id}, autorDTO);
        }

        //-----------------------------------------------------------

        // aqui se define el método para actualizar un autor
        [HttpPut("{id:int}")] // PUT: api/autores/{id}
        public async Task<ActionResult> Put(int id, AutorCreacionDTO autorCreacionDTO)
        {
            var autor = mapper.Map<Autor>(autorCreacionDTO);
            autor.Id = id;

            context.Update(autor);
            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            // Retornar el resultado de la operación
            return NoContent();
        }

        //----------------------------------------------------------------------------------------------------------

        [HttpPatch("{id:int}")] // PATCH: api/autores/{id}
        public async Task<ActionResult> Patch(int id, JsonPatchDocument<AutorPatchDTO> patchDocument)
        {
            if (patchDocument == null)
            {
                return BadRequest();
            }
            var autorDB = await context.Autores.FirstOrDefaultAsync(x => x.Id == id);
            if (autorDB == null)
            {
                return NotFound();
            }
            var autorPatchDTO = mapper.Map<AutorPatchDTO>(autorDB);
            patchDocument.ApplyTo(autorPatchDTO, ModelState);
            if (!TryValidateModel(autorPatchDTO))
            {
                return ValidationProblem(ModelState);
            }
            mapper.Map(autorPatchDTO, autorDB);
            await context.SaveChangesAsync();
            return NoContent();
        }

        //-----------------------------------------------------------

        // aqui se define el método para eliminar un autor
        // DELETE: api/autores/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            // Buscar el autor por su ID
            // significa que se va a eliminar un registro de la base de datos si existe utilizando ExecuteDeleteAsync
            // el where se usa para filtrar el registro que se va a eliminar
            // el await se usa para esperar la finalización de la operación asíncrona
            // el async se usa para indicar que el método es asíncrono que significa que puede realizar operaciones que toman tiempo sin bloquear el hilo principal
            // si await no se usa, el método no esperará a que la operación se complete y continuará ejecutando el código siguiente
            // si await es igual a null, significa que no se encontró ningún registro que coincida con el filtro especificado en el where

            var registrosBorrados = await context.Autores.Where(x => x.Id == id).ExecuteDeleteAsync();

            if (registrosBorrados == 0)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
