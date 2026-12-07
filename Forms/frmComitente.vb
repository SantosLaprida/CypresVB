Imports MySql.Data.MySqlClient

Public Class frmComitente

    Public IdComitente As Integer = 0
    Public ComitenteEditado As Comitente
    Public comitenteRepositiorio As New ComitenteRepositorio()

    '=========================
    ' Controles
    '=========================

    Private pnlEncabezado As Panel
    Private tlpCampos As TableLayoutPanel

    Private txtSigla As TextBox
    Private txtComitente As TextBox
    Private txtDireccion As TextBox
    Private txtLocalidad As TextBox
    Private txtCPostal As TextBox
    Private txtTelefono As TextBox
    Private txtMail As TextBox
    Private ComboBoxPais As ComboBox
    Private rad_publico As RadioButton
    Private rad_privado As RadioButton

    Private picLogo As PictureBox
    Private lblLogoAyuda As Label

    Private WithEvents btnLogo As Button
    Private WithEvents btnGuardar As Button
    Private WithEvents btnCancelar As Button

    Private siguienteTab As Integer = 0

    Private Sub frmComitente_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ConfigurarFormulario()

        Try
            PaisesLlenarCombo(ComboBoxPais, True)

            If IdComitente > 0 Then
                EstablecerTitulo("Editar comitente", "")
                Dim c As Comitente = comitenteRepositiorio.ObtenerComitentePorId(IdComitente)
                CargarComitente(c)
                CargarLogo(IdComitente)
            Else
                EstablecerTitulo("Nuevo comitente", "Complete los datos y presione Guardar.")
            End If
        Catch ex As MySqlException
            ' Se cierra para no guardar campos vacíos sobre un comitente existente.
            MostrarErrorBD(ex)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End Try

        btnLogo.Enabled = IdComitente > 0
        lblLogoAyuda.Text = If(IdComitente > 0,
                               "JPG, PNG o BMP. Se guarda al elegirlo.",
                               "Guarde el comitente para poder cargar su logo.")

        txtSigla.Select()

    End Sub

    '=========================
    ' Armado de la interfaz
    '=========================

    Private Sub ConfigurarFormulario()

        AplicarEstiloFormulario(Me)
        Me.ClientSize = New Size(780, 660)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent

        pnlEncabezado = CrearEncabezado("Comitente", " ")

        Dim pnlContenido As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = ColorFondo,
            .Padding = New Padding(20)
        }

        Dim tarjeta As Panel = CrearTarjeta()
        tarjeta.Dock = DockStyle.Fill
        tarjeta.Padding = New Padding(24, 16, 24, 16)

        CrearCampos()
        tarjeta.Controls.Add(tlpCampos)
        pnlContenido.Controls.Add(tarjeta)

        Me.Controls.Add(pnlContenido)
        Me.Controls.Add(CrearBarraBotones())
        Me.Controls.Add(pnlEncabezado)

        Me.AcceptButton = btnGuardar
        Me.CancelButton = btnCancelar

    End Sub

    Private Sub EstablecerTitulo(titulo As String, subtitulo As String)
        Me.Text = "Cypres - " & titulo
        pnlEncabezado.Controls("lblTitulo").Text = titulo
        pnlEncabezado.Controls("lblSubtitulo").Text = subtitulo
    End Sub

    Private Sub CrearCampos()

        tlpCampos = New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .BackColor = Color.White
        }
        tlpCampos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        tlpCampos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        tlpCampos.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200))

        txtSigla = CrearTextBox(10)
        txtComitente = CrearTextBox(50)
        txtComitente.Font = New Font(FuenteNormal, FontStyle.Bold)
        txtDireccion = CrearTextBox(50)
        txtLocalidad = CrearTextBox(50)
        txtCPostal = CrearTextBox(15)
        txtTelefono = CrearTextBox(50)
        txtMail = CrearTextBox(50)
        ComboBoxPais = CrearCombo()

        rad_publico = New RadioButton With {.Text = "Público", .AutoSize = True, .Margin = New Padding(0, 4, 20, 0)}
        rad_privado = New RadioButton With {.Text = "Privado", .AutoSize = True, .Margin = New Padding(0, 4, 0, 0)}
        Dim flpTipo As New FlowLayoutPanel With {.Height = 30, .WrapContents = False}
        flpTipo.Controls.Add(rad_publico)
        flpTipo.Controls.Add(rad_privado)

        Dim fila As Integer = 0

        AgregarSeccion("Datos generales", fila) : fila += 1
        AgregarCampo("Sigla", txtSigla, 0, fila)
        AgregarCampo("Tipo", flpTipo, 1, fila) : fila += 1
        AgregarCampo("Comitente", txtComitente, 0, fila, 2) : fila += 1

        AgregarSeccion("Ubicación", fila) : fila += 1
        AgregarCampo("Dirección", txtDireccion, 0, fila, 2) : fila += 1
        AgregarCampo("Localidad", txtLocalidad, 0, fila)
        AgregarCampo("C. Postal", txtCPostal, 1, fila) : fila += 1
        AgregarCampo("País", ComboBoxPais, 0, fila) : fila += 1

        AgregarSeccion("Contacto", fila) : fila += 1
        AgregarCampo("Teléfono", txtTelefono, 0, fila)
        AgregarCampo("Email", txtMail, 1, fila) : fila += 1

        tlpCampos.RowCount = fila + 1
        tlpCampos.RowStyles.Add(New RowStyle(SizeType.Percent, 100))   ' relleno

        Dim pnlLogo As Control = CrearPanelLogo()
        tlpCampos.Controls.Add(pnlLogo, 2, 0)
        tlpCampos.SetRowSpan(pnlLogo, fila)

    End Sub

    ' Título de sección con una línea debajo, ocupa las dos columnas de campos.
    Private Sub AgregarSeccion(titulo As String, fila As Integer)

        tlpCampos.RowStyles.Add(New RowStyle(SizeType.Absolute, If(fila = 0, 34, 46)))

        Dim lbl As New Label With {
            .Text = titulo,
            .Font = FuenteSeccion,
            .ForeColor = ColorPrimario,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.BottomLeft,
            .Margin = New Padding(0, 0, 12, 6)
        }
        AddHandler lbl.Paint,
            Sub(sender As Object, e As PaintEventArgs)
                Using lapiz As New Pen(ColorBorde)
                    e.Graphics.DrawLine(lapiz, 0, lbl.Height - 1, lbl.Width, lbl.Height - 1)
                End Using
            End Sub

        tlpCampos.Controls.Add(lbl, 0, fila)
        tlpCampos.SetColumnSpan(lbl, 2)

    End Sub

    ' Etiqueta arriba y control abajo, ocupando el ancho de la celda.
    Private Sub AgregarCampo(etiqueta As String, control As Control, columna As Integer, fila As Integer,
                             Optional columnas As Integer = 1)

        If tlpCampos.RowStyles.Count <= fila Then
            tlpCampos.RowStyles.Add(New RowStyle(SizeType.Absolute, 60))
        End If

        Dim pnl As New Panel With {
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 12, 0),
            .BackColor = Color.White
        }

        Dim lbl As Label = CrearEtiqueta(etiqueta)
        lbl.AutoSize = False
        lbl.Dock = DockStyle.Top
        lbl.Height = 22

        control.Dock = DockStyle.Top
        control.TabIndex = siguienteTab
        siguienteTab += 1

        pnl.Controls.Add(control)
        pnl.Controls.Add(lbl)

        tlpCampos.Controls.Add(pnl, columna, fila)
        If columnas > 1 Then tlpCampos.SetColumnSpan(pnl, columnas)

    End Sub

    Private Function CrearPanelLogo() As Control

        Dim pnl As New Panel With {
            .Dock = DockStyle.Fill,
            .Margin = New Padding(12, 0, 0, 0),
            .BackColor = Color.White
        }

        Dim lblTitulo As New Label With {
            .Text = "Logo",
            .Font = FuenteSeccion,
            .ForeColor = ColorPrimario,
            .AutoSize = False,
            .Size = New Size(188, 28),
            .Location = New Point(0, 0),
            .TextAlign = ContentAlignment.BottomLeft
        }

        picLogo = New PictureBox With {
            .Location = New Point(0, 40),
            .Size = New Size(188, 130),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = ColorFondo
        }
        AddHandler picLogo.Paint, AddressOf picLogo_Paint

        btnLogo = CrearBotonSecundario("Cambiar logo", 188)
        btnLogo.Location = New Point(0, 180)
        btnLogo.TabIndex = 100

        lblLogoAyuda = New Label With {
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.DimGray,
            .AutoSize = False,
            .Size = New Size(188, 40),
            .Location = New Point(0, 220)
        }

        pnl.Controls.AddRange({lblTitulo, picLogo, btnLogo, lblLogoAyuda})
        Return pnl

    End Function

    ' Borde del recuadro y texto de reemplazo cuando no hay logo.
    Private Sub picLogo_Paint(sender As Object, e As PaintEventArgs)
        If picLogo.Image Is Nothing Then
            TextRenderer.DrawText(e.Graphics, "Sin logo", FuenteNormal, picLogo.ClientRectangle, Color.Gray,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End If
        Using lapiz As New Pen(ColorBorde)
            e.Graphics.DrawRectangle(lapiz, 0, 0, picLogo.Width - 1, picLogo.Height - 1)
        End Using
    End Sub

    ' Barra inferior blanca con Cancelar y Guardar alineados a la derecha.
    Private Function CrearBarraBotones() As Panel

        Dim pnl As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 64,
            .BackColor = Color.White
        }
        AddHandler pnl.Paint,
            Sub(sender As Object, e As PaintEventArgs)
                Using lapiz As New Pen(ColorBorde)
                    e.Graphics.DrawLine(lapiz, 0, 0, pnl.Width, 0)
                End Using
            End Sub

        btnGuardar = CrearBotonPrimario("Guardar", 120)
        btnCancelar = CrearBotonSecundario("Cancelar", 120)
        btnGuardar.TabIndex = 200
        btnCancelar.TabIndex = 201

        btnGuardar.Location = New Point(Me.ClientSize.Width - 20 - btnGuardar.Width, 15)
        btnCancelar.Location = New Point(btnGuardar.Left - 10 - btnCancelar.Width, 15)
        btnGuardar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCancelar.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        pnl.Controls.Add(btnGuardar)
        pnl.Controls.Add(btnCancelar)
        Return pnl

    End Function

    '=========================
    ' Datos
    '=========================

    Private Sub CargarComitente(c As Comitente)

        If c Is Nothing Then Exit Sub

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

        pnlEncabezado.Controls("lblSubtitulo").Text = c.Nombre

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
            MessageBox.Show("Error al guardar: " & ex.Message, "Comitente",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub

    Private Sub btnLogo_Click(sender As Object, e As EventArgs) Handles btnLogo.Click

        If IdComitente = 0 Then
            MessageBox.Show("Primero debe guardar el comitente.")
            Exit Sub
        End If

        Dim dlg As New OpenFileDialog

        dlg.Title = "Seleccionar Logo"
        dlg.Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp"

        If dlg.ShowDialog() = DialogResult.OK Then

            picLogo.Image = Image.FromFile(dlg.FileName)

            Dim repo As New ComitenteRepositorio
            repo.ComitenteGuardarLogo(IdComitente, dlg.FileName)

        End If

    End Sub

    Private Sub CargarLogo(idComitente As Integer)

        Dim repo As New ComitenteRepositorio
        Dim bytes() As Byte = repo.ComitenteObtenerLogo(idComitente)

        If bytes Is Nothing Then
            picLogo.Image = Nothing
            Exit Sub
        End If

        ' Se copia a un Bitmap propio: la imagen no puede usarse después de cerrar el stream.
        Using ms As New IO.MemoryStream(bytes), original As Image = Image.FromStream(ms)
            picLogo.Image = New Bitmap(original)
        End Using

    End Sub

End Class
