using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Proyecto_Zofra.App_Code.BLL;
using Proyecto_Zofra.App_Code.Entities;
// using Proyecto_Zofra.App_Code.DAL; // Se utilizará cuando hagamos la BLL de documentos.

namespace Proyecto_Zofra.Pages.Bandeja
{
    public partial class Bandeja : Page
    {
        protected global::System.Web.UI.WebControls.GridView grdDocumentos;
        protected string TextoBotonAccion = "Gestionar ?";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarBandeja();
            }
        }

        private void CargarBandeja()
        {
            SesionBLL sesion = new SesionBLL();
            string rolActual = sesion.ObtenerRolActual();
            string userActual = sesion.ObtenerLoginActual();

            if (string.IsNullOrEmpty(rolActual)) return;

            if (rolActual == Enums.TipoRol.FIRMADOR) TextoBotonAccion = "?? Firmar Documento";
            else if (rolActual == Enums.TipoRol.REVISOR) TextoBotonAccion = "??? Revisar Documento";
            else TextoBotonAccion = "?? Ver Detalle";

            // TODO INT-2: Cuando conectemos DocumentoBLL completo, aquí llamaremos a 
            // _docBll.ObtenerBandeja(userActual, rolActual) que a su vez llama a la FIR_VW_Bandeja[Rol] que aplique.

            // Por ahora simularemos la grilla vacía de bandeja hasta inyectar el SP, 
            // no queremos que rompa el Load si no hay Sp's.
            try 
            {
                System.Data.DataTable dtMock = new System.Data.DataTable();
                dtMock.Columns.Add("CodigoDocumento");
                dtMock.Columns.Add("Asunto");
                dtMock.Columns.Add("TipoDocumento");
                dtMock.Columns.Add("Estado");
                dtMock.Columns.Add("FechaRegistro", typeof(DateTime));
                dtMock.Columns.Add("IdDocumento");

                // Agregamos registros falsos dependiendo de quién esté logueado (solo de muestra)
                if (rolActual == Enums.TipoRol.FIRMADOR) {
                    dtMock.Rows.Add("RES-2024-001", "Aprobación de Presupuesto Anual", "RESOLUCION", "PENDIENTE DE FIRMA", DateTime.Now.AddHours(-2), "101");
                    dtMock.Rows.Add("MEM-2024-045", "Asignación de nuevo equipo", "MEMORANDUM", "PENDIENTE DE FIRMA", DateTime.Now.AddDays(-1), "102");
                }
                else if (rolActual == Enums.TipoRol.REVISOR) {
                    dtMock.Rows.Add("INF-2024-012", "Informe de Auditoría Externa Q1", "INFORME", "EN REVISION", DateTime.Now.AddMinutes(-30), "103");
                    dtMock.Rows.Add("RES-2024-002", "Contratación de Servicios IT", "RESOLUCION", "EN REVISION", DateTime.Now.AddHours(-5), "104");
                }
                else { // REGISTRADOR O CUALQUIER OTRO
                    dtMock.Rows.Add("MEM-2024-046", "Aviso de Vacaciones", "MEMORANDUM", "BORRADOR", DateTime.Now, "105");
                    dtMock.Rows.Add("INF-2024-013", "Avance de Obras ZOFRATACNA", "INFORME", "OBSERVADO", DateTime.Now.AddDays(-2), "106");
                }

                grdDocumentos.DataSource = dtMock; 
                grdDocumentos.DataBind();
            } 
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Fallo cargando bandeja: " + ex.Message);
            }
        }

        // Evento que se dispara al hacer click en el botón 'Gestionar' dentro de la grilla.
        protected void grdDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerDetalle")
            {
                string idDocumento = e.CommandArgument.ToString();

                // Obtenemos rol para decidir a dónde enviarlos (CU08 vs CU17 vs CU21)
                SesionBLL sesion = new SesionBLL();
                string miRol = sesion.ObtenerRolActual();

                if (miRol == Enums.TipoRol.FIRMADOR)
                {
                    Response.Redirect("~/Pages/Firma/FirmarDocumento.aspx?id=" + idDocumento);
                }
                else if (miRol == Enums.TipoRol.REVISOR)
                {
                    Response.Redirect("~/Pages/Revision/RevisarDocumento.aspx?id=" + idDocumento);
                }
                else
                {
                    Response.Redirect("~/Pages/Documento/DetalleDocumento.aspx?id=" + idDocumento);
                }
            }
        }
    }
}
