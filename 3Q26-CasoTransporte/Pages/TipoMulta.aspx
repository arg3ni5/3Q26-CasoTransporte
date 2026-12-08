<%@ Page Title="Tipos de multa" Language="vb"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="false"
    CodeBehind="TipoMultaDB.vb"
    Inherits="_3Q26_CasoTransporte.TiposMulta" %>

<asp:Content ID="BodyContent" 
    ContentPlaceHolderID="MainContent" 
    runat="server">

    <%-- TODO Grupo C: reemplazar este aviso por el formulario y el GridView del módulo --%>

    <%-- SECCIÓN REALIZADA POR OLDEMAR H --%>

    <div class="container-fluid mt-4">

        <h2 class="fw-bold">Tipos de multa</h2>

        <p class="text-muted">
            Administración del catálogo de infracciones.
        </p>

        <%-- Formulario --%>

        <div class="card shadow-sm border-0 mb-4">

            <div class="card-header bg-primary text-white">
                <h5 class="mb-0">Información del tipo de multa</h5>
            </div>

            <div class="card-body">
                <div class="row g-3">

                    <%-- Código --%>

                    <div class="col-md-2">

                        <asp:Label runat="server"
                            AssociatedControlID="txtIdTipoMulta"
                            CssClass="form-label fw-bold"
                            Text="Código" />

                        <asp:TextBox ID="txtIdTipoMulta"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true"
                            placeholder="Automático" />

                    </div>

                    <%-- Descripción --%>

                    <div class="col-md-6">

                        <asp:Label runat="server"
                            AssociatedControlID="txtDescripcion"
                            CssClass="form-label fw-bold"
                            Text="Descripción de la multa" />

                        <asp:TextBox ID="txtDescripcion"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="200"
                            placeholder="Ingrese la descripción" />

                        <asp:RequiredFieldValidator
                            ID="rfvDescripcion"
                            runat="server"
                            ControlToValidate="txtDescripcion"
                            ErrorMessage="Ingrese la descripción."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="Multas" />

                    </div>

                    <%-- Monto --%>

                    <div class="col-md-4">

                        <asp:Label runat="server"
                            AssociatedControlID="txtMontoBase"
                            CssClass="form-label fw-bold"
                            Text="Monto base" />

                        <div class="input-group">

                            <span class="input-group-text">₡</span>

                            <asp:TextBox ID="txtMontoBase"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                min="0"
                                step="0.01"
                                placeholder="0.00" />

                        </div>

                        <asp:RequiredFieldValidator
                            ID="rfvMontoBase"
                            runat="server"
                            ControlToValidate="txtMontoBase"
                            ErrorMessage="Ingrese el monto de la multa."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="Multas" />

                    </div>

                    <%-- Estado --%>

                    <div class="col-md-3">

                        <asp:Label runat="server"
                            AssociatedControlID="ddlEstado"
                            CssClass="form-label fw-bold"
                            Text="Estado" />

                        <asp:DropDownList ID="ddlEstado"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Text="Activo" Value="1" />
                            <asp:ListItem Text="Inactivo" Value="0" />

                        </asp:DropDownList>

                    </div>

                </div>

                <hr />

                <%-- Botones --%>

                <div class="d-flex flex-wrap gap-2">

                    <asp:Button ID="btnGuardar"
                        runat="server"
                        Text="Guardar tipo de multa"
                        CssClass="btn btn-success"
                        ValidationGroup="Multas" />

                    <asp:Button ID="btnActualizar"
                        runat="server"
                        Text="Actualizar tipo de multa"
                        CssClass="btn btn-primary"
                        ValidationGroup="Multas"
                        Enabled="false" />

                    <asp:Button ID="btnLimpiar"
                        runat="server"
                        Text="Limpiar formulario"
                        CssClass="btn btn-outline-secondary"
                        CausesValidation="false" />

                </div>

            </div>

        </div>

        <%-- Catálogo de tipos de multa --%>

        <div class="card shadow-sm border-0">

            <div class="card-header bg-dark text-white">

                <h5 class="mb-0">Tipos de multa registrados</h5>

            </div>

            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="gvTiposMulta"
                        runat="server"
                        AutoGenerateColumns="false"
                        DataKeyNames="IdTipoMulta"
                        CssClass="table table-striped table-hover table-bordered align-middle"
                        GridLines="None"
                        AllowPaging="true"
                        PageSize="10"
                        EmptyDataText="No existen tipos de multa registrados.">

                        <HeaderStyle CssClass="table-dark" />

                        <SelectedRowStyle CssClass="table-primary" />

                        <PagerStyle CssClass="text-center" />

                        <Columns>

                            <%-- Código --%>

                            <asp:BoundField
                                DataField="IdTipoMulta"
                                HeaderText="Código" />

                            <%-- Descripción --%>

                            <asp:BoundField
                                DataField="Descripcion"
                                HeaderText="Descripción de la multa" />

                            <%-- Monto económico --%>

                            <asp:BoundField
                                DataField="MontoBase"
                                HeaderText="Monto base"
                                DataFormatString="₡{0:N2}"
                                ItemStyle-HorizontalAlign="Right" />

                            <%-- Estado --%>

                            <asp:TemplateField HeaderText="Estado">

                                <ItemTemplate>

                                    <span class='<%# If(
                                        Convert.ToBoolean(Eval("Activo")),
                                        "badge bg-success",
                                        "badge bg-danger") %>'>

                                        <%# If(
                                            Convert.ToBoolean(Eval("Activo")),
                                            "Activo",
                                            "Inactivo") %>

                                    </span>

                                </ItemTemplate>

                                <ItemStyle HorizontalAlign="Center" />

                            </asp:TemplateField>

                            <%-- Seleccionar registro --%>

                            <asp:TemplateField HeaderText="Acciones">

                                <ItemTemplate>

                                    <asp:LinkButton
                                        ID="btnSeleccionar"
                                        runat="server"
                                        Text="Seleccionar"
                                        CommandName="Select"
                                        CssClass="btn btn-outline-primary btn-sm"
                                        CausesValidation="false" />

                                </ItemTemplate>

                                <ItemStyle HorizontalAlign="Center" />

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </div>

    
    <div class="alert alert-info mt-3">

        <strong>Módulo pendiente · Grupo C.</strong>
        Mantenimiento del catálogo de tipos de multa: descripción, monto base y estado activo/inactivo. Un tipo con multas asociadas no se elimina: se desactiva.
        <hr />
        <span class="small">Archivos del módulo: <code>Models/TipoMulta.vb</code> · <code>Database/TipoMultaDB.vb</code> · <code>Services/TipoMultaService.vb</code> · <code>Pages/TiposMulta.aspx</code></span>
    </div>

    
</asp:Content>
