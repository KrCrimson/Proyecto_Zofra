<%@ Page Title="Reporte de Auditoría" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="ReporteAuditoria.aspx.cs" Inherits="Proyecto_Zofra.Pages.Admin.ReporteAuditoria" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2 class="page-title">Reporte de Auditoría</h2>

    <div class="card" style="background:#f9f9f9;">
        <div style="display:flex; gap:15px; align-items:flex-end;">
            <div style="flex:1;">
                <label style="font-weight:bold; font-size:13px; color:#555; display:block; margin-bottom:5px;">Buscar Documento (ID / Título)</label>
                <input type="text" class="form-control" placeholder="Término de búsqueda..." />
            </div>
            <div style="flex:1;">
                <label style="font-weight:bold; font-size:13px; color:#555; display:block; margin-bottom:5px;">Filtrar por Acción</label>
                <select class="form-control">
                    <option>Todas las acciones</option>
                    <option>FIRMA APLICADA</option>
                    <option>DOCUMENTO CREADO</option>
                    <option>RECHAZADO</option>
                </select>
            </div>
            <button type="button" class="btn">?? Buscar</button>
        </div>
    </div>

    <!-- Simulación de Tabla de Base de Datos -->
    <table class="table-modern">
        <thead>
            <tr>
                <th>Fecha / Hora</th>
                <th>Usuario</th>
                <th>Acción Realizada</th>
                <th>Doc. ID</th>
                <th>IP Cliente</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>14/05/2026 10:45 AM</td>
                <td>firmador</td>
                <td><span class="badge">FIRMA APLICADA</span></td>
                <td>DOC-003</td>
                <td>192.168.1.45</td>
            </tr>
            <tr>
                <td>14/05/2026 09:30 AM</td>
                <td>revisor</td>
                <td><span class="badge" style="background-color:#3498db;">APROBADO</span></td>
                <td>DOC-003</td>
                <td>192.168.1.12</td>
            </tr>
            <tr>
                <td>13/05/2026 15:20 PM</td>
                <td>registrador</td>
                <td><span class="badge" style="background-color:#7f8c8d;">CREADO</span></td>
                <td>DOC-003</td>
                <td>192.168.1.99</td>
            </tr>
        </tbody>
    </table>
</asp:Content>