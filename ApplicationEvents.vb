Imports Microsoft.VisualBasic.ApplicationServices
Imports MySql.Data.MySqlClient

Namespace My
    ' The following events are available for MyApplication:
    ' Startup: Raised when the application starts, before the startup form is created.
    ' Shutdown: Raised after all application forms are closed. This event is not raised if the application terminates abnormally.
    ' UnhandledException: Raised if the application encounters an unhandled exception.
    ' StartupNextInstance: Raised when launching a single-instance application and the application is already active.
    ' NetworkAvailabilityChanged: Raised when the network connection is connected or disconnected.

    ' **NEW** ApplyApplicationDefaults: Raised when the application queries default values to be set for the application.

    ' Example:
    ' Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
    '
    '   ' Setting the application-wide default Font:
    '   e.Font = New Font(FontFamily.GenericSansSerif, 12, FontStyle.Regular)
    '
    '   ' Setting the HighDpiMode for the Application:
    '   e.HighDpiMode = HighDpiMode.PerMonitorV2
    '
    '   ' If a splash dialog is used, this sets the minimum display time:
    '   e.MinimumSplashScreenDisplayTime = 4000
    ' End Sub

    Partial Friend Class MyApplication

        ' Verifica la configuración antes de abrir el formulario principal.
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Try
                Dim cadena As String = m_Conexion.Cadena
            Catch ex As InvalidOperationException
                MessageBox.Show(ex.Message, "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Error)
                e.Cancel = True
            End Try
        End Sub

        ' Errores que ningún formulario capturó, por ejemplo si se corta la conexión con una pantalla abierta.
        ' Este evento no se dispara al ejecutar con el depurador de Visual Studio.
        Private Sub MyApplication_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs) Handles Me.UnhandledException
            Dim errorBD As MySqlException = TryCast(e.Exception, MySqlException)

            If errorBD IsNot Nothing Then
                MostrarErrorBD(errorBD)
                e.ExitApplication = False
            Else
                ' Para el resto se mantiene el diálogo estándar de .NET (Continuar / Salir).
                Using dlg As New ThreadExceptionDialog(e.Exception)
                    e.ExitApplication = (dlg.ShowDialog() = DialogResult.Abort)
                End Using
            End If
        End Sub

    End Class
End Namespace
