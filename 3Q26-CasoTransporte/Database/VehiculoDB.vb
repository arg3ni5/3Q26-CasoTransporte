Imports System.Data
Imports System.Data.SqlClient

Public Class VehiculoDB
    Private ReadOnly _db As New DBHelper()

    Private Const SELECT_Vehiculo As String =
        "SELECT v.IdVehiculo, v.Placa, v.Marca, v.Modelo, v.IdPropietario " &
        "FROM dbo.VEHICULOS v "

    Public Function GetAll() As List(Of Vehiculo)
        Dim lista As New List(Of Vehiculo)()
        Dim dt As DataTable = _db.ExecuteQuery(SELECT_Vehiculo & "ORDER BY v.Placa")
        For Each row As DataRow In dt.Rows
            lista.Add(MapRowToVehiculo(row))
        Next
        Return lista
    End Function


    Public Function GetByPlaca(placa As String) As Vehiculo
        Dim query As String = SELECT_Vehiculo & "WHERE v.Placa = @Placa"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Placa", placa)
        }
        Dim dt As DataTable = _db.ExecuteQuery(query, params)
        If dt.Rows.Count > 0 Then
            Return MapRowToVehiculo(dt.Rows(0))
        End If
        Return Nothing
    End Function

    Public Function Insert(v As Vehiculo, Optional tran As SqlTransaction = Nothing) As Boolean
        Dim query As String = "INSERT INTO dbo.VEHICULOS (Placa, Marca, Modelo, IdPropietario) " &
                              "VALUES (@Placa, @Marca, @Modelo, @IdPropietario)"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Placa", v.Placa),
            New SqlParameter("@Marca", v.Marca),
            New SqlParameter("@Modelo", v.Modelo),
            New SqlParameter("@IdPropietario", v.IdPropietario)
        }
        Return _db.ExecuteNonQuery(query, params, tran) > 0
    End Function

    Private Function MapRowToVehiculo(row As DataRow) As Vehiculo
        Return New Vehiculo() With {
            .IdVehiculo = Convert.ToInt32(row("IdVehiculo")),
            .Placa = row("Placa").ToString(),
            .Marca = row("Marca").ToString(),
            .Modelo = row("Modelo").ToString(),
            .IdPropietario = Convert.ToInt32(row("IdPropietario"))
        }
    End Function
    Public Function Update(v As Vehiculo, Optional tran As SqlTransaction = Nothing) As Boolean
        Dim query As String = "UPDATE dbo.VEHICULOS SET Placa = @Placa, Marca = @Marca, Modelo = @Modelo, IdPropietario = @IdPropietario " &
                              "WHERE IdVehiculo = @IdVehiculo"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@IdVehiculo", v.IdVehiculo),
            New SqlParameter("@Placa", v.Placa),
            New SqlParameter("@Marca", v.Marca),
            New SqlParameter("@Modelo", v.Modelo),
            New SqlParameter("@IdPropietario", v.IdPropietario)
        }
        Return _db.ExecuteNonQuery(query, params, tran) > 0
    End Function

    Public Function Delete(idVehiculo As Integer, Optional tran As SqlTransaction = Nothing) As Boolean
        Dim query As String = "DELETE FROM dbo.VEHICULOS WHERE IdVehiculo = @IdVehiculo"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@IdVehiculo", idVehiculo)
        }
        Return _db.ExecuteNonQuery(query, params, tran) > 0
    End Function

    Public Function GetById(idVehiculo As Integer) As Vehiculo
        Dim query As String = SELECT_Vehiculo & "WHERE v.IdVehiculo = @IdVehiculo"
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@IdVehiculo", idVehiculo)
        }
        Dim dt As DataTable = _db.ExecuteQuery(query, params)
        If dt.Rows.Count > 0 Then
            Return MapRowToVehiculo(dt.Rows(0))
        End If
        Return Nothing
    End Function

End Class