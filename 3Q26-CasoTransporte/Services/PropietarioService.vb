Public Class PropietarioService
    Private ReadOnly _db As New DBHelper()
    Private ReadOnly _personaDB As New PersonaDB()

    Public Function ListarPropietarios() As List(Of Propietario)
        Return _propietarioDB.GetAll()
    End Function

    Public Function ObtenerPorId(id As Integer) As Propietario
        If id <= 0 Then
            Throw New ArgumentException("El ID del propietario no es válido.")
        End If
        Return _propietarioDB.GetById(id)
    End Function

    Public Sub GuardarPropietario(p As Propietario)
        ValidarPropietario(p)

        ' La persona tiene que existir por la llave foránea
        If _personaDB.GetById(p.IdPersona) Is Nothing Then
            Throw New ArgumentException("La persona seleccionada no existe.")
        End If

        ' Si ya es propietario se actualiza, si no se inserta
        If _propietarioDB.GetById(p.IdPersona) Is Nothing Then
            _propietarioDB.Insert(p)
        Else
            _propietarioDB.Update(p)
        End If
    End Sub

    Public Sub EliminarPropietario(id As Integer)
        If id <= 0 Then
            Throw New ArgumentException("Seleccione un registro válido para eliminar.")
        End If
        _propietarioDB.Delete(id)
    End Sub

    Public Sub ValidarPropietario(p As Propietario)
        If p Is Nothing Then Throw New ArgumentException("Datos requeridos.")
        If p.IdPersona <= 0 Then Throw New ArgumentException("Debe seleccionar una persona.")
        If Not String.IsNullOrWhiteSpace(p.Telefono) AndAlso p.Telefono.Length > 20 Then
            Throw New ArgumentException("El teléfono no puede tener más de 20 caracteres.")
        End If
        If Not String.IsNullOrWhiteSpace(p.Direccion) AndAlso p.Direccion.Length > 250 Then
            Throw New ArgumentException("La dirección no puede tener más de 250 caracteres.")
        End If
    End Sub


End Class
