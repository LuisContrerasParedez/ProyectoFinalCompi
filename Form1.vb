Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms
Imports System.IO
Imports System.Media
Imports System.Text

Public Class Form1

    Private txtCodigo As RichTextBox
    Private btnCompilar As Button
    Private btnLimpiar As Button
    Private lblEstado As Label
    Private lblResumen As Label
    Private panelEstado As Panel
    Private panelPentagrama As PentagramaPanel
    Private reproductorMelodia As New ReproductorMelodia()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CrearInterfaz()

        Try
            MyParser.Setup()
            MostrarEstado("Parser cargado correctamente.", True)
        Catch ex As Exception
            MostrarEstado("Error cargando el parser: " & ex.Message, False)
        End Try
    End Sub

    Private Sub CrearInterfaz()

        Me.Text = "Compilador Musical"
        Me.Width = 1250
        Me.Height = 820
        Me.MinimumSize = New Size(1100, 760)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(242, 244, 248)
        Me.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)

        Dim panelPrincipal As New TableLayoutPanel()
        panelPrincipal.Dock = DockStyle.Fill
        panelPrincipal.ColumnCount = 1
        panelPrincipal.RowCount = 4
        panelPrincipal.RowStyles.Add(New RowStyle(SizeType.Absolute, 82))
        panelPrincipal.RowStyles.Add(New RowStyle(SizeType.Absolute, 270))
        panelPrincipal.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        panelPrincipal.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        panelPrincipal.BackColor = Color.FromArgb(242, 244, 248)

        Me.Controls.Add(panelPrincipal)

        panelPrincipal.Controls.Add(CrearHeader(), 0, 0)

        Dim contenedorEditor As New Panel()
        contenedorEditor.Dock = DockStyle.Fill
        contenedorEditor.Padding = New Padding(18, 14, 18, 8)
        contenedorEditor.BackColor = Color.FromArgb(242, 244, 248)
        contenedorEditor.Controls.Add(CrearPanelEditor())
        panelPrincipal.Controls.Add(contenedorEditor, 0, 1)

        Dim contenedorResultado As New Panel()
        contenedorResultado.Dock = DockStyle.Fill
        contenedorResultado.Padding = New Padding(18, 8, 18, 10)
        contenedorResultado.BackColor = Color.FromArgb(242, 244, 248)
        contenedorResultado.Controls.Add(CrearPanelResultado())
        panelPrincipal.Controls.Add(contenedorResultado, 0, 2)

        panelEstado = CrearPanelEstado()
        panelPrincipal.Controls.Add(panelEstado, 0, 3)


    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)

        reproductorMelodia.Detener()
        MyBase.OnFormClosing(e)

    End Sub

    Private Function CrearHeader() As Panel

        Dim header As New Panel()
        header.Dock = DockStyle.Fill
        header.BackColor = Color.FromArgb(24, 36, 56)
        header.Padding = New Padding(22, 12, 22, 12)

        Dim lblTitulo As New Label()
        lblTitulo.Text = "Compilador Musical"
        lblTitulo.ForeColor = Color.White
        lblTitulo.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitulo.AutoSize = True
        lblTitulo.Location = New Point(22, 22)

        header.Controls.Add(lblTitulo)

        Return header

    End Function

    Private Function CrearPanelEditor() As Panel

        Dim contenedor As New Panel()
        contenedor.Dock = DockStyle.Fill
        contenedor.BackColor = Color.FromArgb(242, 244, 248)

        Dim card As New Panel()
        card.Dock = DockStyle.Fill
        card.BackColor = Color.White
        card.Padding = New Padding(18)
        card.BorderStyle = BorderStyle.FixedSingle

        contenedor.Controls.Add(card)

        Dim layout As New TableLayoutPanel()
        layout.Dock = DockStyle.Fill
        layout.ColumnCount = 1
        layout.RowCount = 3
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 45))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))

        card.Controls.Add(layout)

        Dim lblTituloEditor As New Label()
        lblTituloEditor.Text = "Editor de instrucciones"
        lblTituloEditor.Font = New Font("Segoe UI", 15, FontStyle.Bold)
        lblTituloEditor.ForeColor = Color.FromArgb(32, 42, 58)
        lblTituloEditor.Dock = DockStyle.Fill
        lblTituloEditor.TextAlign = ContentAlignment.MiddleLeft

        layout.Controls.Add(lblTituloEditor, 0, 0)

        txtCodigo = New RichTextBox()
        txtCodigo.Dock = DockStyle.Fill
        txtCodigo.Font = New Font("Consolas", 11.5F, FontStyle.Regular)
        txtCodigo.BackColor = Color.FromArgb(30, 34, 43)
        txtCodigo.ForeColor = Color.FromArgb(235, 238, 245)
        txtCodigo.BorderStyle = BorderStyle.None
        txtCodigo.AcceptsTab = True
        txtCodigo.WordWrap = False
        txtCodigo.ScrollBars = RichTextBoxScrollBars.Both
        txtCodigo.Text = ""

        layout.Controls.Add(txtCodigo, 0, 1)

        Dim panelBotones As New FlowLayoutPanel()
        panelBotones.Dock = DockStyle.Fill
        panelBotones.FlowDirection = FlowDirection.LeftToRight
        panelBotones.Padding = New Padding(0, 10, 0, 0)

        btnCompilar = CrearBoton("Compilar", Color.FromArgb(30, 111, 214), Color.White, 125)
        AddHandler btnCompilar.Click, AddressOf btnCompilar_Click
        panelBotones.Controls.Add(btnCompilar)

        btnLimpiar = CrearBoton("Limpiar", Color.FromArgb(230, 234, 240), Color.FromArgb(45, 55, 72), 105)
        AddHandler btnLimpiar.Click, AddressOf btnLimpiar_Click
        panelBotones.Controls.Add(btnLimpiar)

        layout.Controls.Add(panelBotones, 0, 2)

        Return contenedor

    End Function

    Private Function CrearPanelResultado() As Panel

        Dim contenedor As New Panel()
        contenedor.Dock = DockStyle.Fill
        contenedor.BackColor = Color.FromArgb(242, 244, 248)

        Dim card As New Panel()
        card.Dock = DockStyle.Fill
        card.BackColor = Color.White
        card.Padding = New Padding(18)
        card.BorderStyle = BorderStyle.FixedSingle

        contenedor.Controls.Add(card)

        Dim layout As New TableLayoutPanel()
        layout.Dock = DockStyle.Fill
        layout.ColumnCount = 1
        layout.RowCount = 2
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 45))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        card.Controls.Add(layout)

        Dim lblTituloResultado As New Label()
        lblTituloResultado.Text = "Pentagrama generado"
        lblTituloResultado.Font = New Font("Segoe UI", 15, FontStyle.Bold)
        lblTituloResultado.ForeColor = Color.FromArgb(32, 42, 58)
        lblTituloResultado.Dock = DockStyle.Fill
        lblTituloResultado.TextAlign = ContentAlignment.MiddleLeft

        layout.Controls.Add(lblTituloResultado, 0, 0)

        panelPentagrama = New PentagramaPanel()
        panelPentagrama.Dock = DockStyle.Fill
        panelPentagrama.BackColor = Color.FromArgb(241, 241, 241)
        panelPentagrama.AutoScroll = True

        layout.Controls.Add(panelPentagrama, 0, 1)

        Return contenedor

    End Function

    Private Function CrearPanelEstado() As Panel

        Dim panel As New Panel()
        panel.Dock = DockStyle.Fill
        panel.BackColor = Color.White
        panel.Padding = New Padding(22, 10, 22, 10)

        lblEstado = New Label()
        lblEstado.Text = "Estado: esperando instrucciones..."
        lblEstado.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblEstado.ForeColor = Color.FromArgb(45, 55, 72)
        lblEstado.AutoSize = False
        lblEstado.Location = New Point(22, 10)
        lblEstado.Size = New Size(900, 24)

        panel.Controls.Add(lblEstado)

        Return panel

    End Function

    Private Function CrearBoton(ByVal texto As String,
                                ByVal fondo As Color,
                                ByVal colorTexto As Color,
                                ByVal ancho As Integer) As Button

        Dim boton As New Button()
        boton.Text = texto
        boton.Width = ancho
        boton.Height = 34
        boton.FlatStyle = FlatStyle.Flat
        boton.FlatAppearance.BorderSize = 0
        boton.BackColor = fondo
        boton.ForeColor = colorTexto
        boton.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        boton.Cursor = Cursors.Hand
        boton.Margin = New Padding(0, 0, 10, 0)

        Return boton

    End Function

    Private Sub btnCompilar_Click(sender As Object, e As EventArgs)

        If String.IsNullOrWhiteSpace(txtCodigo.Text) Then
            MostrarEstado("Error: debe ingresar código para compilar.", False)
            ActualizarResumen(New List(Of InstruccionMusical)())
            panelPentagrama.EstablecerInstrucciones(New List(Of InstruccionMusical)())
            Exit Sub
        End If

        Dim correcto As Boolean = MyParser.ParseString(txtCodigo.Text)

        If correcto Then
            MostrarEstado("Compilación exitosa.", True)
            panelPentagrama.EstablecerInstrucciones(MyParser.Instrucciones)
            reproductorMelodia.Reproducir(MyParser.Instrucciones)
        Else
            MostrarEstado(MyParser.UltimoError, False)
            ActualizarResumen(New List(Of InstruccionMusical)())
            panelPentagrama.EstablecerInstrucciones(New List(Of InstruccionMusical)())
        End If

    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)

        txtCodigo.Clear()
        MostrarEstado("Estado: esperando instrucciones...", True)
        ActualizarResumen(New List(Of InstruccionMusical)())
        panelPentagrama.EstablecerInstrucciones(New List(Of InstruccionMusical)())
        reproductorMelodia.Detener()
        txtCodigo.Focus()

    End Sub

    Private Sub MostrarEstado(ByVal mensaje As String, ByVal correcto As Boolean)

        If lblEstado Is Nothing Then
            Return
        End If

        lblEstado.Text = mensaje

        If correcto Then
            lblEstado.ForeColor = Color.FromArgb(22, 101, 52)
        Else
            lblEstado.ForeColor = Color.FromArgb(153, 27, 27)
        End If

    End Sub

    Private Sub ActualizarResumen(ByVal instrucciones As List(Of InstruccionMusical))

        If lblResumen Is Nothing Then
            Return
        End If

        Dim total As Integer = instrucciones.Count
        Dim notas As Integer = 0
        Dim compases As Integer = 0
        Dim silencios As Integer = 0

        For Each inst As InstruccionMusical In instrucciones

            If inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "nota" Then

                notas += 1

            ElseIf inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "simbolo" Then

                If inst.Simbolo IsNot Nothing AndAlso inst.Simbolo.ToLower().Trim() = "compas" Then
                    compases += 1
                ElseIf inst.Simbolo IsNot Nothing AndAlso inst.Simbolo.ToLower().Trim() = "silencio" Then
                    silencios += 1
                End If

            End If

        Next
    End Sub

End Class

Public Class PentagramaPanel
    Inherits Panel

    Private instrucciones As New List(Of InstruccionMusical)()

    Private ReadOnly colorLinea As Color = Color.FromArgb(95, 95, 95)
    Private ReadOnly colorFigura As Color = Color.FromArgb(17, 24, 39)

    Public Sub New()
        Me.DoubleBuffered = True
        Me.BackColor = Color.FromArgb(241, 241, 241)
        Me.AutoScroll = True
    End Sub

    Public Sub EstablecerInstrucciones(ByVal nuevasInstrucciones As List(Of InstruccionMusical))

        If nuevasInstrucciones Is Nothing Then
            instrucciones = New List(Of InstruccionMusical)()
        Else
            instrucciones = nuevasInstrucciones
        End If

        Dim anchoNecesario As Integer = CalcularAnchoNecesario()
        Me.AutoScrollMinSize = New Size(anchoNecesario, 180)
        Me.Invalidate()

    End Sub


    Private Function CalcularAnchoNecesario() As Integer

        Dim x As Integer = 150

        For Each inst As InstruccionMusical In instrucciones

            If inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "nota" Then

                x += 52

            ElseIf inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "simbolo" Then

                Dim simbolo As String = ""

                If inst.Simbolo IsNot Nothing Then
                    simbolo = inst.Simbolo.ToLower().Trim()
                End If

                If simbolo = "compas" Then
                    x += 38
                ElseIf simbolo = "silencio" Then
                    x += 46
                End If

            End If

        Next

        Return Math.Max(Me.ClientSize.Width, x + 90)

    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
        g.TranslateTransform(Me.AutoScrollPosition.X, Me.AutoScrollPosition.Y)

        If instrucciones Is Nothing OrElse instrucciones.Count = 0 Then
            DibujarMensajeInicial(g)
            Return
        End If

        DibujarPentagrama(g)

    End Sub

    Private Sub DibujarMensajeInicial(ByVal g As Graphics)

        Using fuenteTitulo As New Font("Segoe UI", 15, FontStyle.Bold),
              fuenteTexto As New Font("Segoe UI", 10, FontStyle.Regular),
              brochaTitulo As New SolidBrush(Color.FromArgb(32, 42, 58)),
              brochaTexto As New SolidBrush(Color.FromArgb(100, 116, 139))

            g.DrawString("Pentagrama vacío", fuenteTitulo, brochaTitulo, 22, 22)
            g.DrawString("Ingrese instrucciones válidas y presione Compilar.", fuenteTexto, brochaTexto, 24, 60)

        End Using

    End Sub

    Private Sub DibujarPentagrama(ByVal g As Graphics)

        Dim staffLeft As Integer = 42
        Dim staffTop As Integer = 62
        Dim lineGap As Integer = 12
        Dim staffBottom As Integer = staffTop + (lineGap * 4)

        Dim xClave As Integer = staffLeft + 3
        Dim xTiempo As Integer = staffLeft + 64
        Dim xInicioNotas As Integer = staffLeft + 132

        Dim xCursor As Integer = xInicioNotas
        Dim numeroCompas As Integer = 1

        For Each inst As InstruccionMusical In instrucciones

            If inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "nota" Then

                xCursor += 52

            ElseIf inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "simbolo" Then

                Dim simbolo As String = ""

                If inst.Simbolo IsNot Nothing Then
                    simbolo = inst.Simbolo.ToLower().Trim()
                End If

                If simbolo = "compas" Then
                    xCursor += 38
                ElseIf simbolo = "silencio" Then
                    xCursor += 46
                End If

            End If

        Next

        Dim xBarraFinalDelgada As Integer = xCursor + 8
        Dim xBarraFinalGruesa As Integer = xBarraFinalDelgada + 8
        Dim staffRight As Integer = xBarraFinalGruesa + 4

        Using lapizPentagrama As New Pen(colorLinea, 1.25F),
              lapizBarra As New Pen(colorFigura, 1.6F),
              brochaFigura As New SolidBrush(colorFigura),
              fuenteNumero As New Font("Georgia", 11, FontStyle.Regular),
              fuenteTiempo As New Font("Georgia", 23, FontStyle.Bold),
              brochaNumero As New SolidBrush(Color.FromArgb(120, 120, 120))

            For i As Integer = 0 To 4
                Dim y As Integer = staffTop + (i * lineGap)
                g.DrawLine(lapizPentagrama, staffLeft, y, staffRight, y)
            Next

            g.DrawLine(lapizBarra, staffLeft, staffTop, staffLeft, staffBottom)

            DibujarClaveSol(g, xClave, staffTop - 46)
            g.DrawString("4", fuenteTiempo, brochaFigura, xTiempo, staffTop - 10)
            g.DrawString("4", fuenteTiempo, brochaFigura, xTiempo, staffTop + 15)

            g.DrawString("1", fuenteNumero, brochaNumero, xInicioNotas - 2, staffTop - 21)

            xCursor = xInicioNotas

            For Each inst As InstruccionMusical In instrucciones

                If inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "nota" Then

                    Dim tono As String = ""
                    Dim tiempo As String = ""

                    If inst.Tono IsNot Nothing Then
                        tono = inst.Tono.ToLower().Trim()
                    End If

                    If inst.Tiempo IsNot Nothing Then
                        tiempo = inst.Tiempo.Trim()
                    End If

                    DibujarNota(g, xCursor, tono, tiempo, staffTop, lineGap)

                    xCursor += 52

                ElseIf inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "simbolo" Then

                    Dim simbolo As String = ""

                    If inst.Simbolo IsNot Nothing Then
                        simbolo = inst.Simbolo.ToLower().Trim()
                    End If

                    If simbolo = "compas" Then

                        g.DrawLine(lapizBarra, xCursor, staffTop - 1, xCursor, staffBottom + 1)

                        numeroCompas += 1
                        g.DrawString(numeroCompas.ToString(), fuenteNumero, brochaNumero, xCursor + 6, staffTop - 21)

                        xCursor += 38

                    ElseIf simbolo = "silencio" Then

                        DibujarSilencio(g, xCursor - 2, staffTop - 7)
                        xCursor += 46

                    End If

                End If

            Next

            Using lapizFinalDelgado As New Pen(colorFigura, 1.8F),
                  lapizFinalGrueso As New Pen(colorFigura, 4.0F)

                g.DrawLine(lapizFinalDelgado, xBarraFinalDelgada, staffTop - 1, xBarraFinalDelgada, staffBottom + 1)
                g.DrawLine(lapizFinalGrueso, xBarraFinalGruesa, staffTop - 1, xBarraFinalGruesa, staffBottom + 1)

            End Using

        End Using

    End Sub

    Private Sub DibujarNota(ByVal g As Graphics,
                            ByVal x As Integer,
                            ByVal tono As String,
                            ByVal tiempo As String,
                            ByVal staffTop As Integer,
                            ByVal lineGap As Integer)

        Dim y As Integer = ObtenerPosicionVertical(tono, staffTop, lineGap)
        Dim staffBottom As Integer = staffTop + (lineGap * 4)

        Dim esNegra As Boolean = (tiempo = "1")
        Dim esBlanca As Boolean = (tiempo = "2")
        Dim esRedonda As Boolean = (tiempo = "4")

        If Not esNegra AndAlso Not esBlanca AndAlso Not esRedonda Then
            esNegra = True
        End If

        Using lapizLinea As New Pen(colorLinea, 1.15F)

            If y > staffBottom + 3 Then

                Dim yAux As Integer = staffBottom + lineGap

                While yAux <= y + 2
                    g.DrawLine(lapizLinea, x - 16, yAux, x + 16, yAux)
                    yAux += lineGap
                End While

            End If

            If y < staffTop - 3 Then

                Dim yAux As Integer = staffTop - lineGap

                While yAux >= y - 2
                    g.DrawLine(lapizLinea, x - 16, yAux, x + 16, yAux)
                    yAux -= lineGap
                End While

            End If

        End Using

        If esRedonda Then

            DibujarCabezaNota(g, x, y, False, True)

        ElseIf esBlanca Then

            DibujarCabezaNota(g, x, y, False, False)
            DibujarPlica(g, x, y)

        ElseIf esNegra Then

            DibujarCabezaNota(g, x, y, True, False)
            DibujarPlica(g, x, y)

        End If

    End Sub

    Private Sub DibujarCabezaNota(ByVal g As Graphics,
                                  ByVal x As Integer,
                                  ByVal y As Integer,
                                  ByVal rellena As Boolean,
                                  ByVal redonda As Boolean)

        Dim estado As GraphicsState = g.Save()

        g.TranslateTransform(x, y)
        g.RotateTransform(-18)

        Dim ancho As Integer = If(redonda, 23, 21)
        Dim alto As Integer = 14
        Dim rect As New RectangleF(-ancho / 2.0F, -alto / 2.0F, ancho, alto)

        Using lapiz As New Pen(colorFigura, 2.1F),
              brochaFigura As New SolidBrush(colorFigura),
              brochaFondo As New SolidBrush(Me.BackColor)

            If rellena Then
                g.FillEllipse(brochaFigura, rect)
                g.DrawEllipse(lapiz, rect)
            Else
                g.FillEllipse(brochaFondo, rect)
                g.DrawEllipse(lapiz, rect)
            End If

        End Using

        g.Restore(estado)

    End Sub

    Private Sub DibujarPlica(ByVal g As Graphics, ByVal x As Integer, ByVal y As Integer)

        Using lapiz As New Pen(colorFigura, 2.0F)
            g.DrawLine(lapiz, x + 9, y, x + 9, y - 44)
        End Using

    End Sub

    Private Sub DibujarSilencio(ByVal g As Graphics, ByVal x As Integer, ByVal y As Integer)

        Dim simboloSilencio As String = Char.ConvertFromUtf32(&H1D13D) ' Quarter Rest

        Using fuente As New Font("Segoe UI Symbol", 52, FontStyle.Regular, GraphicsUnit.Pixel),
          brocha As New SolidBrush(colorFigura)

            g.DrawString(simboloSilencio, fuente, brocha, x, y)

        End Using

    End Sub

    Private Sub DibujarClaveSol(ByVal g As Graphics, ByVal x As Integer, ByVal y As Integer)

        Dim simboloClave As String = Char.ConvertFromUtf32(&H1D11E) ' G Clef

        Using fuente As New Font("Segoe UI Symbol", 78, FontStyle.Regular, GraphicsUnit.Pixel),
          brocha As New SolidBrush(colorFigura)

            g.DrawString(simboloClave, fuente, brocha, x, y)

        End Using

    End Sub

    Private Function ObtenerPosicionVertical(ByVal tono As String,
                                             ByVal staffTop As Integer,
                                             ByVal lineGap As Integer) As Integer

        Dim medio As Integer = CInt(lineGap / 2)

        Select Case tono.ToLower().Trim()

            Case "b"
                Return staffTop + (medio * 4)

            Case "a"
                Return staffTop + (medio * 5)

            Case "g"
                Return staffTop + (medio * 6)

            Case "f"
                Return staffTop + (medio * 7)

            Case "e"
                Return staffTop + (medio * 8)

            Case "d"
                Return staffTop + (medio * 9)

            Case "c"
                Return staffTop + (medio * 10)

            Case Else
                Return staffTop + (medio * 6)

        End Select

    End Function

End Class

Public Class ReproductorMelodia

    Private reproductor As SoundPlayer
    Private flujoActual As MemoryStream

    Private Const FRECUENCIA_MUESTREO As Integer = 44100
    Private Const AMPLITUD As Integer = 12000

    Public Sub Reproducir(ByVal instrucciones As List(Of InstruccionMusical))

        Detener()

        If instrucciones Is Nothing OrElse instrucciones.Count = 0 Then
            Return
        End If

        Dim muestras As New List(Of Short)()

        For Each inst As InstruccionMusical In instrucciones

            If inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "nota" Then

                Dim tono As String = ""
                Dim tiempo As String = ""

                If inst.Tono IsNot Nothing Then
                    tono = inst.Tono.ToLower().Trim()
                End If

                If inst.Tiempo IsNot Nothing Then
                    tiempo = inst.Tiempo.Trim()
                End If

                Dim frecuencia As Double = ObtenerFrecuencia(tono)
                Dim duracion As Integer = ObtenerDuracionMs(tiempo)

                AgregarNota(muestras, frecuencia, duracion)

            ElseIf inst.Tipo IsNot Nothing AndAlso inst.Tipo.ToLower().Trim() = "simbolo" Then

                Dim simbolo As String = ""

                If inst.Simbolo IsNot Nothing Then
                    simbolo = inst.Simbolo.ToLower().Trim()
                End If

                If simbolo = "silencio" Then
                    AgregarSilencio(muestras, 500)
                End If

                ' simbolo(compas) no produce sonido.
                ' Solo sirve para separar visualmente el pentagrama.

            End If

        Next

        If muestras.Count = 0 Then
            Return
        End If

        flujoActual = CrearArchivoWavEnMemoria(muestras)
        reproductor = New SoundPlayer(flujoActual)
        reproductor.Play()

    End Sub

    Public Sub Detener()

        Try
            If reproductor IsNot Nothing Then
                reproductor.Stop()
                reproductor.Dispose()
                reproductor = Nothing
            End If

            If flujoActual IsNot Nothing Then
                flujoActual.Dispose()
                flujoActual = Nothing
            End If
        Catch
        End Try

    End Sub

    Private Function ObtenerFrecuencia(ByVal tono As String) As Double

        ' Escala básica en clave de sol usando una octava simple:
        ' c = Do, d = Re, e = Mi, f = Fa, g = Sol, a = La, b = Si.

        Select Case tono.ToLower().Trim()
            Case "c"
                Return 261.63 ' Do
            Case "d"
                Return 293.66 ' Re
            Case "e"
                Return 329.63 ' Mi
            Case "f"
                Return 349.23 ' Fa
            Case "g"
                Return 392.0  ' Sol
            Case "a"
                Return 440.0  ' La
            Case "b"
                Return 493.88 ' Si
            Case Else
                Return 392.0  ' Sol por defecto
        End Select

    End Function

    Private Function ObtenerDuracionMs(ByVal tiempo As String) As Integer

        ' Según tu lógica actual:
        ' 1 = negra
        ' 2 = blanca
        ' 4 = redonda

        Select Case tiempo.Trim()
            Case "1"
                Return 500
            Case "2"
                Return 1000
            Case "4"
                Return 2000
            Case Else
                Return 500
        End Select

    End Function

    Private Sub AgregarNota(ByVal muestras As List(Of Short),
                            ByVal frecuencia As Double,
                            ByVal duracionMs As Integer)

        Dim totalMuestras As Integer = CInt((FRECUENCIA_MUESTREO * duracionMs) / 1000)
        Dim fadeMuestras As Integer = Math.Min(400, Math.Max(1, totalMuestras \ 10))

        For i As Integer = 0 To totalMuestras - 1

            Dim envolvente As Double = 1.0

            If i < fadeMuestras Then
                envolvente = i / CDbl(fadeMuestras)
            ElseIf i > totalMuestras - fadeMuestras Then
                envolvente = (totalMuestras - i) / CDbl(fadeMuestras)
            End If

            Dim valor As Double = Math.Sin(2.0 * Math.PI * frecuencia * i / FRECUENCIA_MUESTREO)
            Dim muestra As Short = CShort(AMPLITUD * envolvente * valor)

            muestras.Add(muestra)

        Next

        ' Pequeña separación entre notas para que no suenen pegadas
        AgregarSilencio(muestras, 40)

    End Sub

    Private Sub AgregarSilencio(ByVal muestras As List(Of Short),
                                ByVal duracionMs As Integer)

        Dim totalMuestras As Integer = CInt((FRECUENCIA_MUESTREO * duracionMs) / 1000)

        For i As Integer = 0 To totalMuestras - 1
            muestras.Add(0)
        Next

    End Sub

    Private Function CrearArchivoWavEnMemoria(ByVal muestras As List(Of Short)) As MemoryStream

        Dim flujo As New MemoryStream()
        Dim bytesAudio As Integer = muestras.Count * 2

        Using escritor As New BinaryWriter(flujo, Encoding.ASCII, True)

            escritor.Write(Encoding.ASCII.GetBytes("RIFF"))
            escritor.Write(36 + bytesAudio)
            escritor.Write(Encoding.ASCII.GetBytes("WAVE"))

            escritor.Write(Encoding.ASCII.GetBytes("fmt "))
            escritor.Write(16)
            escritor.Write(CShort(1))
            escritor.Write(CShort(1))
            escritor.Write(FRECUENCIA_MUESTREO)
            escritor.Write(FRECUENCIA_MUESTREO * 2)
            escritor.Write(CShort(2))
            escritor.Write(CShort(16))

            escritor.Write(Encoding.ASCII.GetBytes("data"))
            escritor.Write(bytesAudio)

            For Each muestra As Short In muestras
                escritor.Write(muestra)
            Next

        End Using

        flujo.Position = 0
        Return flujo

    End Function

End Class