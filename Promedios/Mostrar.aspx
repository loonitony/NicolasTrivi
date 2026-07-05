<%@ Page Title="" Language="C#" MasterPageFile="~/Patron.Master" AutoEventWireup="true" CodeBehind="Mostrar.aspx.cs" Inherits="Promedios.Mostrar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .auto-style1 {
        width: 100%;
    }
    .auto-style2 {
        text-align: center;
        font-size: x-large;
    }
        .auto-style5 {
            height: 35px;
        }
        .auto-style6 {
            text-align: center;
        }
        .auto-style7 {
            height: 35px;
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1" align="center">
    <tr>
        <td class="auto-style2" colspan="3"><strong>Datos de Alumnos</strong></td>
    </tr>
    <tr>
        <td class="auto-style7"></td>
        <td class="auto-style6">
            <asp:GridView ID="dgvAlumnos" runat="server"></asp:GridView>
        </td>
        <td class="auto-style5"></td>
    </tr>
    </table>
</asp:Content>
