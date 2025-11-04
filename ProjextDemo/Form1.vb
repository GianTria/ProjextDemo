Imports System.IO

Public Class Form1

    Private Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click
        Try
            Dim filePath As String = "Sample.txt" 'File location

            Using writer As New StreamWriter(filePath, True)
                writer.WriteLine("Hello this is a test file")
                writer.WriteLine("Second Line of Text")


            End Using
            MessageBox.Show("Data Written Successfully", "Success")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
        Dim filePath As String = "sample.txt"

        Using reader As New StreamReader(filePath)
            Dim content As String = reader.ReadToEnd()
            MessageBox.Show("File Content: " + content)
        End Using
    End Sub

    Private Sub btnReadPerLine_Click(sender As Object, e As EventArgs) Handles btnReadPerLine.Click
        Dim filePath As String = "sample.txt"
        Using reader As New StreamReader(filePath)
            Dim line As String
            line = Console.ReadLine()
            While (line IsNot Nothing)
                ListBox1.Items.Add(line)
                line = reader.ReadLine()
            End While
        End Using
    End Sub
End Class
