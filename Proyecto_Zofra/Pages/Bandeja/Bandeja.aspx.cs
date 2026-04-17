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

            // TODO INT-2: Cuando conectemos DocumentoBLL completo, aquí llamaremos a 
            // _docBll.ObtenerBandeja(userActual, rolActual) que a su vez llama a la FIR_VW_Bandeja[Rol] que aplique.

            // Por ahora simularemos la grilla vacía de bandeja hasta inyectar el SP, 
            // no queremos que rompa el Load si no hay Sp's.
            try 
            {
                grdDocumentos.DataSource = new System.Data.DataTable(); // Mock data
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
                else
                {
                    Response.Redirect("~/Pages/Documento/DetalleDocumento.aspx?id=" + idDocumento);
                }
            }
        }
    }
}
