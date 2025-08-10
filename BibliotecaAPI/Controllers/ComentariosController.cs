using AutoMapper;
using BibliotecaAPI.Datos;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/libros/{libro:int}/comentarios")]
    public class ComentariosController: ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;

        public ComentariosController(ApplicationDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComentarioDTO>>> Get(int libro)
        {
            var comentarios = await context.Comentarios
                .Where(c => c.LibroId == libro)
                .ToListAsync();
            if (comentarios.Count == 0)
            {
                return NotFound();
            }
            return mapper.Map<List<ComentarioDTO>>(comentarios);
        }
    }
}
