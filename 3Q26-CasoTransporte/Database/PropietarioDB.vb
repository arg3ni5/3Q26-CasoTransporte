Imports System.Data
Imports System.Data.SqlClient

Public Class PropietarioDB

    Private ReadOnly _db As New DBHelper()

    Private Const COLUMNAS As String =
        "P.IdPersona, P.Identificacion, P.NombreCompleto, P.Correo, " &
        "PR.Telefono, PR.Direccion"

    ' Listar propietarios
    Public Function GetAll() As List(Of Propietario)

        Dim lista As New List(Of Propietario)()

        Dim query As String =
            "SELECT " & COLUMNAS &
            " FROM dbo.Propietarios PR " &
            "INNER JOIN dbo.Personas P ON PR.IdPersona = P.IdPersona " &
            "ORDER BY P.NombreCompleto"

        Dim dt As DataTable = _db.ExecuteQuery(query)

        For Each row As DataRow In dt.Rows
            lista.Add(MapRowToPropietario(row))
        Next

        Return lista

    End Function

    ' Buscar por ID
    Public Function GetById(idPersona As Integer) As Propietario

        Dim query As String =
            "SELECT " & COLUMNAS &
            " FROM dbo.Propietarios PR " &
            "INNER JOIN dbo.Personas P ON PR.IdPersona = P.IdPersona " &
            "WHERE PR.IdPersona = @IdPersona"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@IdPersona", idPersona)
        }

        Dim dt As DataTable = _db.ExecuteQuery(query, params)

        If dt.Rows.Count > 0 Then
            Return MapRowToPropietario(dt.Rows(0))
        End If

        Return Nothing

    End Function

    ' Insertar propietario
    Public Function Insert(p As Propietario,
                           Optional tran As SqlTransaction = Nothing) As Boolean

        Dim query As String =
            "INSERT INTO dbo.Propietarios " &
            "(IdPersona, Telefono, Direccion) " &
            "VALUES (@IdPersona, @Telefono, @Direccion)"

        Dim params As List(Of SqlParameter) = BuildParams(p)

        Return _db.ExecuteNonQuery(query, params, tran) > 0

    End Function

    ' Actualizar propietario
    Public Function Update(p As Propietario) As Boolean

        Dim query As String =
            "UPDATE dbo.Propietarios " &
            "SET Telefono = @Telefono, " &
            "Direccion = @Direccion " &
            "WHERE IdPersona = @IdPersona"

        Dim params As List(Of SqlParameter) = BuildParams(p)

        Return _db.ExecuteNonQuery(query, params) > 0

    End Function

    ' Eliminar propietario
    Public Function Delete(idPersona As Integer) As Boolean

        Dim query As String =
            "DELETE FROM dbo.Propietarios " &
            "WHERE IdPersona = @IdPersona"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@IdPersona", idPersona)
        }

        Return _db.ExecuteNonQuery(query, params) > 0

    End Function

    ' Crear parámetros
    Private Function BuildParams(p As Propietario) As List(Of SqlParameter)

        Return New List(Of SqlParameter) From {
            New SqlParameter("@IdPersona", p.IdPersona),
            New SqlParameter("@Telefono",
                If(String.IsNullOrWhiteSpace(p.Telefono),
                   CObj(DBNull.Value), p.Telefono)),
            New SqlParameter("@Direccion",
                If(String.IsNullOrWhiteSpace(p.Direccion),
                   CObj(DBNull.Value), p.Direccion))
        }

    End Function

    ' Mapear propietario
    Private Function MapRowToPropietario(row As DataRow) As Propietario

        Return New Propietario() With {
            .IdPersona = Convert.ToInt32(row("IdPersona")),
            .Identificacion = row("Identificacion").ToString(),
            .NombreCompleto = row("NombreCompleto").ToString(),
            .Correo = If(IsDBNull(row("Correo")),
                         Nothing, row("Correo").ToString()),
            .Telefono = If(IsDBNull(row("Telefono")),
                           Nothing, row("Telefono").ToString()),
            .Direccion = If(IsDBNull(row("Direccion")),
                            Nothing, row("Direccion").ToString())
        }

    End Function

End Class