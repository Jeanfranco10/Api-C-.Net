using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTO;
using Dominio.Entidades;

namespace Aplicacion.Mappers
{
    public class AlumnoMapper
    {
        public Alumno Devolver_Entidad_Alumno(AlumnoDTO objalumno)
        {
            return new Alumno
            {
                IdAlumno = objalumno.IdAlumno,
                Nombres = objalumno.Nombres,
                NroDocumento=objalumno.NroDocumento,
                Fecha=objalumno.Fecha,
                Ciclo=objalumno.Ciclo,
                Promedio=objalumno.Promedio,
                flgEliminado=objalumno.flgEliminado,
                alumnoCurso=objalumno.alumnoCurso.Select(d=>new AlumnoCurso
                {
                    IdAlumnoCurso=d.IdAlumnoCurso,
                    IdAlumno=d.IdAlumno,
                    Curso=d.Curso,
                    Nota=d.Nota,
                    FechaRegistro=d.FechaRegistro,
                    FechaActualizacion=d.FechaActualizacion,
                    flgEliminado=d.flgEliminado,
                    flgActualiza=d.flgActualiza
                }).ToList()
            };
        }
    }
}
