<%@ Page Title="Propietarios" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Propietarios.aspx.vb" Inherits="_3Q26_CasoTransporte.Propietarios" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-3">Gestión de Propietarios</h2>

    <div class="card mb-4">

        <%-- Encabezado --%>
        <div class="card-header bg-primary text-white">
            <asp:Label ID="lblTituloForm" runat="server"
                Text="Nuevo Propietario" />
        </div>

        <%-- Formulario --%>
        <div class="card-body row g-3" runat="server"
            id="divFormulario" visible="false">

            <div class="col-md-6">
                <label>Persona</label>
                <asp:DropDownList ID="ddlPersona" runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-md-6">
                <label>Teléfono</label>
                <asp:TextBox ID="txtTelefono" runat="server"
                    CssClass="form-control" TextMode="Phone" />
            </div>

            <div class="col-md-9">
                <label>Dirección</label>
                <asp:TextBox ID="txtDireccion" runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine" Rows="2" />
            </div>

            <%-- Botones --%>
            <div class="col-md-3 d-flex align-items-end gap-2">

                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar"
                    CssClass="btn btn-success w-100"
                    OnClick="btnGuardar_Click" />

                <asp:Button ID="btnLimpiar" runat="server"
                    Text="Cancelar"
                    CssClass="btn btn-secondary w-100"
                    OnClick="btnLimpiar_Click"
                    CausesValidation="false" />

            </div>

        </div>

        <%-- Listado --%>
        <div class="card-body row g-3">

            <div class="table-responsive">

                <asp:GridView ID="gvPropietarios" runat="server"
                    CssClass="table"
                    AllowPaging="True"
                    PageSize="10"
                    AutoGenerateColumns="False"
                    DataKeyNames="IdPersona"
                    EmptyDataText="No hay propietarios registrados."
                    OnRowCommand="gvPropietarios_RowCommand"
                    OnPageIndexChanging="gvPropietarios_PageIndexChanging">

                    <Columns>

                        <asp:BoundField
                            DataField="IdPersona"
                            HeaderText="Id"
                            ReadOnly="True" />

                        <asp:BoundField
                            DataField="Identificacion"
                            HeaderText="Identificación" />

                        <asp:BoundField
                            DataField="NombreCompleto"
                            HeaderText="Nombre Completo" />

                        <asp:BoundField
                            DataField="Correo"
                            HeaderText="Correo" />

                        <asp:BoundField
                            DataField="Telefono"
                            HeaderText="Teléfono" />

                        <asp:BoundField
                            DataField="Direccion"
                            HeaderText="Dirección" />

                        <asp:TemplateField HeaderText="Acciones"
                            Visible="false">

                            <ItemTemplate>

                                <asp:Button ID="btnSeleccionar"
                                    runat="server"
                                    Text="Editar"
                                    CommandName="Seleccionar"
                                    CommandArgument='<%# Eval("IdPersona") %>'
                                    CssClass="btn btn-sm btn-warning me-1" />

                                <asp:Button ID="btnEliminar"
                                    runat="server"
                                    Text="Eliminar"
                                    CommandName="Eliminar"
                                    CommandArgument='<%# Eval("IdPersona") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('¿Eliminar este propietario?');" />

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>

</asp:Content>
