using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;

namespace Aplicacion.DTO
{
    public class AlumnoDTO
    {
        public int IdAlumno { get; set; }
        public string Nombres { get; set; }
        public string NroDocumento { get; set; }
        public DateTime Fecha { get; set; }
        public string Ciclo { get; set; }
        public decimal Promedio { get; set; }
        public bool flgEliminado { get; set; }

        public List<AlumnoCursoDTO> alumnoCurso { get; set; }
    }
    public class AlumnoCursoDTO
    {
        public int IdAlumnoCurso { get; set; }
        public int IdAlumno { get; set; }
        public string Curso { get; set; }
        public decimal Nota { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public bool flgEliminado { get; set; }
        public bool flgActualiza { get; set; } = false;
    }
}
