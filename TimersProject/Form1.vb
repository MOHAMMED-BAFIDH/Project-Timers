Public Class Form1


    Public Counter As Integer = 0
    Public Second As Integer = 0
    Public Minut As Integer = 0

    Private Sub BtnStart_Click(sender As Object, e As EventArgs) Handles BtnStart.Click
        Timer1.Start()
    End Sub

    Private Sub BtnStop_Click(sender As Object, e As EventArgs) Handles BtnStop.Click
        Timer1.Stop()
    End Sub



    Public Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick


        Counter += 1


        If Counter <= 60 Then

            If Counter <= 9 Then
                Label4.Text = ":0" + Counter.ToString()

            Else
                Label4.Text = ":" + Counter.ToString()

            End If

        End If




        If (Counter = 60) Then

            Second += 1
            If (Second <= 9) Then
                label2.Text = (":0" + Second).ToString()

            Else
                label2.Text = (":" + Second).ToString()


                Counter = 0
            End If
        End If





        If (Second = 60) Then

            Minut += 1

            If (Minut <= 9) Then
                label3.Text = (":0" + Minut).ToString()

            Else
                label3.Text = (":" + Minut).ToString()

                Counter = 0
                Second = 0
            End If

        End If


    End Sub

    Private Sub BtnReStart_Click(sender As Object, e As EventArgs) Handles BtnReStart.Click

        Timer1.Stop()

        Label4.Text = ":00"
        label2.Text = ":00"
        label3.Text = "00"

        Counter = 0
        Second = 0
        Minut = 0
    End Sub
End Class