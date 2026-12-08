' Grupo A: módulo de Propietarios.
' La página ya está protegida: hereda de BasePage, así que sin sesión redirige al Login.
' Reglas: la página solo llama a PropietarioService y muestra mensajes con SwalUtils
' (atrapar ArgumentException -> SwalUtils.ShowWarning, Exception -> SwalUtils.ShowError).
Imports System.Linq

Public Class Propietarios
    Inherits System.Web.UI.Page

    Private ReadOnly _service As New PropietarioService()
    Private ReadOnly _personaService As New PersonaService()

    ' Cargar página
    Protected Sub Page_Load(ByVal sender As Object,
                            ByVal e As System.EventArgs) Handles Me.Load

        If Not SesionUtils.EsAdministrador Then
            divFormulario.Visible = True
            gvPropietarios.Columns(6).Visible = True
        Else
            divFormulario.Visible = False
            gvPropietarios.Columns(6).Visible = False
        End If

        If Not IsPostBack Then
            CargarPersonas()
            CargarGrid()
        End If

    End Sub

    ' ID de edición
    Private Property IdPersonaEditar As Integer
        Get
            Return If(ViewState("IdPersonaEditar") IsNot Nothing,
                      Convert.ToInt32(ViewState("IdPersonaEditar")), 0)
        End Get
        Set(value As Integer)
            ViewState("IdPersonaEditar") = value
        End Set
    End Property

    ' Cargar personas
    Private Sub CargarPersonas(Optional idSeleccionado As Integer = 0)

        Try

            Dim propietarios = _service.ListarPropietarios()

            Dim idsPropietarios As New HashSet(Of Integer)(
                propietarios.Select(Function(p) p.IdPersona))

            Dim personas = _personaService.ListarPersonas().
                Where(Function(p) Not idsPropietarios.Contains(p.IdPersona) OrElse
                                  p.IdPersona = idSeleccionado).
                ToList()

            ddlPersona.DataSource = personas
            ddlPersona.DataTextField = "NombreCompleto"
            ddlPersona.DataValueField = "IdPersona"
            ddlPersona.DataBind()

            ddlPersona.Items.Insert(0,
                New ListItem("-- Seleccione una persona --", "0"))

            If idSeleccionado > 0 Then
                If ddlPersona.Items.FindByValue(idSeleccionado.ToString()) IsNot Nothing Then
                    ddlPersona.SelectedValue = idSeleccionado.ToString()
                End If
            End If

        Catch ex As Exception
            SwalUtils.ShowError(Me, "Error al cargar personas: " & ex.Message)
        End Try

    End Sub

    ' Guardar propietario
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        If SesionUtils.EsAdministrador Then Return

        Try

            Dim esEdicion As Boolean = IdPersonaEditar > 0

            Dim idPersona As Integer

            If esEdicion Then
                idPersona = IdPersonaEditar
            Else
                idPersona = Convert.ToInt32(ddlPersona.SelectedValue)
            End If

            Dim p As New Propietario With {
                .IdPersona = idPersona,
                .Telefono = txtTelefono.Text.Trim(),
                .Direccion = txtDireccion.Text.Trim()
            }

            _service.GuardarPropietario(p, esEdicion)

            LimpiarFormulario()
            CargarGrid()

            SwalUtils.ShowSuccess(Me,
                If(esEdicion,
                   "Registro actualizado correctamente.",
                   "Registro insertado correctamente."))

        Catch ex As Exception
            SwalUtils.ShowError(Me, ex.Message)
        End Try

    End Sub

    ' Cancelar
    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)

        LimpiarFormulario()

    End Sub

    ' Acciones del GridView
    Protected Sub gvPropietarios_RowCommand(
        sender As Object,
        e As GridViewCommandEventArgs)

        If SesionUtils.EsAdministrador Then Return

        If e.CommandName = "Seleccionar" OrElse
           e.CommandName = "Eliminar" Then

            Try

                Dim id As Integer = Convert.ToInt32(e.CommandArgument)

                If e.CommandName = "Seleccionar" Then

                    Dim p As Propietario = _service.ObtenerPorId(id)

                    If p IsNot Nothing Then

                        IdPersonaEditar = p.IdPersona

                        CargarPersonas(p.IdPersona)

                        ddlPersona.Enabled = False

                        txtTelefono.Text = p.Telefono
                        txtDireccion.Text = p.Direccion

                        lblTituloForm.Text =
                            $"Editando Propietario (ID: {p.IdPersona})"

                        btnGuardar.Text = "Actualizar"

                    End If

                ElseIf e.CommandName = "Eliminar" Then

                    _service.EliminarPropietario(id)

                    If IdPersonaEditar = id Then
                        LimpiarFormulario()
                    Else
                        CargarPersonas(IdPersonaEditar)
                    End If

                    CargarGrid()

                    SwalUtils.ShowSuccess(Me,
                        "Registro eliminado correctamente.")

                End If

            Catch ex As Exception
                SwalUtils.ShowError(Me, ex.Message)
            End Try

        End If

    End Sub

    ' Paginación
    Protected Sub gvPropietarios_PageIndexChanging(
        sender As Object,
        e As GridViewPageEventArgs)

        gvPropietarios.PageIndex = e.NewPageIndex

        CargarGrid()

    End Sub

    ' Cargar propietarios
    Private Sub CargarGrid()

        Try

            Dim propietarios = _service.ListarPropietarios()

            Dim ultimaPagina As Integer =
                Math.Max(0, CInt(Math.Ceiling(
                    propietarios.Count / CDbl(gvPropietarios.PageSize))) - 1)

            If gvPropietarios.PageIndex > ultimaPagina Then
                gvPropietarios.PageIndex = ultimaPagina
            End If

            gvPropietarios.DataSource = propietarios
            gvPropietarios.DataBind()

        Catch ex As Exception
            SwalUtils.ShowError(Me,
                "Error al cargar datos: " & ex.Message)
        End Try

    End Sub

    ' Limpiar formulario
    Private Sub LimpiarFormulario()

        IdPersonaEditar = 0

        ddlPersona.Enabled = True

        txtTelefono.Text = ""
        txtDireccion.Text = ""

        lblTituloForm.Text = "Nuevo Propietario"
        btnGuardar.Text = "Guardar"

        CargarPersonas()

    End Sub

End Class
