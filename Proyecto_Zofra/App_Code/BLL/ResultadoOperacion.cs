using System;

namespace Proyecto_Zofra.App_Code.BLL
{
    /// <summary>
    /// Clase Helper para estandarizar las respuestas de la capa de lógica de negocio (BLL).
    /// </summary>
    public class ResultadoOperacion
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public int IdGenerado { get; set; }
        public object Data { get; set; }

        public ResultadoOperacion()
        {
            Exito = false;
            Mensaje = string.Empty;
            IdGenerado = 0;
        }
    }
}
