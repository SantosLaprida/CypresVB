Imports System.IO
Imports System.Text.Json

Public Module m_Conexion

    Private Const ARCHIVO_CONFIG As String = "appsettings.json"

    Private _cadena As String = ""

    ' Cadena de conexión que usan todos los repositorios.
    ' Se lee una sola vez de appsettings.json, ubicado junto al .exe.
    Public ReadOnly Property Cadena As String
        Get
            If _cadena = "" Then _cadena = LeerCadena()
            Return _cadena
        End Get
    End Property

    Private Function LeerCadena() As String

        Dim ruta As String = Path.Combine(AppContext.BaseDirectory, ARCHIVO_CONFIG)

        If Not File.Exists(ruta) Then
            Throw New InvalidOperationException(
                "No se encontró el archivo de configuración:" & vbCrLf & ruta & vbCrLf & vbCrLf &
                "Copie appsettings.example.json como appsettings.json y complete los datos de conexión.")
        End If

        Dim valor As String = ""

        Try
            Using doc As JsonDocument = JsonDocument.Parse(File.ReadAllText(ruta))
                valor = doc.RootElement.GetProperty("ConnectionStrings").GetProperty("Cypres").GetString()
            End Using
        Catch ex As Exception
            Throw New InvalidOperationException(
                "No se pudo leer ConnectionStrings:Cypres en:" & vbCrLf & ruta & vbCrLf & vbCrLf & ex.Message, ex)
        End Try

        If String.IsNullOrWhiteSpace(valor) Then
            Throw New InvalidOperationException(
                "ConnectionStrings:Cypres está vacío en:" & vbCrLf & ruta)
        End If

        Return valor

    End Function

End Module
