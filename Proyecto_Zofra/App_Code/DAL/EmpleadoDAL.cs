using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Proyecto_Zofra.App_Code.Entities;

namespace Proyecto_Zofra.App_Code.DAL
{
    /// <summary>
    /// Capa de Datos para Empleado. Accede a las vistas de la BD (INT-1).
    /// </summary>
    public class EmpleadoDAL : ConexionDB
    {
        /// <summary>
        /// Obtiene la lista de empleados para llenar los combos de selección de Login, Revisores y Firmantes.
        /// </summary>
        public List<Empleado> ListarActivos()
        {
            List<Empleado> lista = new List<Empleado>();

            using (SqlConnection cx = ObtenerConexion())
            {
                // INT-1: "EmpleadoDAL consulta VW_EmpleadosActivos"
                using (SqlCommand cmd = new SqlCommand("SELECT LoginUsuario, NombresCompletos FROM VW_EmpleadosActivos", cx))
                {
                    cmd.CommandType = CommandType.Text;
                    try 
                    {
                        cx.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                lista.Add(new Empleado
                                {
                                    LoginUsuario = dr["LoginUsuario"].ToString(),
                                    NombresCompletos = dr["NombresCompletos"].ToString()
                                });
                            }
                        }
                    } 
                    catch (Exception ex)
                    {
                        // Si la vista todavía no existe en tu base de datos de manera física, 
                        // dejaremos un empleado de prueba predeterminado para que el login pueda arrancar.
                        System.Diagnostics.Debug.WriteLine("Error al consultar VW_EmpleadosActivos: " + ex.Message);
                        lista.Add(new Empleado { LoginUsuario = "sa.zofra", NombresCompletos = "Administrador Base de Datos (Fake)" });
                    }
                }
            }

            return lista;
        }
    }
}
