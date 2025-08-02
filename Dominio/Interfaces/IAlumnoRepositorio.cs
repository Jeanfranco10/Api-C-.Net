using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;

namespace Dominio.Interfaces
{
    public interface IAlumnoRepositorio
    {
        Task<ResultadoTransaccion<string>> Registrar_Alumno(Alumno objalumno);
        Task<ResultadoTransaccion<string>> Editar_Alumno(Alumno objalumno);
        Task<ResultadoTransaccion<string>> Eliminar_Alumno(Alumno objalumno);
        Task<ResultadoTransaccion<Alumno>> Listar_Alumno();
        Task<ResultadoTransaccion<Alumno>> Listar_X_ID(int IdAlumno);
    }
}
