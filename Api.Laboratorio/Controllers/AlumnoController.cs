using Aplicacion.DTO;
using Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Api.Laboratorio.Controllers
{
    [Route("API/Alumno")]
    public class AlumnoController : Controller
    {
        private readonly AlumnoServicio _alumnoServicio;
        public AlumnoController(AlumnoServicio alumnoServicio)
        {
            _alumnoServicio = alumnoServicio;
        }
        [Route("Registrar_Alumno")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Agregar_Alumno([FromBody] AlumnoDTO alumnodto)
        {
            try
            {
                var respuesta = await _alumnoServicio.Registrar_Alumno(alumnodto);
                if (respuesta.IdRegistro == -1)
                {
                    return BadRequest(respuesta.Mensaje);
                }
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Actualizar_Alumno")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<IActionResult> Actualizar_Alumno([FromBody] AlumnoDTO alumnodto)
        {
            try
            {
                var respuesta = await _alumnoServicio.Editar_Alumno(alumnodto);
                if (respuesta.IdRegistro == -1)
                {
                    return BadRequest(respuesta.Mensaje);
                }
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("ListarAlumno")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ListarAlumno()
        {
            try
            {
                var respuesta = await _alumnoServicio.Listar_Alumno();
                if (respuesta.IdRegistro == -1)
                {
                    return BadRequest(respuesta.Mensaje);
                }
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("ListarAlumnoXID")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ListarAlumno_X_ID(int IdAlumno)
        {
            try
            {
                // Validación: evitar consultas con IdAlumno inválido
                if (IdAlumno <= 0)
                {
                    return BadRequest("El ID de alumno no es válido.");
                }



                var respuesta = await _alumnoServicio.Listar_X_ID(IdAlumno);
                if (respuesta.IdRegistro == -1)
                {
                    return BadRequest(respuesta.Mensaje);
                }
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("EliminarAlumno")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EliminarAlumno([FromBody] AlumnoDTO alumnodto)
        {
            try
            {
                var respuesta = await _alumnoServicio.Eliminar_Alumno(alumnodto);
                if (respuesta.IdRegistro == -1)
                {
                    return BadRequest(respuesta.Mensaje);
                }
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



    }
}
