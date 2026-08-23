Public Class Form1
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim weightKg, heightCm As Double

        If Not Double.TryParse(txtWeight.Text, weightKg) OrElse Not Double.TryParse(txtHeight.Text, heightCm) Then
            lblBMI.Text = "⚠ Enter valid weight and height."
            lblBMI.ForeColor = Color.OrangeRed
            Return
        End If

        If heightCm <= 0 OrElse weightKg <= 0 Then
            lblBMI.Text = "⚠ Values must be greater than zero."
            lblBMI.ForeColor = Color.OrangeRed
            Return
        End If

        ' BMI formula: weight(kg) / (height(m))^2
        Dim heightM As Double = heightCm / 100
        Dim bmi As Double = Math.Round(weightKg / (heightM * heightM), 1)

        ' Classify and colour-code using string interpolation
        Dim category As String
        If bmi < 18.5 Then : category = "Underweight" : lblBMI.ForeColor = Color.SteelBlue
        ElseIf bmi < 25.0 Then : category = "Normal weight" : lblBMI.ForeColor = Color.DarkGreen
        ElseIf bmi < 30.0 Then : category = "Overweight" : lblBMI.ForeColor = Color.DarkOrange
        Else : category = "Obese" : lblBMI.ForeColor = Color.Crimson
        End If

        lblBMI.Text = $"BMI: {bmi} — {category}"
        lblBMI.Font = New Font(lblBMI.Font, FontStyle.Bold)

    End Sub
End Class
