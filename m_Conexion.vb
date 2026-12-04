Imports System.IO
Imports System.Text.Json
Imports MySql.Data.MySqlClient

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

    ' Prueba la conexión antes de abrir una pantalla.
    ' Si falla, avisa y permite reintentar. Devuelve False si el usuario cancela.
    Public Function ConexionDisponible() As Boolean

        Do
            Dim detalle As String

            Cursor.Current = Cursors.WaitCursor
            Try
                Using cn As New MySqlConnection(Cadena)
                    cn.Open()
                End Using
                Return True
            Catch ex As MySqlException
                detalle = ex.Message
            Finally
                Cursor.Current = Cursors.Default
            End Try

            If MessageBox.Show(
                "No se pudo conectar con la base de datos." & vbCrLf &
                "Verifique su conexión a internet y los datos de " & ARCHIVO_CONFIG & "." & vbCrLf & vbCrLf &
                "Detalle: " & detalle,
                "Sin conexión", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) <> DialogResult.Retry Then
                Return False
            End If
        Loop

    End Function

    Public Sub MostrarErrorBD(ex As MySqlException)
        MessageBox.Show(
            "No se pudo completar la operación con la base de datos." & vbCrLf & vbCrLf &
            "Detalle: " & ex.Message,
            "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Module
