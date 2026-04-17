using System;

namespace Proyecto_Zofra.App_Code.Entities
{
    /// <summary>
    /// Enumeradores globales del sistema (INT-1).
    /// </summary>
    public static class Enums
    {
        public static class CodigoEstado
        {
            public const string EN_REV = "EN_REV";       // En revisión
            public const string OBS = "OBS";             // Observado
            public const string EN_CORR = "EN_CORR";     // En corrección
            public const string APR_FIRMA = "APR_FIRMA"; // Aprobado para firma
            public const string EN_FIRMA = "EN_FIRMA";   // En firmado secuencial
            public const string FIRM_COM = "FIRM_COM";   // Firmado completamente
        }

        public static class TipoRol
        {
            public const string ADMIN = "ADMIN";
            public const string REGISTRADOR = "REGISTRADOR";
            public const string REVISOR = "REVISOR";
            public const string FIRMADOR = "FIRMADOR";
        }

        public static class TipoOperacion
        {
            public const string INSERCION = "I";
            public const string MODIFICACION = "M";
            public const string ELIMINACION = "E";
        }

        public static class TipoAccion
        {
            public const string LOGIN = "LOGIN";
            public const string REGISTRO_DOC = "REGISTRO_DOC";
            public const string OBSERVACION = "OBSERVACION";
            public const string CONFORMIDAD = "CONFORMIDAD";
            public const string CORRECCION = "CORRECCION";
            public const string FIRMA = "FIRMA";
            public const string DESCARGA = "DESCARGA";
        }
    }
}
