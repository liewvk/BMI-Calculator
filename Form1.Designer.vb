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
        Label1 = New Label()
        lblWeight = New Label()
        lblHeight = New Label()
        lblBMI = New Label()
        btnCalculate = New Button()
        txtWeight = New TextBox()
        txtHeight = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(266, 68)
        Label1.Name = "Label1"
        Label1.Size = New Size(173, 31)
        Label1.TabIndex = 0
        Label1.Text = "BMI Calculator"
        ' 
        ' lblWeight
        ' 
        lblWeight.AutoSize = True
        lblWeight.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWeight.Location = New Point(98, 142)
        lblWeight.Name = "lblWeight"
        lblWeight.Size = New Size(113, 28)
        lblWeight.TabIndex = 1
        lblWeight.Text = "Weight(kg):"
        ' 
        ' lblHeight
        ' 
        lblHeight.AutoSize = True
        lblHeight.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHeight.Location = New Point(98, 194)
        lblHeight.Name = "lblHeight"
        lblHeight.Size = New Size(113, 28)
        lblHeight.TabIndex = 1
        lblHeight.Text = "Height(cm):"
        ' 
        ' lblBMI
        ' 
        lblBMI.AutoSize = True
        lblBMI.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBMI.Location = New Point(305, 338)
        lblBMI.Name = "lblBMI"
        lblBMI.Size = New Size(100, 28)
        lblBMI.TabIndex = 2
        lblBMI.Text = "BMI Score"
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCalculate.Location = New Point(270, 241)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(174, 44)
        btnCalculate.TabIndex = 3
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' txtWeight
        ' 
        txtWeight.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtWeight.Location = New Point(278, 149)
        txtWeight.Name = "txtWeight"
        txtWeight.Size = New Size(182, 34)
        txtWeight.TabIndex = 4
        ' 
        ' txtHeight
        ' 
        txtHeight.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHeight.Location = New Point(278, 194)
        txtHeight.Name = "txtHeight"
        txtHeight.Size = New Size(178, 34)
        txtHeight.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtHeight)
        Controls.Add(txtWeight)
        Controls.Add(btnCalculate)
        Controls.Add(lblBMI)
        Controls.Add(lblHeight)
        Controls.Add(lblWeight)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "BMI Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblWeight As Label
    Friend WithEvents lblHeight As Label
    Friend WithEvents lblBMI As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents txtWeight As TextBox
    Friend WithEvents txtHeight As TextBox

End Class
