using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTO;
using Dominio.Entidades;

namespace Aplicacion.CasosDeUso
{
    public class AlumnoCaseUso
    {
        public ResultadoTransaccion<string> ValidarAlumno(AlumnoDTO objalumno)
        {
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            var detalle = objalumno.alumnoCurso.Count();
            if (detalle == 0)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = "Ingresar detalle de cursos del alumno";
                return resultado;
            }

            if (objalumno.Promedio != objalumno.alumnoCurso.Sum(s => s.Nota))
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = "El promedio del alumno debe ser igual a la suma de las notas de sus cursos ";
                return resultado;
            }

            resultado.IdRegistro = 0;
            resultado.Mensaje = "ok";
            return resultado;
        }
    }
}
