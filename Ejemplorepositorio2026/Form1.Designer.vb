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
        Txtingreso = New TextBox()
        cmdejecutar = New Button()
        Lblmostrar = New Label()
        SuspendLayout()
        ' 
        ' Txtingreso
        ' 
        Txtingreso.Location = New Point(254, 40)
        Txtingreso.Name = "Txtingreso"
        Txtingreso.Size = New Size(236, 27)
        Txtingreso.TabIndex = 0
        ' 
        ' cmdejecutar
        ' 
        cmdejecutar.Location = New Point(275, 151)
        cmdejecutar.Name = "cmdejecutar"
        cmdejecutar.Size = New Size(172, 103)
        cmdejecutar.TabIndex = 1
        cmdejecutar.Text = "Button1"
        cmdejecutar.UseVisualStyleBackColor = True
        ' 
        ' Lblmostrar
        ' 
        Lblmostrar.AutoSize = True
        Lblmostrar.Location = New Point(266, 102)
        Lblmostrar.Name = "Lblmostrar"
        Lblmostrar.Size = New Size(53, 20)
        Lblmostrar.TabIndex = 2
        Lblmostrar.Text = "Label1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Lblmostrar)
        Controls.Add(cmdejecutar)
        Controls.Add(Txtingreso)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Txtingreso As TextBox
    Friend WithEvents cmdejecutar As Button
    Friend WithEvents Lblmostrar As Label

End Class
