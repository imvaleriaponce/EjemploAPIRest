using Microsoft.AspNetCore.Mvc;
using PrimerEjemplo.Models.abc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PrimerEjemplo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        static List<string> nombres = new List<string>
        { 
            "Ana",
            "Luis",
            "Carlos",
            "María",
            "Pedro"
        };
        // GET: api/<ValuesController>
        [HttpGet]
        public IActionResult Get()
        {
            var response = new
            {
                success = true,
                message = "Successful operation",
                statusCode = HttpStatusCode.OK,
                data = nombres
            };
            return Ok(response);
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0 || id > nombres.Count)
            {
                var response = new
                {
                    success = false,
                    message = "Nombre no encontrado",
                    statusCode = HttpStatusCode.NotFound
                };

                return NotFound(response);
            }

            var nombre = nombres[id];

            var successResponse = new
            {
                success = true,
                message = "Successful operation",
                statusCode = HttpStatusCode.OK,
                data = nombre
            };

            return Ok(successResponse);
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
            var nombre = value;
            nombres.Add(nombre);
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] string value)
        {
            if (id <= 0 || id > nombres.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Nombre no encontrado",
                    statusCode = HttpStatusCode.NotFound
                });
            }
            nombres[id] = value;
            return Ok(new
            {
                success = true,
                message = "Nombre actualizado correctamente",
                statusCode = HttpStatusCode.OK,
                data = nombres
            });
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0 || id > nombres.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Nombre no encontrado",
                    statusCode = HttpStatusCode.NotFound
                });
            }

            nombres.RemoveAt(id);
            return Ok(new
            {
                success = true,
                message = "Nombre eliminado",
                statusCode = HttpStatusCode.OK,
                data = nombres
            });
        }
    }
}
