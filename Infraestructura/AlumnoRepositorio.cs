using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;
using Dominio.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infraestructura
{
    public class AlumnoRepositorio : IAlumnoRepositorio
    {

        private ConexionBD conexionBD;
        public AlumnoRepositorio(ConexionBD conexionBD)
        {
            this.conexionBD = conexionBD;
        }

        //Definimos los procedimientos almacenados
        private readonly string SP_Alumno_Insert = "usp_Alumno_Insert";
        private readonly string SP_Alumno_Curso_Insert = "usp_Alumno_Curso_insert";
        private readonly string SP_Alumno_Listar = "usp_Alumno_Listar";
        private readonly string SP_Alumno_Delete = "usp_Alumno_Delete";
        readonly string SP_Alumno_Update = "usp_Alumno_Update";
        readonly string SP_Alumno_Curso_Update = "usp_alumno_curso_update";
        readonly string SP_Alumno_Curso_Delete = "usp_Alumno_Curso_delete";
        

        public async Task<ResultadoTransaccion<string>> Registrar_Alumno(Alumno objalumno)
        {
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            try
            {
                using (SqlConnection cnn = conexionBD.AbrirConexion())
                {
                    cnn.Open();
                    using (SqlTransaction transaction = cnn.BeginTransaction())
                    {
                        try
                        {
                            int IdAlumno = 0;
                            using (SqlCommand cmd = new SqlCommand(SP_Alumno_Insert, cnn, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@Nombres", objalumno.Nombres);
                                cmd.Parameters.AddWithValue("@NroDocumento", objalumno.NroDocumento);
                                cmd.Parameters.AddWithValue("@Fecha", objalumno.Fecha);
                                cmd.Parameters.AddWithValue("@Ciclo", objalumno.Ciclo);
                                cmd.Parameters.AddWithValue("@Promedio", objalumno.Promedio);                            
                                cmd.Parameters.Add("@Exito", SqlDbType.Int, 11).Direction = ParameterDirection.Output;
                                cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;
                                cmd.Parameters.Add("@IdAlumno", SqlDbType.Int, 11).Direction = ParameterDirection.Output;
                                await cmd.ExecuteNonQueryAsync();

                                int exito = Convert.ToInt32(cmd.Parameters["@Exito"].Value.ToString());
                                string mensaje = cmd.Parameters["@Mensaje"].Value.ToString();
                                


                                IdAlumno = Convert.ToInt32(cmd.Parameters["@IdAlumno"].Value.ToString());
                                if (IdAlumno > 0 && exito==1)
                                {
                                    foreach (var item in objalumno.alumnoCurso)
                                    {
                                        var registrocurso = await Registrar_Alumno_Detalle(item, IdAlumno, cnn, transaction);
                                        if (registrocurso.IdRegistro == -1)
                                        {
                                            transaction.Rollback();
                                            resultado.IdRegistro = -1;
                                            resultado.Mensaje = registrocurso.Mensaje;
                                            return resultado;
                                        }
                                    }
                                }
                                else
                                {
                                    transaction.Rollback();
                                    resultado.IdRegistro = -1;
                                    
                                    resultado.Mensaje = mensaje; // Usar el mensaje del procedimiento almacenado
                                    return resultado;
                                }
                            }
                            transaction.Commit();
                            transaction.Dispose();
                            resultado.IdRegistro = 0;
                            resultado.Mensaje = "Se ha registrado el alumno Nro: " + IdAlumno.ToString();
                        }
                        catch(Exception ex)
                        {
                            transaction.Rollback();
                            resultado.IdRegistro = -1;
                            resultado.Mensaje = ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;
            }
            return resultado;
        }

        private async Task<ResultadoTransaccion<string>> Registrar_Alumno_Detalle(AlumnoCurso item, int idAlumno, SqlConnection cnn, SqlTransaction transaction)
        {
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            try
            {
                using (SqlCommand cmd = new SqlCommand(SP_Alumno_Curso_Insert, cnn, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", idAlumno);
                    cmd.Parameters.AddWithValue("@Curso", item.Curso);
                    cmd.Parameters.AddWithValue("@Nota", item.Nota);
                    cmd.Parameters.AddWithValue("@FechaRegistro", item.FechaRegistro);
                    cmd.Parameters.AddWithValue("@FechaActualizacion", item.FechaActualizacion);

                    cmd.Parameters.Add("@Exito", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;
                    await cmd.ExecuteNonQueryAsync();

                    int exito = Convert.ToInt32(cmd.Parameters["@Exito"].Value.ToString());
                    string mensaje = cmd.Parameters["@Mensaje"].Value.ToString();
                    if (exito == 1)
                    {
                        resultado.IdRegistro = 0;  // o asigna otro valor según tu convención
                        resultado.Mensaje = "Ok: " + mensaje;
                    }
                    else
                    {
                        resultado.IdRegistro = -1;
                        resultado.Mensaje = "Error: " + mensaje;
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = "Error al registrar curso: " + ex.Message;
            }
            return resultado;
        }

        public async Task<ResultadoTransaccion<string>> Editar_Alumno(Alumno objalumno)
        {
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            try {
                using (SqlConnection cnn = conexionBD.AbrirConexion())
                {
                    cnn.Open();
                    using (SqlTransaction transaction = cnn.BeginTransaction())
                    {
                        /*Para actualizar cabecera*/
                        using (SqlCommand cmd = new SqlCommand(SP_Alumno_Update, cnn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@IdAlumno", objalumno.IdAlumno);
                            cmd.Parameters.AddWithValue("@Nombres", objalumno.Nombres);
                            cmd.Parameters.AddWithValue("@NroDocumento", objalumno.NroDocumento);
                            cmd.Parameters.AddWithValue("@Fecha", objalumno.Fecha);
                            cmd.Parameters.AddWithValue("@Ciclo", objalumno.Ciclo);
                            cmd.Parameters.AddWithValue("@Promedio", objalumno.Promedio);

                            cmd.Parameters.Add("@Exito", SqlDbType.Int).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;

                            await cmd.ExecuteNonQueryAsync();

                            int exito = Convert.ToInt32(cmd.Parameters["@Exito"].Value);
                            string mensaje = cmd.Parameters["@Mensaje"].Value.ToString();

                            // Verifica si se actualizó correctamente
                            if (exito != 1)
                            {
                                transaction.Rollback();
                                resultado.IdRegistro = -1;
                                resultado.Mensaje = "Error al actualizar la cabecera: " + mensaje;
                                return resultado;
                            }

                        }



                        //OPERACIONES
                        var AlumnoInserta = objalumno.alumnoCurso.Where(w => w.IdAlumnoCurso == 0 && w.flgEliminado == false).ToList();
                        if (AlumnoInserta.Count > 0)
                        {
                            foreach (var item in AlumnoInserta)
                            {
                                var resultaInserta = await Registrar_Alumno_Detalle(item, objalumno.IdAlumno, cnn, transaction);
                                if (resultaInserta.IdRegistro == -1)
                                {
                                    transaction.Rollback();
                                    resultado.IdRegistro = -1;
                                    resultado.Mensaje = resultaInserta.Mensaje;
                                    return resultado;
                                }
                            }
                        }

                        var ListaActualiza = objalumno.alumnoCurso.Where(w => w.flgActualiza == true && w.flgEliminado == false && w.IdAlumnoCurso > 0).ToList();
                        if (ListaActualiza.Count > 0)
                        {
                            foreach (var item in ListaActualiza)
                            {
                                var resultadoActualiza = await Actualizar_Alumno_Detalle(item, cnn, transaction);
                                if (resultadoActualiza.IdRegistro == -1)
                                {
                                    transaction.Rollback();
                                    resultado.IdRegistro = -1;
                                    resultado.Mensaje = resultadoActualiza.Mensaje;
                                    return resultado;
                                }
                            }
                        }

                        var ListaElimina = objalumno.alumnoCurso.Where(w => w.flgEliminado == true && w.IdAlumnoCurso > 0).ToList();
                        if (ListaElimina.Count > 0)
                        {
                            foreach (var item in ListaElimina)
                            {
                                var resultadoElimina = await Eliminar_Alumno_Detalle(item, cnn, transaction);
                                if (resultadoElimina.IdRegistro == -1)
                                {
                                    transaction.Rollback();
                                    resultado.IdRegistro = -1;
                                    resultado.Mensaje = resultadoElimina.Mensaje;
                                    return resultado;
                                }
                            }
                        }

                        transaction.Commit();
                        transaction.Dispose();
                        resultado.IdRegistro = 0;
                        resultado.Mensaje = "Se ha actualizado el registro";
                        resultado.Value = true;
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;

            }
            return resultado;
        }

        private async Task<ResultadoTransaccion<string>> Eliminar_Alumno_Detalle(AlumnoCurso item, SqlConnection cnn, SqlTransaction transaction)
        {
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            try
            {
                using (SqlCommand cmd = new SqlCommand(SP_Alumno_Curso_Delete, cnn, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumnoCurso", item.IdAlumnoCurso);
                    await cmd.ExecuteNonQueryAsync();

                    resultado.IdRegistro = 0;
                    resultado.Mensaje = "ok";
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;
            }
            return resultado;
        }

        private async Task<ResultadoTransaccion<string>> Actualizar_Alumno_Detalle(AlumnoCurso item, SqlConnection cnn, SqlTransaction transaction)
        {
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            try
            {
                using (SqlCommand cmd = new SqlCommand(SP_Alumno_Curso_Update, cnn, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumnoCurso", item.IdAlumnoCurso);
                    cmd.Parameters.AddWithValue("@Curso", item.Curso);
                    cmd.Parameters.AddWithValue("@Nota", item.Nota);
                    cmd.Parameters.AddWithValue("@FechaActualizacion", item.FechaActualizacion);                 
                    await cmd.ExecuteNonQueryAsync();

                    resultado.IdRegistro = 0;
                    resultado.Mensaje = "ok";
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;
            }
            return resultado;
        }

        public async Task<ResultadoTransaccion<string>> Eliminar_Alumno(Alumno objalumno)
        {
            //throw new NotImplementedException();
            ResultadoTransaccion<string> resultado = new ResultadoTransaccion<string>();
            try
            {
                using (SqlConnection cnn = conexionBD.AbrirConexion())
                {
                    cnn.Open();
                    using (SqlTransaction transaction = cnn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(SP_Alumno_Delete, cnn, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@IdAlumno", objalumno.IdAlumno);

                                cmd.Parameters.Add("@Exito", SqlDbType.Int).Direction = ParameterDirection.Output;
                                cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;


                                await cmd.ExecuteNonQueryAsync();
                                int exito = Convert.ToInt32(cmd.Parameters["@Exito"].Value);
                                string mensaje = cmd.Parameters["@Mensaje"].Value.ToString();

                                if (exito != 1)
                                {
                                    transaction.Rollback();
                                    resultado.IdRegistro = -1;
                                    resultado.Mensaje = "Error al eliminar el alumno: " + mensaje;
                                    return resultado;
                                }

                            }

                            transaction.Commit();
                            resultado.IdRegistro = 0;
                            resultado.Mensaje = "Alumno eliminado correctamente";
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            resultado.IdRegistro = -1;
                            resultado.Mensaje = ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;
            }
            return resultado;
        }

        public async Task<ResultadoTransaccion<Alumno>> Listar_Alumno()
        {
            ResultadoTransaccion<Alumno> resultado = new ResultadoTransaccion<Alumno>();
            try
            {
                using (SqlConnection cnn = conexionBD.AbrirConexion())
                {
                    cnn.Open();
                    using (SqlCommand cmd = new SqlCommand(SP_Alumno_Listar, cnn))
                    {
                        try
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@flgorden", 1);                         
                            cmd.Parameters.AddWithValue("@IdAlumno", 0);

                            cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;


                            List<Alumno> Listadoalumno = new List<Alumno>();


                            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (reader.Read())
                                {
                                    Alumno objalumno = new Alumno();
                                    objalumno.IdAlumno = Convert.ToInt32(reader["IdAlumno"].ToString());
                                    objalumno.Nombres = reader["Nombres"].ToString();
                                    objalumno.NroDocumento = reader["Nrodocumento"].ToString();
                                    objalumno.Fecha = Convert.ToDateTime(reader["Fecha"].ToString());
                                    objalumno.Ciclo = reader["Ciclo"].ToString();
                                    objalumno.Promedio = Convert.ToDecimal(reader["Promedio"]);
                                    objalumno.alumnoCurso = new List<AlumnoCurso>();
                                    Listadoalumno.Add(objalumno);
                                }
                            }
                            string mensajeSP = cmd.Parameters["@Mensaje"].Value.ToString();


                            resultado.IdRegistro = 0;
                            resultado.Mensaje = "ok"+mensajeSP;
                            resultado.DataList = Listadoalumno;
                        }
                        catch (Exception ex)
                        {
                            resultado.IdRegistro = -1;
                            resultado.Mensaje = ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;
            }
            return resultado;
        }

        public async Task<ResultadoTransaccion<Alumno>> Listar_X_ID(int IdAlumno)
        {
            ResultadoTransaccion<Alumno> resultado = new ResultadoTransaccion<Alumno>();
            try
            {
                using (SqlConnection cnn = conexionBD.AbrirConexion())
                {
                    cnn.Open();
                    using (SqlCommand cmd = new SqlCommand(SP_Alumno_Listar, cnn))
                    {
                        try
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@flgorden", 2);                        
                            cmd.Parameters.AddWithValue("@IdAlumno", IdAlumno);

                            cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;

                            Alumno objalumno = new Alumno();
                            objalumno.alumnoCurso = new List<AlumnoCurso>();

                            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                if (reader.Read())
                                {
                                    objalumno.IdAlumno = Convert.ToInt32(reader["IdAlumno"].ToString());
                                    objalumno.Nombres = reader["Nombres"].ToString();
                                    objalumno.NroDocumento = reader["Nrodocumento"].ToString();
                                    objalumno.Fecha = Convert.ToDateTime(reader["Fecha"].ToString());
                                    objalumno.Ciclo = reader["Ciclo"].ToString();
                                    objalumno.Promedio = Convert.ToDecimal(reader["Promedio"]);
                                }
                                //Lee el siguiente resultado
                                if (await reader.NextResultAsync())
                                {
                                    while (reader.Read())
                                    {
                                        AlumnoCurso objalumnoCurso = new AlumnoCurso();
                                        objalumnoCurso.IdAlumnoCurso = Convert.ToInt32(reader["IdAlumnoCurso"].ToString());
                                        objalumnoCurso.IdAlumno = Convert.ToInt32(reader["IdAlumno"].ToString());
                                        objalumnoCurso.Curso = reader["Curso"].ToString();
                                        objalumnoCurso.Nota = Convert.ToDecimal(reader["Nota"]);
                                        objalumnoCurso.FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"].ToString());
                                        objalumnoCurso.FechaActualizacion = Convert.ToDateTime(reader["FechaActualización"].ToString());

                                        objalumno.alumnoCurso.Add(objalumnoCurso);
                                    }
                                }
                            }
                            string mensajeSalida = cmd.Parameters["@Mensaje"].Value.ToString();
                            
                            resultado.IdRegistro = 0;
                            resultado.Mensaje = "ok"+mensajeSalida;
                            resultado.Data = objalumno;
                        }
                        catch (Exception ex)
                        {
                            resultado.IdRegistro = -1;
                            resultado.Mensaje = ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.IdRegistro = -1;
                resultado.Mensaje = ex.Message;
            }
            return resultado;
        
    }      
    }
}
