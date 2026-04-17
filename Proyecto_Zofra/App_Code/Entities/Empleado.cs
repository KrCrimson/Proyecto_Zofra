using System;

namespace Proyecto_Zofra.App_Code.Entities
{
    /// <summary>
    /// Entidad que representa a un Empleado (INT-1).
    /// </summary>
    public class Empleado
    {
        public string LoginUsuario { get; set; }
        public string NombresCompletos { get; set; }
        public string Correo { get; set; }
        public string Area { get; set; }
        public bool Activo { get; set; }
    }
}
