Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundLedPanel
    Inherits Panel

    Private _ledColor As Color = Color.Gray

    <DefaultValue(GetType(Color), "Gray")>
    Public Property LedColor As Color
        Get
            Return _ledColor
        End Get
        Set(value As Color)
            If _ledColor = value Then Return
            _ledColor = value
            Me.Invalidate()
        End Set
    End Property

    Private Function ShouldSerializeLedColor() As Boolean
        Return _ledColor <> Color.Gray
    End Function

    Private Sub ResetLedColor()
        LedColor = Color.Gray
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim w As Integer = Math.Max(1, Me.Width)
        Dim h As Integer = Math.Max(1, Me.Height)
        Dim rect As New Rectangle(2, 2, Math.Max(1, w - 5), Math.Max(1, h - 5))

        Dim isOn As Boolean = Not (_ledColor = Color.Gray OrElse _ledColor = Color.Transparent OrElse _ledColor = Color.Black)
        Dim baseColor As Color = If(isOn, _ledColor, Color.FromArgb(45, 45, 45))
        Dim highlight As Color = If(isOn, Color.White, Color.FromArgb(90, 90, 90))

        If isOn Then
            Using glow As New SolidBrush(Color.FromArgb(90, baseColor))
                e.Graphics.FillEllipse(glow, 0, 0, w - 1, h - 1)
            End Using
        End If

        Using brush As New LinearGradientBrush(rect, highlight, baseColor, LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillEllipse(brush, rect)
        End Using

        If isOn Then
            Using shine As New SolidBrush(Color.FromArgb(160, Color.White))
                e.Graphics.FillEllipse(shine, 6, 5, Math.Max(4, w \ 3), Math.Max(4, h \ 3))
            End Using
        End If

        Using p As New Pen(Color.Black, 2)
            e.Graphics.DrawEllipse(p, rect)
        End Using
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Me.Invalidate()
    End Sub
End Class
