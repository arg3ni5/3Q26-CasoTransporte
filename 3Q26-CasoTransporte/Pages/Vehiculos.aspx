<%@ Page Title="Vehículos" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="Vehiculos.aspx.vb" Inherits="_3Q26_CasoTransporte.Vehiculos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-3">Gestión de Vehiculos</h2>
    <div class="card mb-4">

        <div class="card-header bg-primary text-white">
            <asp:Label ID="lblTituloForm" runat="server" Text="Nuevo Vehiculo" />
        </div>

        <div class="card-body row g-3" runat="server" id="divFormulario" visible="false">
            <div class="col-md-4">
                <label>Placa</label>
                <asp:TextBox ID="txtPlaca" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-4">
                <label>Marca</label>
                <asp:TextBox ID="txtMarca" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-4">
                <label>Modelo</label>
                <asp:TextBox ID="txtModelo" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6">
                <label>Id Propietario</label>
                <asp:TextBox ID="txtIdPropietario" runat="server" CssClass="form-control" TextMode="Number" />
            </div>

            <div class="col-md-3 d-flex align-items-end gap-2">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-success w-100" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Cancelar" CssClass="btn btn-secondary w-100" OnClick="btnLimpiar_Click" />
            </div>
        </div>


        <div class="card-body row g-3">
            <asp:GridView ID="gvVehiculos" runat="server"
                CssClass="table"
                AllowPaging="True" AutoGenerateColumns="False"
                DataKeyNames="IdVehiculo" 
                OnRowCommand="gvVehiculos_RowCommand">
                <Columns>
                    <asp:BoundField DataField="IdVehiculo" HeaderText="Id" InsertVisible="False" ReadOnly="True" SortExpression="IdVehiculo" />
                    <asp:BoundField DataField="Placa" HeaderText="Placa" SortExpression="Placa" />
                    <asp:BoundField DataField="Marca" HeaderText="Marca" SortExpression="Marca" />
                    <asp:BoundField DataField="Modelo" HeaderText="Modelo" SortExpression="Modelo" />
                    <asp:BoundField DataField="IdPropietario" HeaderText="Id Propietario" SortExpression="IdPropietario" />
                    <asp:TemplateField HeaderText="Acciones" Visible="false">
                        <ItemTemplate>
                            <asp:Button ID="btnSeleccionar" runat="server" Text="Editar" CommandName="Seleccionar" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-sm btn-warning me-1" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('¿Eliminar este registro?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>