Imports System.Data
Imports System.Data.SqlClient

' Capa de datos: CRUD de la tabla TiposMulta.
Public Class TipoMultaDB
    Private ReadOnly _db As New DBHelper()

    ' Lista los tipos con la cantidad de multas de cada uno (JOIN con Multas)
    Public Function GetAll() As List(Of TipoMulta)
        Dim query As String =
            "SELECT t.IdTipoMulta, t.Descripcion, t.MontoBase, t.Activa, COUNT(m.IdMulta) AS CantidadMultas " &
            "FROM dbo.TiposMulta t " &
            "LEFT JOIN dbo.Multas m ON m.IdTipoMulta = t.IdTipoMulta " &
            "GROUP BY t.IdTipoMulta, t.Descripcion, t.MontoBase, t.Activa " &
            "ORDER BY t.Descripcion"
        Dim dt As DataTable = _db.ExecuteQuery(query)

        Dim lista As New List(Of TipoMulta)()
        For Each row As DataRow In dt.Rows
            lista.Add(MapRow(row))
        Next
        Return lista
    End Function

    Public Function GetById(id As Integer) As TipoMulta
        Dim query As String = "SELECT IdTipoMulta, Descripcion, MontoBase, Activa FROM dbo.TiposMulta WHERE IdTipoMulta = @Id"
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@Id", id)}
        Dim dt As DataTable = _db.ExecuteQuery(query, params)
        If dt.Rows.Count > 0 Then Return MapRow(dt.Rows(0))
        Return Nothing
    End Function

    ' Sirve para validar en el Service que la descripción no esté repetida
    Public Function GetByDescripcion(descripcion As String) As TipoMulta
        Dim query As String = "SELECT IdTipoMulta, Descripcion, MontoBase, Activa FROM dbo.TiposMulta WHERE Descripcion = @Descripcion"
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@Descripcion", descripcion)}
        Dim dt As DataTable = _db.ExecuteQuery(query, params)
        If dt.Rows.Count > 0 Then Return MapRow(dt.Rows(0))
        Return Nothing
    End Function

    Public Function Insert(t As TipoMulta) As Boolean
        Dim query As String = "INSERT INTO dbo.TiposMulta (Descripcion, MontoBase, Activa) VALUES (@Descripcion, @MontoBase, @Activa)"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Descripcion", t.Descripcion),
            New SqlParameter("@MontoBase", t.MontoBase),
            New SqlParameter("@Activa", t.Activa)
        }
        Return _db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function Update(t As TipoMulta) As Boolean
        Dim query As String = "UPDATE dbo.TiposMulta SET Descripcion = @Descripcion, MontoBase = @MontoBase, Activa = @Activa WHERE IdTipoMulta = @Id"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Descripcion", t.Descripcion),
            New SqlParameter("@MontoBase", t.MontoBase),
            New SqlParameter("@Activa", t.Activa),
            New SqlParameter("@Id", t.IdTipoMulta)
        }
        Return _db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function Delete(id As Integer) As Boolean
        Dim query As String = "DELETE FROM dbo.TiposMulta WHERE IdTipoMulta = @Id"
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@Id", id)}
        Return _db.ExecuteNonQuery(query, params) > 0
    End Function

    ' Cantidad de multas que usan este tipo
    Public Function ContarMultas(id As Integer) As Integer
        Dim query As String = "SELECT COUNT(*) FROM dbo.Multas WHERE IdTipoMulta = @Id"
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@Id", id)}
        Return Convert.ToInt32(_db.ExecuteScalar(query, params))
    End Function

    ' Convierte una fila de la base en un objeto TipoMulta
    Private Function MapRow(row As DataRow) As TipoMulta
        Dim t As New TipoMulta() With {
            .IdTipoMulta = Convert.ToInt32(row("IdTipoMulta")),
            .Descripcion = row("Descripcion").ToString(),
            .MontoBase = Convert.ToDecimal(row("MontoBase")),
            .Activa = Convert.ToBoolean(row("Activa"))
        }
        If row.Table.Columns.Contains("CantidadMultas") Then
            t.CantidadMultas = Convert.ToInt32(row("CantidadMultas"))
        End If
        Return t
    End Function
End Class