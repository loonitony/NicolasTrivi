<%@ Page Title="" Language="C#" MasterPageFile="~/Patron.Master" AutoEventWireup="true" CodeBehind="Buscar.aspx.cs" Inherits="Promedios.Buscar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .auto-style1 {
        width: 50%;
    }
    .auto-style2 {
        height: 33px;
            text-align: center;
        }
        .auto-style9 {
            height: 156px;
            text-align: left;
        }
        .auto-style12 {
            text-align: center;
            height: 29px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table align="center" class="auto-style1">
    <tr>
        <td class="auto-style12">
            <strong>Busqueda por Rut:</strong></td>
    </tr>
    <tr>
        <td class="auto-style12">
            <asp:TextBox ID="txtBuscarRut" runat="server" style="margin-left: 0px" Width="269px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="auto-style2">
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" style="margin-left: 0px" Width="94px" />
        </td>
    </tr>
    <tr>
        <td class="auto-style9">
            <asp:GridView ID="dgvBuscar" runat="server">
            </asp:GridView>
        </td>
    </tr>
</table>
</asp:Content>
