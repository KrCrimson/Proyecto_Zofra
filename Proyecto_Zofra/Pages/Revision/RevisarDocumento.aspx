<%@ Page Title="Revisar Documento" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="RevisarDocumento.aspx.cs" Inherits="Proyecto_Zofra.Pages.Revision.RevisarDocumento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2 class="page-title">Flujo de Revisión: Aprobar u Observar</h2>

    <div style="display:flex; gap:20px;">
        <div class="card" style="flex:2;">
            <h3 style="margin-top:0; color:#e67e22;">Detalle Documento a Revisar</h3>
            <p><strong>Cód. Documento:</strong> DOC-XXXX</p>
            <p><strong>Asunto:</strong> Solicitud Peticionaria Pendiente de Aprobación...</p>
            <hr style="border:0; border-top:1px solid #eee; margin:15px 0;"/>
            <div style="background:#f5f6fa; padding:40px; text-align:center; border:1px dashed #ccc; border-radius:4px;">
                <span style="font-size:40px;">????</span><br/>
                <a href="#" style="color:#0b3d91; font-weight:bold;">Visualizar/Descargar PDF Adjunto</a>
            </div>
        </div>

        <div class="card" style="flex:1; background:#fef9eb;">
            <h3 style="margin-top:0; color:#d35400;">Tomar Decisión</h3>

            <div class="form-group">
                <label>Comentarios/Observaciones (Opcional si se aprueba):</label>
                <textarea class="form-control" rows="4" placeholder="Indicar si falta información o si está todo correcto..."></textarea>
            </div>

            <div style="margin-top:30px; display:flex; flex-direction:column; gap:10px;">
                <button type="button" class="btn" style="background-color:#2980b9;">? Aprobar Documento</button>
                <button type="button" class="btn" style="background-color:#c0392b;">? Observar (Rechazar)</button>
            </div>
        </div>
    </div>
</asp:Content>