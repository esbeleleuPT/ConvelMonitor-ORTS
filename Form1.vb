Imports System.Collections.Concurrent
Imports System.Data.Common
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Drawing
Imports System.Media

Public Class Form1

    Private listener As TcpListener
    Private client As TcpClient
    Private stream As NetworkStream
    Private reader As StreamReader
    Private writer As StreamWriter

    Private ReadOnly values As New ConcurrentDictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Private WithEvents uiTimer As New Timer()
    Private blinkOn As Boolean = False
    Private ReadOnly LedOffColor As Color = Color.Gray

    Private signalPlayer As SoundPlayer = Nothing
    Private warningPlayer As SoundPlayer = Nothing
    Private warningSoundActive As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        uiTimer.Interval = 500
        uiTimer.Start()

        Try
            Dim baseDir As String = Application.StartupPath
            Dim signalPath As String = Path.Combine(baseDir, "CONVEL_Signal.wav")
            Dim warningPath As String = Path.Combine(baseDir, "CONVEL_Warning.wav")

            If File.Exists(signalPath) Then signalPlayer = New SoundPlayer(signalPath)
            If File.Exists(warningPath) Then warningPlayer = New SoundPlayer(warningPath)
        Catch
        End Try

        lblConnection.Text = "Estado: parado"

        lblMainDisplay.Text = ""
        lblAuxDisplay.Text = ""

        ledVelExcesso.LedColor = LedOffColor
        ledEmergency.LedColor = LedOffColor
        If HasControl("ledErroSistema") Then SetRoundLed("ledErroSistema", LedOffColor)
        If HasControl("ledIntDados") Then SetRoundLed("ledIntDados", LedOffColor)
        If HasControl("ledManobras") Then SetRoundLed("ledManobras", LedOffColor)

        If HasControl("ledFullBrake") Then CType(Me.Controls.Find("ledFullBrake", True)(0), Panel).BackColor = Color.Gray
        If HasControl("ledTco") Then CType(Me.Controls.Find("ledTco", True)(0), Panel).BackColor = Color.Gray

        ' Criar dinamicamente um botão ao lado de "Start" para reiniciar a ligação
        Try
            Dim btnResetConn As New Button()
            btnResetConn.Name = "btnResetConn"
            btnResetConn.Text = "Reset"
            btnResetConn.Size = New Size(75, btnStart.Height)
            btnResetConn.Location = New Point(btnStart.Location.X + btnStart.Width + 6, btnStart.Location.Y)
            AddHandler btnResetConn.Click, AddressOf btnResetConn_Click
            Me.Controls.Add(btnResetConn)
        Catch
            ' Se falhar por alguma razão (ex.: btnStart não existe), apenas ignorar
        End Try
    End Sub

    Private Async Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        Await StartListeningAsync()
    End Sub

    ' Inicia o listener e aceita a ligação do Open Rails (factored para reutilização)
    Private Async Function StartListeningAsync() As Task
        If listener IsNot Nothing Then Return

        Try
            listener = New TcpListener(IPAddress.Parse("127.0.0.1"), 5090)
            listener.Start()

            lblConnection.Text = "Estado: à escuta em 127.0.0.1:5090"
            btnStart.Enabled = False

            client = Await listener.AcceptTcpClientAsync()
            stream = client.GetStream()
            reader = New StreamReader(stream)
            writer = New StreamWriter(stream) With {.AutoFlush = True}

            lblConnection.Text = "Estado: Open Rails ligado"

            Await writer.WriteLineAsync("register(convel::speed)")
            Await writer.WriteLineAsync("register(convel::vperm)")
            Await writer.WriteLineAsync("register(convel::vtarget)")
            Await writer.WriteLineAsync("register(convel::status)")
            Await writer.WriteLineAsync("register(convel::mode)")
            Await writer.WriteLineAsync("register(convel::overspeed)")
            Await writer.WriteLineAsync("register(convel::emergency)")
            Await writer.WriteLineAsync("register(convel::systemerror)")
            Await writer.WriteLineAsync("register(convel::intdadosled)")
            Await writer.WriteLineAsync("register(convel::balizaerror)")
            Await writer.WriteLineAsync("register(convel::restricaoled)")
            Await writer.WriteLineAsync("register(convel::manobrasled)")
            Await writer.WriteLineAsync("register(convel::sound)")
            Await writer.WriteLineAsync("register(convel::fullbrake)")
            Await writer.WriteLineAsync("register(convel::tractioncutoff)")

            Dim _Task = ReadLoopAsync()
        Catch ex As Exception
            lblConnection.Text = "Erro: " & ex.Message
            btnStart.Enabled = True
        End Try
    End Function

    ' Manipulador do botão criado dinamicamente para reiniciar a ligação sem fechar a aplicação
    Private Async Sub btnResetConn_Click(sender As Object, e As EventArgs)
        Try
            lblConnection.Text = "Estado: a reiniciar ligação..."

            ' Fechar recursos existentes com segurança
            uiTimer.Stop()
            reader?.Dispose()
            writer?.Dispose()
            stream?.Dispose()
            client?.Close()
            listener?.Stop()

            reader = Nothing
            writer = Nothing
            stream = Nothing
            client = Nothing
            listener = Nothing

            btnStart.Enabled = True

            ' Reiniciar o timer e iniciar novamente o listener
            uiTimer.Start()
            Await StartListeningAsync()
        Catch ex As Exception
            lblConnection.Text = "Erro ao reiniciar: " & ex.Message
        End Try
    End Sub

    Private Async Function ReadLoopAsync() As Task
        Try
            While True
                Dim line As String = Await reader.ReadLineAsync()
                If line Is Nothing Then Exit While

                values("__lastline") = line

                Dim pos As Integer = line.IndexOf("="c)
                If pos > 0 Then
                    Dim key As String = line.Substring(0, pos).Trim()
                    Dim value As String = line.Substring(pos + 1).Trim()
                    values(key) = value

                    If key.Equals("convel::sound", StringComparison.OrdinalIgnoreCase) Then
                        HandleConvelSound(value)
                    End If
                End If
            End While
        Catch ex As Exception
            lblConnection.Text = "Ligação terminada"
        End Try
    End Function

    Private Async Sub btnAck_Click(sender As Object, e As EventArgs) Handles btnAck.Click
        Await SendCommandAsync("convel::ack=1")
    End Sub

    Private Async Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Await SendCommandAsync("convel::reset=1")
    End Sub

    Private Async Sub btnIntdados_Click(sender As Object, e As EventArgs) Handles btnIntdados.Click
        Await SendCommandAsync("convel::intdados=1")
    End Sub

    Private Async Function SendCommandAsync(command As String) As Task
        Try
            If writer IsNot Nothing Then
                Await writer.WriteLineAsync(command)
            End If
        Catch ex As Exception
            lblConnection.Text = "Erro ao enviar comando"
        End Try
    End Function

    Private Sub uiTimer_Tick(sender As Object, e As EventArgs) Handles uiTimer.Tick
        Dim vperm As String = GetVal("convel::vperm")
        Dim vtarget As String = GetVal("convel::vtarget")
        Dim status As String = GetVal("convel::status")
        Dim mode As String = GetVal("convel::mode")

        lblMainDisplay.Text = FormatDisplay(vperm)
        lblAuxDisplay.Text = FormatDisplay(vtarget)

        If HasControl("lblStatus") Then
            CType(Me.Controls.Find("lblStatus", True)(0), Label).Text = "Estado: " & status
        End If

        If HasControl("lblMode") Then
            CType(Me.Controls.Find("lblMode", True)(0), Label).Text = "Modo: " & mode
        End If

        If HasControl("lblRaw") Then
            CType(Me.Controls.Find("lblRaw", True)(0), Label).Text = GetVal("__lastline")
        End If

        blinkOn = Not blinkOn

        Dim isLampTest As Boolean = (status = "TESTE_LAMPADAS")
        Dim systemErrorOn As Boolean = IsTrueVal(GetVal("convel::systemerror"))
        Dim systemErrorColor As Color = LedOffColor

        If systemErrorOn Then
            If mode = "TESTE_PAINEL" AndAlso Not isLampTest Then
                systemErrorColor = If(blinkOn, Color.Red, LedOffColor)   '700: intermitente
            ElseIf Not isLampTest Then
                systemErrorColor = Color.Red                                   'arranque: aceso durante o bip longo
            End If
        End If

        SetRoundLed("ledErroSistema", systemErrorColor)

        Dim intDadosOn As Boolean = IsTrueVal(GetVal("convel::intdadosled"))
        SetRoundLed("ledIntDados", If(isLampTest OrElse (intDadosOn AndAlso blinkOn), Color.Red, LedOffColor))

        SetRoundLed("ledBalizaErro", If(isLampTest OrElse IsTrueVal(GetVal("convel::balizaerror")), Color.Yellow, LedOffColor))
        SetRoundLed("ledAnulRestricao", If(isLampTest OrElse IsTrueVal(GetVal("convel::restricaoled")), Color.Lime, LedOffColor))
        SetRoundLed("ledManobras", If(isLampTest OrElse IsTrueVal(GetVal("convel::manobrasled")), Color.Red, LedOffColor))

        SetRoundLed("ledVelExcesso", If(isLampTest OrElse IsTrueVal(GetVal("convel::overspeed")), Color.Lime, LedOffColor))
        SetRoundLed("ledEmergency", If(isLampTest OrElse IsTrueVal(GetVal("convel::emergency")), Color.Yellow, LedOffColor))
    End Sub

    Private Sub HandleConvelSound(value As String)
        Try
            If String.IsNullOrWhiteSpace(value) Then Return

            Select Case value.Trim().ToLowerInvariant()
                Case "signal", "signal_once", "long", "beep_long"
                    warningSoundActive = False
                    If warningPlayer IsNot Nothing Then warningPlayer.Stop()
                    If signalPlayer IsNot Nothing Then signalPlayer.Play()

                Case "warning_on", "warning", "repeat", "tu_tu_tu"
                    If Not warningSoundActive Then
                        warningSoundActive = True
                        If warningPlayer IsNot Nothing Then warningPlayer.PlayLooping()
                    End If

                Case "warning_off", "off", "stop"
                    warningSoundActive = False
                    If warningPlayer IsNot Nothing Then warningPlayer.Stop()
            End Select
        Catch
        End Try
    End Sub

    Private Function GetVal(key As String) As String
        Dim value As String = Nothing
        If values.TryGetValue(key, value) Then Return value
        Return "--"
    End Function

    Private Function IsTrueVal(value As String) As Boolean
        If String.IsNullOrWhiteSpace(value) Then Return False
        value = value.Trim().ToLowerInvariant()
        Return value = "1" OrElse value = "true" OrElse value = "on"
    End Function

    Private Function FormatDisplay(value As String) As String
        If String.IsNullOrWhiteSpace(value) OrElse value = "--" Then Return ""

        If value = "---" Then Return ""

        Dim n As Single
        If Single.TryParse(value.Replace(",", "."), Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, n) Then
            Return CInt(Math.Round(n)).ToString("000")
        End If

        Return ""
    End Function

    Private Sub SetRoundLed(controlName As String, color As Color)
        Dim matches = Me.Controls.Find(controlName, True)
        If matches Is Nothing OrElse matches.Length = 0 Then Return

        Dim led = TryCast(matches(0), RoundLedPanel)
        If led IsNot Nothing Then
            If led.LedColor <> color Then
                led.LedColor = color
            End If
        End If
    End Sub

    Private Function HasControl(controlName As String) As Boolean
        Return Me.Controls.Find(controlName, True).Length > 0
    End Function

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            uiTimer.Stop()
            reader?.Dispose()
            writer?.Dispose()
            stream?.Dispose()
            client?.Close()
            listener?.Stop()
        Catch
        End Try
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub ledEmergency_Paint(sender As Object, e As PaintEventArgs) Handles ledEmergency.Paint

    End Sub

    Private Sub ledVelExcesso_Paint(sender As Object, e As PaintEventArgs) Handles ledVelExcesso.Paint

    End Sub
End Class
