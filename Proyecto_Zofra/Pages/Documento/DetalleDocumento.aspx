<%@ Page Title="Detalle del Documento" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="DetalleDocumento.aspx.cs" Inherits="Proyecto_Zofra.Pages.Documento.DetalleDocumento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2 class="page-title">Vista de Seguimiento del Documento</h2>

    <div class="card" style="max-width: 800px; margin: auto;">
        <h3 style="margin-top:0; color:#0b3d91;">Información General</h3>
        <table class="table-modern">
            <tr>
                <td style="width:25%; font-weight:bold;">Cód. Documento:</td><td>DOC-XXXX</td>
                <td style="width:25%; font-weight:bold;">Fecha Creación:</td><td>10/10/2026</td>
            </tr>
            <tr>
                <td style="font-weight:bold;">Asunto:</td><td colspan="3">Nuevas directrices de importaciones Zofra...</td>
            </tr>
            <tr>
                <td style="font-weight:bold;">Estado Actual:</td><td colspan="3"><span class="badge" style="background:#8e44ad;">EN SEGUIMIENTO</span></td>
            </tr>
            <tr>
                <td style="font-weight:bold;">Autor/Propietario:</td><td>Registrador XYZ</td>
                <td style="font-weight:bold;">Documento PDF:</td><td><a href="#">?? Ver Archivo Subido</a></td>
            </tr>
        </table>

        <h3 style="color:#0b3d91; margin-top:30px;">Historial de Atenciones</h3>
        <ul style="border-left: 3px solid #ccc; padding-left: 20px; list-style-type: none;">
            <li style="margin-bottom: 20px;">
                <strong>? Aprobado por Gerente</strong><br/>
                <span style="color:#888; font-size:12px;">22 de Octubre 14:00 PM</span><br/>
                <em>El documento está correcto según la evaluación.</em>
            </li>
            <li>
                <strong>?? Creado y Subido por Registrador Central</strong><br/>
                <span style="color:#888; font-size:12px;">22 de Octubre 09:30 AM</span>
            </li>
        </ul>

        <div style="margin-top: 30px; text-align:right;">
            <a href="~/Pages/Bandeja/Bandeja.aspx" runat="server" style="color:#e74c3c; font-weight:bold; text-decoration:none;">? Volver a la Bandeja</a>
        </div>
    </div>
</asp:Content>