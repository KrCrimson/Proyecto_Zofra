using System;
using System.Data;
using System.Data.SqlClient;
using Proyecto_Zofra.App_Code.Entities;

namespace Proyecto_Zofra.App_Code.DAL
{
    /// <summary>
    /// Capa de Acceso a Datos específica para la tabla Documento.
    /// Consume exclusivamente Stored Procedures.
    /// </summary>
    public class DocumentoDAL : ConexionDB
    {
        /// <summary>
        /// Inserta un nuevo Documento en la Base de Datos utilizando Documento_Registrar.
        /// </summary>
        /// <param name="doc">Modelo Documento con la información inicial.</param>
        /// <returns>El IdDocumento generado (@@IDENTITY).</returns>
        public int RegistrarDocumento(Documento doc)
        {
            int nuevoId = 0;
            using (SqlConnection cx = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("Documento_Registrar", cx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Asunto", doc.Asunto ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TipoDocumento", doc.TipoDocumento ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@AreaResponsable", doc.AreaResponsable ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CodigoDocumento", doc.CodigoDocumento ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@RutaArchivoPDF", doc.RutaArchivoPDF ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdEstado", doc.IdEstado ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Version", doc.Version);
                    cmd.Parameters.AddWithValue("@CreadoPor", doc.CreadoPor ?? (object)DBNull.Value);
                    // Retorno del scope identity
                    SqlParameter outParamId = new SqlParameter("@NuevoIdDocumento", SqlDbType.Int);
                    outParamId.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParamId);

                    cx.Open();
                    cmd.ExecuteNonQuery();

                    if (outParamId.Value != DBNull.Value)
                    {
                        nuevoId = Convert.ToInt32(outParamId.Value);
                    }
                }
            }
            return nuevoId;
        }

        // Más adelante, podemos añadir métodos para invocar:
        // - Documento_Corregir
        // - Documento_ObtenerBandeja
        // - Documento_ObtenerDetalle
    }
}
