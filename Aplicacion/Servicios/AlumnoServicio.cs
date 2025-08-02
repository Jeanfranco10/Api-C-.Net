using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.CasosDeUso;
using Aplicacion.DTO;
using Aplicacion.Mappers;
using Dominio.Entidades;
using Dominio.Interfaces;

namespace Aplicacion.Servicios
{
    public class AlumnoServicio
    {
        private readonly IAlumnoRepositorio _alumno;
        public AlumnoServicio(IAlumnoRepositorio alumno)
        {
            _alumno = alumno;
        }

        public async Task<ResultadoTransaccion<string>> Registrar_Alumno(AlumnoDTO objAlumno)
        {
            var validarAlumno = new AlumnoCaseUso().ValidarAlumno(objAlumno);
            if (validarAlumno.IdRegistro == -1)
            {
                return validarAlumno;
            }

            var alumno = new AlumnoMapper().Devolver_Entidad_Alumno(objAlumno);
            return await _alumno.Registrar_Alumno(alumno);
        }

        public async Task<ResultadoTransaccion<string>> Editar_Alumno(AlumnoDTO objalumno)
        {
            var alumno = new AlumnoMapper().Devolver_Entidad_Alumno(objalumno);
            return await _alumno.Editar_Alumno(alumno);
        }
        public async Task<ResultadoTransaccion<Alumno>> Listar_Alumno()
        {
            return await _alumno.Listar_Alumno();
        }
        public async Task<ResultadoTransaccion<Alumno>> Listar_X_ID(int IdAlumno)
        {
            // Validación: evitar consultas con IdAlumno inválido
            if (IdAlumno <= 0)
            {
                return new ResultadoTransaccion<Alumno>
                {
                    IdRegistro = -1,
                    Mensaje = "El ID de alumno no es válido."
                };
            }

            // Si el ID es válido, continúa con la ejecución normal
            return await _alumno.Listar_X_ID(IdAlumno);
        

    }
    
    public async Task<ResultadoTransaccion<string>> Eliminar_Alumno(AlumnoDTO objalumno)
    {
        var alumno = new AlumnoMapper().Devolver_Entidad_Alumno(objalumno);
        return await _alumno.Eliminar_Alumno(alumno);
    }
}
}
