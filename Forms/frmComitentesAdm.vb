Imports Syncfusion.Windows.Forms.Grid
Imports MySql.Data.MySqlClient

Public Class frmComitentesAdm

    Private listaComitentes As List(Of Comitente)
    Private ReadOnly comitenteRepositorio As New ComitenteRepositorio()

    Private filaSeleccionada As Integer = 0

    '=========================
    ' Controles
    '=========================

    Private pnlEncabezado As Panel
    Private pnlPie As Panel
    Private pnlContenido As Panel
    Private pnlFiltros As Panel
    Private pnlGrilla As Panel
    Private barraCarga As ProgressBar

    Private WithEvents ComboBoxPais As ComboBox
    Private WithEvents txtBuscar As TextBox
    Private WithEvents btnNuevo As Button
    Private WithEvents btnEditar As Button
    Private WithEvents btnColumnas As Button

    Private grid As GridControl

    Private Const COL_ID As Integer = 1
    Private Const COL_SIGLA As Integer = 2
    Private Const COL_NOMBRE As Integer = 3
    Private Const COL_DIRECCION As Integer = 4
    Private Const COL_LOCALIDAD As Integer = 5
    Private Const COL_CPOSTAL As Integer = 6
    Private Const COL_TELEFONO As Integer = 7

    Private ReadOnly ColumnasEditables As Integer() = {COL_DIRECCION, COL_LOCALIDAD, COL_CPOSTAL, COL_TELEFONO}

    Private ReadOnly anchosMinimos As Integer() = {0, 0, 80, 240, 200, 150, 90, 130}
    Private ReadOnly pesosColumnas As Double() = {0, 0, 0, 3, 3, 2, 0, 1.5}

    Private Sub frmComitentesAdm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ConfigurarFormulario()

        'Try
        '    PaisesLlenarCombo(ComboBoxPais, True)
        '    Cargar_Comitentes()
        'Catch ex As MySqlException
        '    MostrarErrorBD(ex)
        '    Me.Close()
        '    Exit Sub
        'End Try

        '' Se engancha después de llenar el combo para no cargar la lista dos veces.
        'AddHandler ComboBoxPais.SelectedIndexChanged, AddressOf ComboBoxPais_SelectedIndexChanged


        'txtBuscar.Select()

    End Sub


    '=========================
    ' Este sub es llamado por el propio form
    '=========================
    Private Async Sub frmComitentesAdm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown

        pnlFiltros.Enabled = False
        barraCarga.Visible = True

        Try
            Dim tareaPaises = Task.Run(Function() New PaisRepositorio().ObtenerPaises())
            Dim tareaComitentes = Task.Run(Function() comitenteRepositorio.ObtenerComitentes(0))
            Await Task.WhenAll(tareaPaises, tareaComitentes)

            If Not Me.Visible Then Exit Sub

            PaisesLlenarCombo(ComboBoxPais, True, tareaPaises.Result)
            listaComitentes = tareaComitentes.Result
            FiltrarComitentes("")
        Catch ex As MySqlException
            If Me.Visible Then
                MostrarErrorBD(ex)
                Me.Close()
            End If
            Exit Sub
        End Try

        AddHandler ComboBoxPais.SelectedIndexChanged, AddressOf ComboBoxPais_SelectedIndexChanged
        barraCarga.Visible = False
        pnlFiltros.Enabled = True
        txtBuscar.Select()

    End Sub

    '=========================
    ' Armado de la interfaz
    '=========================

    Private Sub ConfigurarFormulario()

        Me.Text = "Cypres - Comitentes"
        AplicarEstiloFormulario(Me)

        Dim workArea = Screen.FromControl(Me).WorkingArea
        Me.Size = New Size(
            Math.Max(1000, CInt(workArea.Width * 0.8)),
            Math.Max(600, CInt(workArea.Height * 0.8)))
        Me.MinimumSize = New Size(900, 500)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.KeyPreview = True

        pnlEncabezado = CrearEncabezado("Comitentes", "Alta, edición y consulta de comitentes.")
        pnlPie = CrearPie("Doble clic o Enter sobre una fila para editarla.")

        pnlContenido = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = ColorFondo,
            .Padding = New Padding(20)
        }

        CrearFiltros()
        CrearGrilla()

        Dim separador As New Panel With {.Dock = DockStyle.Top, .Height = 14, .BackColor = ColorFondo}

        ' Orden de docking: el último agregado se acomoda primero.
        pnlContenido.Controls.Add(pnlGrilla)
        pnlContenido.Controls.Add(separador)
        pnlContenido.Controls.Add(pnlFiltros)

        Me.Controls.Add(pnlContenido)
        Me.Controls.Add(pnlPie)
        Me.Controls.Add(pnlEncabezado)

    End Sub

    Private Sub CrearFiltros()

        pnlFiltros = CrearTarjeta()
        pnlFiltros.Dock = DockStyle.Top
        pnlFiltros.Height = 64

        Dim lblPais As Label = CrearEtiqueta("País")
        lblPais.Location = New Point(18, 22)

        ComboBoxPais = CrearCombo()
        ComboBoxPais.BackColor = ColorHoverSecundario
        ComboBoxPais.Location = New Point(60, 18)
        ComboBoxPais.Width = 220

        Dim lblBuscar As Label = CrearEtiqueta("Buscar")
        lblBuscar.Location = New Point(305, 22)

        txtBuscar = CrearTextBox(100)
        txtBuscar.Location = New Point(365, 18)
        txtBuscar.Width = 280
        txtBuscar.PlaceholderText = " Sigla o nombre del comitente"

        btnNuevo = CrearBotonPrimario("+  Nuevo", 120)
        btnEditar = CrearBotonSecundario("Editar", 100)
        btnColumnas = CrearBotonSecundario("Columnas", 110)

        For Each btn As Button In {btnNuevo, btnEditar, btnColumnas}
            btn.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btn.Top = 15
        Next

        pnlFiltros.Controls.AddRange({lblPais, ComboBoxPais, lblBuscar, txtBuscar, btnColumnas, btnEditar, btnNuevo})

        AddHandler pnlFiltros.Resize, AddressOf PosicionarBotones
        PosicionarBotones(Nothing, EventArgs.Empty)

    End Sub

    Private Sub PosicionarBotones(sender As Object, e As EventArgs)
        btnNuevo.Left = pnlFiltros.ClientSize.Width - btnNuevo.Width - 16
        btnEditar.Left = btnNuevo.Left - btnEditar.Width - 8
        btnColumnas.Left = btnEditar.Left - btnColumnas.Width - 8
    End Sub

    Private Sub CrearGrilla()

        pnlGrilla = CrearTarjeta()
        pnlGrilla.Dock = DockStyle.Fill
        pnlGrilla.Padding = New Padding(1)

        grid = New GridControl With {.Dock = DockStyle.Fill}
        pnlGrilla.Controls.Add(grid)

        grid.ColCount = 7
        grid(0, COL_SIGLA).Text = "Sigla"
        grid(0, COL_NOMBRE).Text = "Comitente"
        grid(0, COL_DIRECCION).Text = "Dirección"
        grid(0, COL_LOCALIDAD).Text = "Localidad"
        grid(0, COL_CPOSTAL).Text = "C. Postal"
        grid(0, COL_TELEFONO).Text = "Teléfono"

        EstilizarGrid(grid)

        For Each col As Integer In ColumnasEditables
            grid.ColStyles(col).MaxLength = If(col = COL_CPOSTAL, 15, 50)
        Next

        grid.ColStyles(COL_SIGLA).HorizontalAlignment = GridHorizontalAlignment.Center
        grid.ColStyles(COL_CPOSTAL).HorizontalAlignment = GridHorizontalAlignment.Center
        grid.ColStyles(COL_NOMBRE).Font.Bold = True

        AjustarColumnas()

        AddHandler grid.DoubleClick, AddressOf grid_DoubleClick
        AddHandler grid.KeyDown, AddressOf grid_KeyDown
        AddHandler grid.CurrentCellStartEditing, AddressOf grid_StartEditing
        AddHandler grid.CurrentCellAcceptedChanges, AddressOf grid_AcceptedChanges
        AddHandler grid.Resize, Sub() AjustarColumnas()
        AddHandler grid.Model.ColsHidden, Sub() AjustarColumnas()

        barraCarga = New ProgressBar With {
            .Dock = DockStyle.Top, .Height = 10, .Width = 50,
            .Style = ProgressBarStyle.Marquee, .Visible = False
        }
        pnlContenido.Controls.Add(barraCarga)

    End Sub

    Private Sub AjustarColumnas()
        AjustarColumnasGrid(grid, anchosMinimos, pesosColumnas)
    End Sub

    Private Sub ActualizarContador()
        Dim lbl As Control = pnlPie.Controls("lblPieDer")
        Dim total As Integer = If(listaComitentes Is Nothing, 0, listaComitentes.Count)

        If grid.RowCount = total Then
            lbl.Text = total & If(total = 1, " comitente", " comitentes")
        Else
            lbl.Text = "Mostrando " & grid.RowCount & " de " & total & " comitentes"
        End If
    End Sub

    '=========================
    ' Carga de datos
    '=========================

    Private Sub Cargar_Comitentes(Optional idPais As Integer = 0)
        listaComitentes = comitenteRepositorio.ObtenerComitentes(idPais)
        FiltrarComitentes(txtBuscar.Text)
    End Sub

    Private Sub CargarGrid(lista As List(Of Comitente))

        grid.BeginUpdate()

        grid.RowCount = lista.Count
        filaSeleccionada = 0

        Dim fila As Integer = 0
        For Each c As Comitente In lista
            fila += 1
            CargarFilaComitente(fila, c)
        Next

        grid.EndUpdate()
        grid.Refresh()

        ActualizarContador()

    End Sub

    Private Sub CargarFilaComitente(row As Integer, c As Comitente)

        grid(row, COL_ID).Text = c.Id.ToString()
        grid(row, COL_SIGLA).Text = c.Sigla
        grid(row, COL_NOMBRE).Text = c.Nombre
        grid(row, COL_DIRECCION).Text = c.Direccion
        grid(row, COL_LOCALIDAD).Text = c.Localidad
        grid(row, COL_CPOSTAL).Text = c.CPostal
        grid(row, COL_TELEFONO).Text = c.telefono
        PintarFilaGrid(grid, row)

    End Sub

    Private Sub ActualizarListaEnMemoria(c As Comitente)
        If listaComitentes Is Nothing Then Exit Sub

        Dim i As Integer = listaComitentes.FindIndex(Function(x) x.Id = c.Id)
        If i >= 0 Then
            listaComitentes(i) = c
        Else
            listaComitentes.Add(c)
        End If
    End Sub

    '=========================
    ' Filtros
    '=========================

    Private Sub txtBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtBuscar.TextChanged
        FiltrarComitentes(txtBuscar.Text)
    End Sub

    Private Sub FiltrarComitentes(texto As String)
        If listaComitentes Is Nothing Then Exit Sub

        If texto.Trim = "" Then
            CargarGrid(listaComitentes)
            Exit Sub
        End If

        Dim textoBuscado As String = texto.Trim().ToLower()

        Dim filtrada As List(Of Comitente) = listaComitentes.Where(
            Function(c) (If(c.Sigla, "").ToLower().Contains(textoBuscado) OrElse
                         If(c.Nombre, "").ToLower().Contains(textoBuscado))).ToList()

        CargarGrid(filtrada)
    End Sub

    Private Sub ComboBoxPais_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Cargar_Comitentes(Convert.ToInt32(ComboBoxPais.SelectedValue))
        Catch ex As MySqlException
            MostrarErrorBD(ex)
        End Try
    End Sub

    '=========================
    ' Alta y edición
    '=========================

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click

        Dim f As New frmComitente

        If f.ShowDialog(Me) = DialogResult.OK Then
            Dim c As Comitente = f.ComitenteEditado
            ActualizarListaEnMemoria(c)
            InsertarComitenteEnGrid(c)
        End If

    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        EditarFilaActual()
    End Sub

    Private Sub grid_DoubleClick(sender As Object, e As EventArgs)
        If ColumnasEditables.Contains(grid.CurrentCell.ColIndex) Then
            grid.CurrentCell.BeginEdit()
        Else
            EditarFilaActual()
        End If
    End Sub

    Private Sub grid_KeyDown(sender As Object, e As KeyEventArgs)

        If grid.CurrentCell.IsEditing Then Exit Sub

        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            EditarFilaActual()
        End If
    End Sub

    Private Sub EditarFilaActual()

        Dim row As Integer = grid.CurrentCell.RowIndex
        If row <= 0 OrElse row > grid.RowCount Then
            MessageBox.Show("Seleccione un comitente de la lista.", "Comitentes",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        filaSeleccionada = row

        Dim f As New frmComitente
        f.IdComitente = CInt(Val(grid(row, COL_ID).Text))

        If f.ShowDialog(Me) = DialogResult.OK Then
            Dim c As Comitente = f.ComitenteEditado
            ActualizarListaEnMemoria(c)
            ReubicarComitente(row, c)
        End If

    End Sub

    Private Sub grid_StartEditing(Sender As Object, e As System.ComponentModel.CancelEventArgs)
        If Not ColumnasEditables.Contains(grid.CurrentCell.ColIndex) Then e.Cancel = True
    End Sub

    Private Sub grid_AcceptedChanges(sender As Object, e As System.ComponentModel.CancelEventArgs)

        Dim row As Integer = grid.CurrentCell.RowIndex
        Dim col As Integer = grid.CurrentCell.ColIndex
        If row <= 0 OrElse Not ColumnasEditables.Contains(col) Then Exit Sub

        Dim id As Integer = CInt(Val(grid(row, COL_ID).Text))
        Dim valor As String = grid(row, col).Text.Trim()

        Try
            Dim c As Comitente = comitenteRepositorio.ObtenerComitentePorId(id)
            If c Is Nothing Then
                MessageBox.Show("El comitente ya no existe.", "Comitentes")
                Exit Sub
            End If

            Select Case col
                Case COL_DIRECCION : c.Direccion = valor
                Case COL_LOCALIDAD : c.Localidad = valor
                Case COL_CPOSTAL : c.CPostal = valor
                Case COL_TELEFONO : c.telefono = valor
            End Select

            comitenteRepositorio.GuardarComitente(c)
            ActualizarListaEnMemoria(c)
            CargarFilaComitente(row, c)

        Catch ex As MySqlException
            MostrarErrorBD(ex)
            Dim anterior As Comitente = listaComitentes.Find(Function(x) x.Id = id)
            If anterior IsNot Nothing Then CargarFilaComitente(row, anterior)
        End Try

    End Sub

    Private Function BuscarPosicionComitente(nombre As String, Optional filaExcluir As Integer = 0) As Integer

        For row As Integer = 1 To grid.RowCount

            If row = filaExcluir Then Continue For

            If String.Compare(nombre, grid(row, COL_NOMBRE).Text, True) < 0 Then
                Return row
            End If

        Next

        Return grid.RowCount + 1

    End Function

    Private Sub ReubicarComitente(rowActual As Integer, c As Comitente)

        Dim nuevaFila As Integer = BuscarPosicionComitente(c.Nombre, rowActual)

        ' Si no cambia de lugar
        If nuevaFila = rowActual OrElse nuevaFila = rowActual + 1 Then
            CargarFilaComitente(rowActual, c)
            SeleccionarFila(rowActual)
            Exit Sub
        End If

        EliminarFilaGrid(grid, rowActual)

        If nuevaFila > rowActual Then
            nuevaFila -= 1
        End If

        If nuevaFila > grid.RowCount Then
            grid.RowCount += 1
        Else
            grid.Rows.InsertRange(nuevaFila, 1)
        End If

        CargarFilaComitente(nuevaFila, c)

        For r As Integer = Math.Min(rowActual, nuevaFila) To grid.RowCount
            PintarFilaGrid(grid, r)
        Next

        SeleccionarFila(nuevaFila)

    End Sub

    Private Sub InsertarComitenteEnGrid(c As Comitente)

        Dim nuevaFila As Integer = BuscarPosicionComitente(c.Nombre)

        If nuevaFila > grid.RowCount Then
            grid.RowCount += 1
            nuevaFila = grid.RowCount
        Else
            grid.Rows.InsertRange(nuevaFila, 1)
        End If

        CargarFilaComitente(nuevaFila, c)

        For r As Integer = nuevaFila To grid.RowCount
            PintarFilaGrid(grid, r)
        Next

        SeleccionarFila(nuevaFila)
        ActualizarContador()

    End Sub

    Private Sub SeleccionarFila(row As Integer)
        filaSeleccionada = row
        grid.CurrentCell.MoveTo(row, COL_NOMBRE)
        grid.Selections.Clear()
        grid.Selections.Add(GridRangeInfo.Row(row))
        grid.ScrollCellInView(row, COL_NOMBRE)
    End Sub

    '=========================
    ' Columnas
    '=========================

    Private Sub btnColumnas_Click(sender As Object, e As EventArgs) Handles btnColumnas.Click
        Dim fixedColumns As New List(Of String) From {"Sigla", "Comitente"}
        Dim f As New frmColumnas(grid, fixedColumns)
        f.Location = btnColumnas.PointToScreen(New Point(0, btnColumnas.Height + 2))
        f.Show(Me)
    End Sub

    '=========================
    ' Atajos de teclado
    '=========================

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean

        If keyData = Keys.Escape AndAlso grid.CurrentCell.IsEditing Then
            grid.CurrentCell.CancelEdit()
            Return True
        End If

        Select Case keyData
            Case Keys.Control Or Keys.N
                btnNuevo.PerformClick()
                Return True
            Case Keys.Control Or Keys.F
                txtBuscar.Select()
                txtBuscar.SelectAll()
                Return True
            Case Keys.Escape
                If txtBuscar.Focused AndAlso txtBuscar.Text <> "" Then
                    txtBuscar.Clear()
                Else
                    Me.Close()
                End If
                Return True
        End Select
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

End Class
