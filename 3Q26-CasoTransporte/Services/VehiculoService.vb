Imports System.Data.SqlClient

Public Class VehiculoService
    Private ReadOnly _vehiculoDB As New VehiculoDB()

    Public Function ListarVehiculos() As List(Of Vehiculo)
        Return _vehiculoDB.GetAll()
    End Function

    Public Function ObtenerPorPlaca(Placa As String) As Vehiculo
        If String.IsNullOrWhiteSpace(Placa) Then
            Throw New ArgumentException("La placa no es válida.")
        End If
        Return _vehiculoDB.GetByPlaca(Placa)
    End Function

    Public Sub GuardarVehiculo(v As Vehiculo)
        ValidarVehiculo(v)
        If v.IdVehiculo = 0 Then
            If _vehiculoDB.GetByPlaca(v.Placa) IsNot Nothing Then
                Throw New ArgumentException("La placa del Vehiculo ya existe.")
            End If
            _vehiculoDB.Insert(v)
        Else
            _vehiculoDB.Update(v)
        End If
    End Sub


    Public Sub EliminarVehiculo(IdVehiculo As Integer)
        If IdVehiculo <= 0 Then
            Throw New ArgumentException("Seleccione un registro válido para eliminar.")
        End If
        _vehiculoDB.Delete(IdVehiculo)
    End Sub

    Public Sub ValidarVehiculo(v As Vehiculo)
        If v Is Nothing Then Throw New ArgumentException("Datos requeridos.")
        If String.IsNullOrWhiteSpace(v.Placa) Then Throw New ArgumentException("La placa es obligatoria.")
        If String.IsNullOrWhiteSpace(v.Marca) Then Throw New ArgumentException("La marca es obligatoria.")
        If String.IsNullOrWhiteSpace(v.Modelo) Then Throw New ArgumentException("El modelo es obligatorio.")
        If v.IdPropietario <= 0 Then Throw New ArgumentException("Seleccione un propietario.")
    End Sub

    Public Function ObtenerPorId(IdVehiculo As Integer) As Vehiculo
        If IdVehiculo <= 0 Then
            Throw New ArgumentException("El Id del Vehiculo no es válido.")
        End If
        Return _vehiculoDB.GetById(IdVehiculo)
    End Function

End Class