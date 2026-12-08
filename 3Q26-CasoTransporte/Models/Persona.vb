Public Class Persona
<<<<<<< HEAD

    Public Property IdPersona As Integer
    Public Property NombreCompleto As String
    Public Property Identificacion As String
    Public Property Correo As String

End Class
=======
    Public Property IdPersona As Integer
    Public Property Identificacion As String
    Public Property NombreCompleto As String
    Public Property Correo As String

    Public Sub New()
    End Sub

    Public Sub New(idPersona As Integer, identificacion As String, nombreCompleto As String, correo As String)
        Me.IdPersona = idPersona
        Me.Identificacion = identificacion
        Me.NombreCompleto = nombreCompleto
        Me.Correo = correo
    End Sub
End Class
>>>>>>> f8f3a1ba5f85778f0b67966708bccf516f4acd11
