<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Personas.aspx.cs" Inherits="Asi1JustSolano.Vistas.Personas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Mantenimiento de Personas</title>
    <link href="../Estilos/site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <div class="page">
        <div class="card">
            <h1 class="title">Mantenimiento de Personas</h1>

            <asp:ValidationSummary ID="vs1" runat="server" CssClass="alert alert-error"
                HeaderText="Por favor revise lo siguiente:" />

            <asp:Label ID="lblMsg" runat="server" CssClass="alert" Visible="false" />

            <asp:HiddenField ID="hfId" runat="server" />

            <div class="grid">
                <div class="field">
                    <label>Nombre</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="input" />
                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                        ControlToValidate="txtNombre" ErrorMessage="Nombre es requerido."
                        CssClass="val" Display="Dynamic" />
                </div>

                <div class="field">
                    <label>Apellido</label>
                    <asp:TextBox ID="txtApellido" runat="server" CssClass="input" />
                    <asp:RequiredFieldValidator ID="rfvApellido" runat="server"
                        ControlToValidate="txtApellido" ErrorMessage="Apellido es requerido."
                        CssClass="val" Display="Dynamic" />
                </div>

                <div class="field">
                    <label>Correo</label>
                    <asp:TextBox ID="txtCorreo" runat="server" CssClass="input" TextMode="Email" />
                    <asp:RequiredFieldValidator ID="rfvCorreo" runat="server"
                        ControlToValidate="txtCorreo" ErrorMessage="Correo es requerido."
                        CssClass="val" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revCorreo" runat="server"
                        ControlToValidate="txtCorreo"
                        ErrorMessage="Formato de correo inválido."
                        CssClass="val" Display="Dynamic"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
                </div>

                <div class="field">
                    <label>Teléfono</label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="input" />
                    <asp:RequiredFieldValidator ID="rfvTelefono" runat="server"
                        ControlToValidate="txtTelefono" ErrorMessage="Teléfono es requerido."
                        CssClass="val" Display="Dynamic" />
                </div>

                <div class="field field-full">
                    <label>Dirección</label>
                    <asp:TextBox ID="txtDireccion" runat="server" CssClass="input" />
                    <asp:RequiredFieldValidator ID="rfvDireccion" runat="server"
                        ControlToValidate="txtDireccion" ErrorMessage="Dirección es requerida."
                        CssClass="val" Display="Dynamic" />
                </div>
            </div>

            <div class="actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card">
            <h2 class="subtitle">Listado</h2>

            <asp:GridView ID="gvPersonas" runat="server" AutoGenerateColumns="false"
                CssClass="table" DataKeyNames="Id"
                OnRowCommand="gvPersonas_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="Direccion" HeaderText="Dirección" />

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" Text="Editar" CssClass="link"
                                CommandName="EDITAR" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" />
                            &nbsp;|&nbsp;
                            <asp:LinkButton runat="server" Text="Eliminar" CssClass="link link-danger"
                                CommandName="ELIMINAR" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                OnClientClick="return confirm('¿Seguro que desea eliminar este registro?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</form>
</body>
</html>