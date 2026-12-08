Public Class TipoMultaService
    Private ReadOnly _db As New TipoMultaDB()

    Public Function ListarTiposMulta() As List(Of TipoMulta)
        Return _db.GetAll()
    End Function

    Public Function ObtenerPorId(id As Integer) As TipoMulta
        Return _db.GetById(id)
    End Function

    ' Inserta (IdTipoMulta = 0) o actualiza un tipo de multa
    Public Sub Guardar(t As TipoMulta)
        t.Descripcion = If(t.Descripcion, "").Trim()

        If t.Descripcion = "" Then
            Throw New ArgumentException("La descripción es obligatoria.")
        End If
        If t.MontoBase <= 0 Then
            Throw New ArgumentException("El monto base debe ser mayor que 0.")
        End If

        ' La descripción no puede repetirse (al editar se ignora el propio registro)
        Dim existente As TipoMulta = _db.GetByDescripcion(t.Descripcion)
        If existente IsNot Nothing AndAlso existente.IdTipoMulta <> t.IdTipoMulta Then
            Throw New ArgumentException("Ya existe un tipo de multa con esa descripción.")
        End If

        If t.IdTipoMulta = 0 Then
            _db.Insert(t)
        Else
            _db.Update(t)
        End If
    End Sub

    ' Devuelve True si se eliminó.
    ' Devuelve False si tiene multas asociadas: en ese caso solo se desactiva.
    Public Function Eliminar(id As Integer) As Boolean
        Dim t As TipoMulta = _db.GetById(id)
        If t Is Nothing Then
            Throw New ArgumentException("El tipo de multa ya no existe.")
        End If

        If _db.ContarMultas(id) > 0 Then
            t.Activa = False
            _db.Update(t)
            Return False
        End If

        _db.Delete(id)
        Return True
    End Function
End Class