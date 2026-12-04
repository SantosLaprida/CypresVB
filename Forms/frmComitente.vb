Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D
Public Class frmComitente

    Public IdComitente As Integer = 0
    Public ComitenteEditado As Comitente
    Public comitenteRepositiorio As New ComitenteRepositorio()
    Public paisRepositorio As New PaisRepositorio()

    Private Sub frmComitente_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            PaisesLlenarCombo(ComboBoxPais, True)

            If IdComitente > 0 Then
                Me.Text = "Editar Comitente"
                Dim c As Comitente = comitenteRepositiorio.ObtenerComitentePorId(IdComitente)
                CargarComitente(c)
                CargarLogo(IdComitente)

            Else
                Me.Text = "Nuevo Comitente"
                txtSigla.Focus()

            End If
        Catch ex As MySqlException
            ' Se cierra para no guardar campos vacíos sobre un comitente existente.
            MostrarErrorBD(ex)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End Try
        RedondearBoton(btnGuardar, 10)
        RedondearBoton(btnCancelar, 10)
    End Sub
    Private Sub CargarComitente(c As Comitente)
        '      Public Property Id As Integer
        'Public Property Sigla As String
        'Public Property Nombre As String
        'Public Property Direccion As String
        'Public Property Localidad As String
        'Public Property CPostal As String
        'Public Property Pais As Integer
        'Public Property telefono As String

        If c Is Nothing Then Exit Sub

        'lbl_Id.Text = c.Id.ToString()
        txtSigla.Text = c.Sigla
        txtComitente.Text = c.Nombre
        txtDireccion.Text = c.Direccion
        txtLocalidad.Text = c.Localidad
        txtCPostal.Text = c.CPostal
        txtTelefono.Text = c.telefono
        If c.Pais > 0 Then
            ComboBoxPais.SelectedValue = c.Pais
        End If
        If c.tipo = 1 Then
            rad_publico.Checked = True
        End If
        If c.tipo = 2 Then
            rad_privado.Checked = True
        End If
        txtMail.Text = c.Email

    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        Dim c As New Comitente

        c.Id = IdComitente
        c.Sigla = txtSigla.Text.Trim()
        c.Nombre = txtComitente.Text.Trim()
        c.Direccion = txtDireccion.Text.Trim()
        c.Localidad = txtLocalidad.Text.Trim()
        c.CPostal = txtCPostal.Text.Trim()
        c.telefono = txtTelefono.Text.Trim()
        c.Email = txtMail.Text.Trim()

        If ComboBoxPais.SelectedValue IsNot Nothing Then
            c.Pais = Convert.ToInt32(ComboBoxPais.SelectedValue)
        Else
            c.Pais = 0
        End If
        If rad_publico.Checked = True Then
            c.tipo = 1
        End If
        If rad_privado.Checked = True Then
            c.tipo = 2
        End If
        Try

            comitenteRepositiorio.GuardarComitente(c)

            ComitenteEditado = c

            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message)
        End Try

    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub
    Private Sub RedondearBoton(btn As Button, radio As Integer)

        Dim path As New GraphicsPath()

        path.StartFigure()
        path.AddArc(0, 0, radio, radio, 180, 90)
        path.AddArc(btn.Width - radio, 0, radio, radio, 270, 90)
        path.AddArc(btn.Width - radio, btn.Height - radio, radio, radio, 0, 90)
        path.AddArc(0, btn.Height - radio, radio, radio, 90, 90)
        path.CloseFigure()

        btn.Region = New Region(path)

    End Sub

    Private Sub btnLogo_Click(sender As Object,
                              e As EventArgs) _
                              Handles btnLogo.Click

        If IdComitente = 0 Then
            MessageBox.Show("Primero debe guardar la empresa.")
            Exit Sub
        End If

        Dim dlg As New OpenFileDialog

        dlg.Title = "Seleccionar Logo"
        dlg.Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp"

        If dlg.ShowDialog() = DialogResult.OK Then

            PictureBox1.Image = Image.FromFile(dlg.FileName)
            PictureBox1.SizeMode = PictureBoxSizeMode.Zoom

            Dim repo As New ComitenteRepositorio
            repo.ComitenteGuardarLogo(IdComitente, dlg.FileName)

        End If

    End Sub
    Private Sub CargarLogo(idComitente As Integer)

        Dim repo As New ComitenteRepositorio
        Dim bytes() As Byte = repo.ComitenteObtenerLogo(idComitente)

        If bytes Is Nothing Then
            PictureBox1.Image = Nothing
            Exit Sub
        End If

        Using ms As New IO.MemoryStream(bytes)
            PictureBox1.Image = Image.FromStream(ms)
            PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        End Using

    End Sub
End Class