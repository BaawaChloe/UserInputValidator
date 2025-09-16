Public Class Form1
    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        Dim age As Integer

        ' Try for a graceful handler for potential errors:)
        Try
            age = Integer.Parse(TextBox1.Text)
            If age < 0 Then
                'if input is a negative number then it read/displays invalid

                Label1.Text = "Age cannot be negative"


            Else
                'if input is non negative then it read as valid and proceeds to display age

                Label1.Text = "Valid age entered: " & age.ToString


            End If
            If age < 60 & 100 Then
                'roast oldies
                Label3.Text = "Damn bru you old"
            Else
                'you good
                Label3.Text = "You good"
            End If
        Catch ex As FormatException
            'executes block if input is not a number
            'custom error message will be displayed 
            Label1.Text = "Invalid input, Please enter a valid number"
        Catch ex As Exception
            'for unexpected errors display:
            Label1.Text = "An Unknown error has occured."

        End Try


    End Sub
End Class
