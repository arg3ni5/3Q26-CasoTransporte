
Imports System.Data.SqlClient

Public Class Vehiculos
    Inherits BasePage

    Private ReadOnly _service As New VehiculoService()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not SesionUtils.EsAdministrador Then
            divFormulario.Visible = True
            gvVehiculos.Columns(5).Visible = True
        End If

        If Not IsPostBack Then
            CargarGrid()
        End If
    End Sub

    Private Property IdVehiculoEditar As Integer
        Get
            Return If(ViewState("IdVehiculoEditar") IsNot Nothing, Convert.ToInt32(ViewState("IdVehiculoEditar")), 0)
        End Get
        Set(value As Integer)
            ViewState("IdVehiculoEditar") = value
        End Set
    End Property

    Protected Sub btnGuardar1_Click(sender As Object, e As EventArgs)

        Dim v As New Vehiculo With {
            .Placa = txtPlaca.Text.Trim(),
            .Marca = txtMarca.Text.Trim(),
            .Modelo = txtModelo.Text.Trim(),
            .IdPropietario = Convert.ToInt32(txtIdPropietario.Text.Trim())
        }

        _service.GuardarVehiculo(v)

        SwalUtils.ShowSuccess(Me, "Vehiculo guardado correctamente.")
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try

            Dim v As New Vehiculo With {
                .IdVehiculo = IdVehiculoEditar,
                .Placa = txtPlaca.Text.Trim(),
                .Marca = txtMarca.Text.Trim(),
                .Modelo = txtModelo.Text.Trim(),
                .IdPropietario = Convert.ToInt32(txtIdPropietario.Text.Trim())
            }

            Dim esEdicion As Boolean = (Me.IdVehiculoEditar > 0)
            _service.GuardarVehiculo(v)

            LimpiarFormulario()
            CargarGrid()
            SwalUtils.ShowSuccess(Me, If(esEdicion, "Registro actualizado.", "Registro insertado."))
        Catch ex As Exception
            SwalUtils.ShowError(Me, ex.Message)
        End Try
    End Sub

    Protected Sub gvVehiculos_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

    End Sub

    Protected Sub gvVehiculos_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Seleccionar" OrElse e.CommandName = "Eliminar" Then
            Try
                Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
                Dim id As Integer = Convert.ToInt32(gvVehiculos.DataKeys(rowIndex).Value)


                If e.CommandName = "Seleccionar" Then
                    Dim v As Vehiculo = _service.ObtenerPorId(id)
                    If v IsNot Nothing Then
                        Me.IdVehiculoEditar = v.IdVehiculo
                        txtPlaca.Text = v.Placa
                        txtMarca.Text = v.Marca
                        txtModelo.Text = v.Modelo
                        txtIdPropietario.Text = v.IdPropietario.ToString()
                        lblTituloForm.Text = $"Editando Vehiculo (ID: {v.IdVehiculo})"
                        btnGuardar.Text = "Actualizar"
                    End If
                ElseIf e.CommandName = "Eliminar" Then
                    _service.EliminarVehiculo(id)
                    If Me.IdVehiculoEditar = id Then LimpiarFormulario()
                    CargarGrid()
                    SwalUtils.ShowSuccess(Me, "Registro eliminado correctamente.")
                End If
            Catch ex As Exception
                SwalUtils.ShowError(Me, ex.Message)
            End Try
        End If
    End Sub

    Private Sub CargarGrid()
        Try
            gvVehiculos.DataSource = _service.ListarVehiculos()
            gvVehiculos.DataBind()
        Catch ex As Exception
            SwalUtils.ShowError(Me, "Error al cargar datos: " & ex.Message)
        End Try
    End Sub
    Private Sub LimpiarFormulario()
        Me.IdVehiculoEditar = 0
        txtPlaca.Text = ""
        txtMarca.Text = ""
        txtModelo.Text = ""
        txtIdPropietario.Text = ""
        lblTituloForm.Text = "Nuevo Vehiculo"
        btnGuardar.Text = "Guardar"
    End Sub

End Class