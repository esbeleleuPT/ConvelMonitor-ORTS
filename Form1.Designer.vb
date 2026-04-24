<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        ledVelExcesso = New RoundLedPanel()
        btnAck = New Button()
        lblAuxDisplay = New Label()
        ledEmergency = New RoundLedPanel()
        btnReset = New Button()
        btnStart = New Button()
        lblConnection = New Label()
        lblMainDisplay = New Label()
        btnIntdados = New Button()
        ledErroSistema = New RoundLedPanel()
        ledBalizaErro = New RoundLedPanel()
        ledAnulRestricao = New RoundLedPanel()
        ledIntDados = New RoundLedPanel()
        ledManobras = New RoundLedPanel()
        SuspendLayout()
        ' 
        ' ledVelExcesso
        ' 
        ledVelExcesso.BackColor = Color.Transparent
        ledVelExcesso.ForeColor = Color.Transparent
        ledVelExcesso.LedColor = Color.Green
        ledVelExcesso.Location = New Point(334, 227)
        ledVelExcesso.Name = "ledVelExcesso"
        ledVelExcesso.Size = New Size(30, 30)
        ledVelExcesso.TabIndex = 1
        ' 
        ' btnAck
        ' 
        btnAck.BackColor = Color.Transparent
        btnAck.ForeColor = Color.Transparent
        btnAck.Location = New Point(42, 247)
        btnAck.Name = "btnAck"
        btnAck.Size = New Size(30, 28)
        btnAck.TabIndex = 2
        btnAck.UseVisualStyleBackColor = False
        ' 
        ' lblAuxDisplay
        ' 
        lblAuxDisplay.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblAuxDisplay.BackColor = Color.Transparent
        lblAuxDisplay.Font = New Font("DS-Digital", 70.0F, FontStyle.Bold)
        lblAuxDisplay.ForeColor = Color.Yellow
        lblAuxDisplay.ImageAlign = ContentAlignment.MiddleLeft
        lblAuxDisplay.Location = New Point(76, 199)
        lblAuxDisplay.Margin = New Padding(0)
        lblAuxDisplay.Name = "lblAuxDisplay"
        lblAuxDisplay.Size = New Size(199, 76)
        lblAuxDisplay.TabIndex = 3
        lblAuxDisplay.Text = "000"
        lblAuxDisplay.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ledEmergency
        ' 
        ledEmergency.BackColor = Color.Transparent
        ledEmergency.ForeColor = Color.LightYellow
        ledEmergency.LedColor = Color.FromArgb(CByte(192), CByte(192), CByte(0))
        ledEmergency.Location = New Point(556, 198)
        ledEmergency.Name = "ledEmergency"
        ledEmergency.Size = New Size(30, 30)
        ledEmergency.TabIndex = 2
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.Transparent
        btnReset.ForeColor = Color.Transparent
        btnReset.Location = New Point(556, 247)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(31, 28)
        btnReset.TabIndex = 4
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' btnStart
        ' 
        btnStart.BackColor = Color.Transparent
        btnStart.Font = New Font("Microsoft Sans Serif", 14.0F)
        btnStart.ForeColor = Color.Black
        btnStart.Location = New Point(12, 364)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(164, 44)
        btnStart.TabIndex = 5
        btnStart.Text = "Start"
        btnStart.UseVisualStyleBackColor = False
        ' 
        ' lblConnection
        ' 
        lblConnection.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblConnection.BackColor = Color.Transparent
        lblConnection.Font = New Font("Bahnschrift", 30.0F)
        lblConnection.ForeColor = Color.Lime
        lblConnection.Location = New Point(821, 416)
        lblConnection.Margin = New Padding(0)
        lblConnection.Name = "lblConnection"
        lblConnection.Size = New Size(691, 19)
        lblConnection.TabIndex = 6
        lblConnection.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblMainDisplay
        ' 
        lblMainDisplay.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblMainDisplay.BackColor = Color.Transparent
        lblMainDisplay.Font = New Font("DS-Digital", 70.0F, FontStyle.Bold)
        lblMainDisplay.ForeColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        lblMainDisplay.ImageAlign = ContentAlignment.MiddleLeft
        lblMainDisplay.Location = New Point(370, 198)
        lblMainDisplay.Margin = New Padding(0)
        lblMainDisplay.Name = "lblMainDisplay"
        lblMainDisplay.Size = New Size(186, 76)
        lblMainDisplay.TabIndex = 7
        lblMainDisplay.Text = "000"
        lblMainDisplay.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnIntdados
        ' 
        btnIntdados.BackColor = Color.Transparent
        btnIntdados.ForeColor = Color.Transparent
        btnIntdados.Location = New Point(1014, 247)
        btnIntdados.Name = "btnIntdados"
        btnIntdados.Size = New Size(28, 28)
        btnIntdados.TabIndex = 8
        btnIntdados.UseVisualStyleBackColor = False
        ' 
        ' ledErroSistema
        ' 
        ledErroSistema.BackColor = Color.Transparent
        ledErroSistema.ForeColor = Color.Transparent
        ledErroSistema.LedColor = Color.Red
        ledErroSistema.Location = New Point(261, 227)
        ledErroSistema.Name = "ledErroSistema"
        ledErroSistema.Size = New Size(30, 30)
        ledErroSistema.TabIndex = 2
        ' 
        ' ledBalizaErro
        ' 
        ledBalizaErro.BackColor = Color.Transparent
        ledBalizaErro.ForeColor = Color.Transparent
        ledBalizaErro.LedColor = Color.Yellow
        ledBalizaErro.Location = New Point(297, 227)
        ledBalizaErro.Name = "ledBalizaErro"
        ledBalizaErro.Size = New Size(30, 30)
        ledBalizaErro.TabIndex = 9
        ' 
        ' ledAnulRestricao
        ' 
        ledAnulRestricao.BackColor = Color.Transparent
        ledAnulRestricao.ForeColor = Color.Transparent
        ledAnulRestricao.LedColor = Color.Lime
        ledAnulRestricao.Location = New Point(623, 198)
        ledAnulRestricao.Name = "ledAnulRestricao"
        ledAnulRestricao.Size = New Size(30, 30)
        ledAnulRestricao.TabIndex = 10
        ' 
        ' ledIntDados
        ' 
        ledIntDados.BackColor = Color.Transparent
        ledIntDados.ForeColor = Color.Transparent
        ledIntDados.LedColor = Color.Red
        ledIntDados.Location = New Point(1014, 198)
        ledIntDados.Name = "ledIntDados"
        ledIntDados.Size = New Size(30, 30)
        ledIntDados.TabIndex = 3
        ' 
        ' ledManobras
        ' 
        ledManobras.BackColor = Color.Transparent
        ledManobras.ForeColor = Color.Transparent
        ledManobras.LedColor = Color.Red
        ledManobras.Location = New Point(42, 198)
        ledManobras.Name = "ledManobras"
        ledManobras.Size = New Size(30, 30)
        ledManobras.TabIndex = 11
        ' 
        ' Form1
        ' 
        AccessibleName = ""
        AutoScaleMode = AutoScaleMode.None
        BackColor = SystemColors.GrayText
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Center
        ClientSize = New Size(1539, 447)
        Controls.Add(ledManobras)
        Controls.Add(ledIntDados)
        Controls.Add(ledAnulRestricao)
        Controls.Add(ledBalizaErro)
        Controls.Add(ledErroSistema)
        Controls.Add(btnIntdados)
        Controls.Add(lblMainDisplay)
        Controls.Add(lblConnection)
        Controls.Add(btnStart)
        Controls.Add(btnReset)
        Controls.Add(ledEmergency)
        Controls.Add(lblAuxDisplay)
        Controls.Add(btnAck)
        Controls.Add(ledVelExcesso)
        DoubleBuffered = True
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Convel Monitor"
        ResumeLayout(False)
    End Sub
    Friend WithEvents ledVelExcesso As RoundLedPanel
    Friend WithEvents btnAck As Button
    Friend WithEvents lblAuxDisplay As Label
    Friend WithEvents ledEmergency As RoundLedPanel
    Friend WithEvents btnReset As Button
    Friend WithEvents btnStart As Button
    Friend WithEvents lblConnection As Label
    Friend WithEvents lblMainDisplay As Label
    Friend WithEvents btnIntdados As Button
    Friend WithEvents ledErroSistema As RoundLedPanel
    Friend WithEvents ledBalizaErro As RoundLedPanel
    Friend WithEvents ledAnulRestricao As RoundLedPanel
    Friend WithEvents ledIntDados As RoundLedPanel
    Friend WithEvents ledManobras As RoundLedPanel

End Class
