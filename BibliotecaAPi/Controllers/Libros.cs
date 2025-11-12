using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        // Lista simulada de libros
        private static List<Models.LibrosB> listaLibros = new List<Models.LibrosB>()
        {
            new Models.LibrosB()
            {
                Identificador = 1,
                Titulo = "Cien años de soledad",
                Autor = "Gabriel García Márquez",
                Editorial = "Sudamericana",
                AñoPublicacion = 1967,
                Genero = "Realismo mágico",
                Estado = true // disponible
            },
            new Models.LibrosB()
            {
                Identificador = 2,
                Titulo = "Don Quijote de la Mancha",
                Autor = "Miguel de Cervantes",
                Editorial = "Francisco de Robles",
                AñoPublicacion = 1605,
                Genero = "Novela",
                Estado = false // prestado
            }
        };

        // GET api/libro
        [HttpGet]
        public IActionResult GetLibros()
        {
            return Ok(listaLibros);
        }

        // GET api/libro/{id}
        [HttpGet("{identificador:int}")]
        public IActionResult GetLibro(int identificador)
        {
            var libro = listaLibros.FirstOrDefault(l => l.Identificador == identificador);
            if (libro == null)
                return NotFound();

            return Ok(libro);
        }

        // POST api/libro
        [HttpPost]
        public IActionResult AddLibro([FromBody] Models.LibrosB nuevoLibro)
        {
            listaLibros.Add(nuevoLibro);
            return CreatedAtAction(nameof(GetLibro), new { identificador = nuevoLibro.Identificador }, nuevoLibro);
        }

        // PUT api/libro/{id}
        [HttpPut("{identificador:int}")]
        public IActionResult UpdateLibro(int identificador, [FromBody] Models.LibrosB libroActualizado)
        {
            var libro = listaLibros.FirstOrDefault(l => l.Identificador == identificador);
            if (libro == null)
                return NotFound();

            libro.Titulo = libroActualizado.Titulo;
            libro.Autor = libroActualizado.Autor;
            libro.Editorial = libroActualizado.Editorial;
            libro.AñoPublicacion = libroActualizado.AñoPublicacion;
            libro.Genero = libroActualizado.Genero;
            libro.Estado = libroActualizado.Estado;

            return NoContent();
        }

        // DELETE api/libro/{id}
        [HttpDelete("{identificador:int}")]
        public IActionResult DeleteLibro(int identificador)
        {
            var libro = listaLibros.FirstOrDefault(l => l.Identificador == identificador);
            if (libro == null)
                return NotFound();

            listaLibros.Remove(libro);
            return NoContent();
        }
    }
}
