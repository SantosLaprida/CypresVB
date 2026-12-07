Imports Syncfusion.Windows.Forms.Grid

' Estilo visual común a todos los formularios, tomado de frm_Main.
' Los formularios arman su interfaz en código usando estos helpers.
Public Module mEstilo

    '=========================
    ' Colores
    '=========================

    Public ReadOnly ColorPrimario As Color = Color.FromArgb(28, 55, 78)
    Public ReadOnly ColorPrimarioHover As Color = Color.FromArgb(45, 75, 105)
    Public ReadOnly ColorFondo As Color = Color.FromArgb(242, 245, 247)
    Public ReadOnly ColorTitulo As Color = Color.FromArgb(30, 50, 70)
    Public ReadOnly ColorBorde As Color = Color.FromArgb(215, 222, 228)
    Public ReadOnly ColorFilaAlterna As Color = Color.FromArgb(246, 248, 250)
    Public ReadOnly ColorHoverSecundario As Color = Color.FromArgb(235, 245, 250)

    '=========================
    ' Fuentes
    '=========================

    Public ReadOnly FuenteNormal As New Font("Segoe UI", 10)
    Public ReadOnly FuenteEtiqueta As New Font("Segoe UI", 9, FontStyle.Bold)
    Public ReadOnly FuenteBoton As New Font("Segoe UI", 9.75F, FontStyle.Bold)
    Public ReadOnly FuenteSeccion As New Font("Segoe UI", 11, FontStyle.Bold)

    '=========================
    ' Formulario
    '=========================

    Public Sub AplicarEstiloFormulario(frm As Form)
        frm.BackColor = ColorFondo
        frm.Font = FuenteNormal
        frm.AutoScaleMode = AutoScaleMode.None
    End Sub

    ' Banda superior con título y subtítulo, igual a la de frm_Main.
    ' Los labels quedan accesibles como pnl.Controls("lblTitulo") y pnl.Controls("lblSubtitulo").
    Public Function CrearEncabezado(titulo As String, Optional subtitulo As String = "") As Panel

        Dim pnl As New Panel With {
            .Dock = DockStyle.Top,
            .Height = If(subtitulo = "", 60, 75),
            .BackColor = ColorPrimario
        }

        Dim lblTitulo As New Label With {
            .Name = "lblTitulo",
            .Text = titulo,
            .Font = New Font("Segoe UI", 18, FontStyle.Bold),
            .ForeColor = Color.White,
            .AutoSize = True,
            .Location = New Point(20, If(subtitulo = "", 13, 8))
        }
        pnl.Controls.Add(lblTitulo)

        If subtitulo <> "" Then
            Dim lblSubtitulo As New Label With {
                .Name = "lblSubtitulo",
                .Text = subtitulo,
                .Font = New Font("Segoe UI", 9.75F),
                .ForeColor = Color.Gainsboro,
                .AutoSize = True,
                .Location = New Point(23, 46)
            }
            pnl.Controls.Add(lblSubtitulo)
        End If

        Return pnl

    End Function

    ' Banda inferior con un texto a la izquierda y otro a la derecha, igual a la de frm_Main.
    ' Los labels quedan accesibles como pnl.Controls("lblPieIzq") y pnl.Controls("lblPieDer").
    Public Function CrearPie(Optional textoIzq As String = "", Optional textoDer As String = "") As Panel

        Dim pnl As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 32,
            .BackColor = ColorPrimario
        }

        Dim lblIzq As New Label With {
            .Name = "lblPieIzq",
            .Text = textoIzq,
            .ForeColor = Color.Gainsboro,
            .Font = New Font("Segoe UI", 9),
            .AutoSize = True,
            .Location = New Point(20, 8)
        }

        Dim lblDer As New Label With {
            .Name = "lblPieDer",
            .Text = textoDer,
            .ForeColor = Color.Gainsboro,
            .Font = New Font("Segoe UI", 9),
            .AutoSize = True,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }

        pnl.Controls.Add(lblIzq)
        pnl.Controls.Add(lblDer)

        Dim posicionar As EventHandler =
            Sub()
                lblDer.Left = pnl.ClientSize.Width - lblDer.Width - 20
                lblDer.Top = 8
            End Sub
        AddHandler pnl.Resize, posicionar
        AddHandler lblDer.SizeChanged, posicionar

        Return pnl

    End Function

    '=========================
    ' Botones
    '=========================

    ' Botón de acción principal (Guardar, Nuevo): fondo oscuro, texto blanco.
    Public Function CrearBotonPrimario(texto As String, Optional ancho As Integer = 120) As Button

        Dim btn As New Button With {
            .Text = texto,
            .Size = New Size(ancho, 34),
            .BackColor = ColorPrimario,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = FuenteBoton,
            .Cursor = Cursors.Hand,
            .UseVisualStyleBackColor = False
        }

        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = ColorPrimarioHover

        Return btn

    End Function

    ' Botón secundario (Editar, Cancelar): fondo blanco con borde, igual a los accesos rápidos de frm_Main.
    Public Function CrearBotonSecundario(texto As String, Optional ancho As Integer = 120) As Button

        Dim btn As New Button With {
            .Text = texto,
            .Size = New Size(ancho, 34),
            .BackColor = Color.White,
            .ForeColor = ColorTitulo,
            .FlatStyle = FlatStyle.Flat,
            .Font = FuenteBoton,
            .Cursor = Cursors.Hand,
            .UseVisualStyleBackColor = False
        }

        btn.FlatAppearance.BorderColor = Color.Silver
        btn.FlatAppearance.MouseOverBackColor = ColorHoverSecundario

        Return btn

    End Function

    '=========================
    ' Campos
    '=========================

    Public Function CrearEtiqueta(texto As String) As Label
        Return New Label With {
            .Text = texto,
            .Font = FuenteEtiqueta,
            .ForeColor = ColorTitulo,
            .AutoSize = True
        }
    End Function

    Public Function CrearTextBox(Optional maxLength As Integer = 50) As TextBox
        Return New TextBox With {
            .Font = FuenteNormal,
            .BorderStyle = BorderStyle.FixedSingle,
            .MaxLength = maxLength
        }
    End Function

    Public Function CrearCombo() As ComboBox
        Return New ComboBox With {
            .Font = FuenteNormal,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat
        }
    End Function

    ' Panel blanco con borde fino, como las tarjetas de frm_Main.
    Public Function CrearTarjeta() As Panel
        Dim pnl As New Panel With {
            .BackColor = Color.White
        }
        AddHandler pnl.Paint,
            Sub(sender As Object, e As PaintEventArgs)
                Using lapiz As New Pen(ColorBorde)
                    e.Graphics.DrawRectangle(lapiz, 0, 0, pnl.Width - 1, pnl.Height - 1)
                End Using
            End Sub
        AddHandler pnl.Resize, Sub() pnl.Invalidate()
        Return pnl
    End Function

    '=========================
    ' Grillas Syncfusion
    '=========================

    ' Estilo general de una GridControl de solo lectura con selección de fila completa.
    ' Llamar después de fijar ColCount.
    Public Sub EstilizarGrid(grid As GridControl)

        grid.BorderStyle = BorderStyle.None
        grid.BackColor = Color.White
        grid.Properties.BackgroundColor = Color.White
        grid.Properties.GridLineColor = Color.FromArgb(230, 234, 238)
        grid.Properties.DisplayVertLines = False
        grid.Properties.MarkColHeader = False
        grid.Properties.MarkRowHeader = False

        grid.ActivateCurrentCellBehavior = GridCellActivateAction.None
        grid.ListBoxSelectionMode = SelectionMode.One
        grid.Model.Options.AlphaBlendSelectionColor = Color.FromArgb(70, ColorPrimarioHover)
        grid.Model.Options.ResizeColsBehavior = GridResizeCellsBehavior.ResizeSingle

        With grid.Model.TableStyle
            .Font.Facename = "Segoe UI"
            .Font.Size = 9.75F
            .TextColor = Color.FromArgb(40, 40, 40)
            .VerticalAlignment = GridVerticalAlignment.Middle
            .TextMargins = New GridMarginsInfo(8, 0, 8, 0)
            .Borders.All = GridBorder.Empty
        End With

        grid.DefaultRowHeight = 32
        grid.ColWidths(0) = 0           ' sin encabezado de filas

        ' Encabezado de columnas: celdas estáticas para que tomen nuestros colores.
        grid.RowHeights(0) = 38
        For col As Integer = 1 To grid.ColCount
            With grid(0, col)
                .CellType = GridCellTypeName.Static
                .BackColor = ColorPrimario
                .TextColor = Color.White
                .Font.Bold = True
                .Font.Size = 9.75F
                .Borders.All = GridBorder.Empty
            End With
        Next

    End Sub

    ' Fondo alternado de filas.
    Public Sub PintarFilaGrid(grid As GridControl, row As Integer)
        Dim color As Color = If(row Mod 2 = 0, ColorFilaAlterna, Color.White)
        For col As Integer = 1 To grid.ColCount
            grid(row, col).BackColor = color
        Next
    End Sub

    ' Reparte el ancho disponible entre las columnas visibles según su peso.
    ' anchosMinimos(i) y pesos(i) corresponden a la columna i (índice 0 se ignora).
    ' Peso 0 = ancho fijo.
    Public Sub AjustarColumnasGrid(grid As GridControl, anchosMinimos As Integer(), pesos As Double())

        Dim disponible As Integer = grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2
        Dim fijo As Integer = 0
        Dim totalPeso As Double = 0

        For col As Integer = 1 To grid.ColCount
            If grid.Cols.Hidden(col) OrElse anchosMinimos(col) = 0 Then Continue For
            fijo += anchosMinimos(col)
            totalPeso += pesos(col)
        Next

        Dim sobrante As Integer = Math.Max(0, disponible - fijo)

        For col As Integer = 1 To grid.ColCount
            If anchosMinimos(col) = 0 Then
                grid.ColWidths(col) = 0
                Continue For
            End If
            Dim extra As Integer = If(totalPeso > 0, CInt(sobrante * pesos(col) / totalPeso), 0)
            grid.ColWidths(col) = anchosMinimos(col) + extra
        Next

    End Sub

End Module
