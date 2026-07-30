Imports System.IO
Imports System.Windows.Forms.DataVisualization.Charting
Public Class Form1
    Dim startpath As String = Application.StartupPath
    Dim listfiles As String()
    Dim Nframes As Integer
    Dim path As String
    Dim Nparticles() As Integer
    Dim name As String
    Dim Nder As Integer
    Dim gder(1000) As Single
    Dim Nft As Integer
    Dim Npartmean As Single
    Dim norm As Double
    Dim area As Single
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim diag As New FolderBrowserDialog()
        Dim line As String
        Dim temp() As String
        Dim x(9999), y(9999) As Single
        Dim j As Integer
        Dim xmin(9), xmax(9), ymin(9), ymax(9) As Single
        Dim xminmean, xmaxmean, yminmean, ymaxmean As Single
        Dim A1, A2, A3, A4 As Single
        diag.Description = "Seleccionar folder con Frames"
        diag.SelectedPath = startpath
        If diag.ShowDialog() = DialogResult.OK Then
            path = diag.SelectedPath & "\"
        Else
            Exit Sub
        End If
        listfiles = Directory.GetFiles(path, "*.csv")
        'For i = 0 To listfiles.Length - 1
        'ListBox1.Items.Add(listfiles(i).Substring(path.Length))
        'Next
        Label1.Text = listfiles.Length
        Nframes = listfiles.Length
        Button2.Enabled = True
        ReDim Nparticles(listfiles.Length - 1)
        For i = 0 To 9
            ReDim x(9999)
            ReDim y(9999)
            Dim reader As New StreamReader(listfiles(i))
            reader.ReadLine()
            j = 0
            Do While reader.Peek <> -1
                line = reader.ReadLine()
                temp = line.Split(",")
                x(j) = temp(1)
                y(j) = temp(2)
                j = j + 1
            Loop
            ReDim Preserve x(j - 1)
            ReDim Preserve y(j - 1)
            xmin(i) = x.Min
            xmax(i) = x.Max
            ymin(i) = y.Min
            ymax(i) = y.Max
        Next
        xminmean = xmin.Average
        xmaxmean = xmax.Average
        yminmean = ymin.Average
        ymaxmean = ymax.Average
        A1 = xminmean * 1024
        A2 = (1024 - xmaxmean) * 1024
        A3 = (1024 - ymaxmean) * (xmaxmean - xminmean)
        A4 = yminmean * (xmaxmean - xminmean)
        area = ((TextBox1.Text * TextBox2.Text) - (A1 + A2 + A3 + A4)) / (TextBox5.Text ^ 2)
        Label15.Text = area
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Chart1.Series.Clear()
        ListBox1.Items.Clear()
        Label3.Text = 0
        Npartmean = 0
        BackgroundWorker1.WorkerSupportsCancellation = True
        BackgroundWorker1.WorkerReportsProgress = True
        BackgroundWorker1.RunWorkerAsync()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim sigma As Single = TextBox5.Text
        Dim deltar As Single = TextBox3.Text
        Dim Maxr As Single = TextBox4.Text
        Dim j As Integer
        Nder = CInt(Maxr / deltar)
        Dim line As String
        Dim temp() As String
        Dim x(9999), y(9999) As Single
        ReDim gder(Nder)
        Dim Dist As Single
        Dim temporal As Integer = path.Length
        Dim np As Integer
        norm = 0
        Nft = 0
        For i = 0 To Nframes - 1
            np = 0
            Dim reader As New StreamReader(listfiles(i))
            reader.ReadLine()
            j = 0
            name = listfiles(i).Remove(0, temporal)
            If BackgroundWorker1.CancellationPending Then
                BackgroundWorker1.ReportProgress(CInt(j * 100 / Nframes), "Cancelling...")
                Exit For
            End If
            BackgroundWorker1.ReportProgress(CInt(j * 100 / Nframes), "Running..." & j.ToString)
            Do While reader.Peek <> -1
                line = reader.ReadLine()
                temp = line.Split(",")
                x(j) = temp(1)
                y(j) = temp(2)
                j = j + 1
            Loop
            Nparticles(i) = j - 1
            'For j = 0 To Nparticles - 1
            'line = reader.ReadLine()
            'temp = line.Split(",")
            'xcm(j) = temp(1)
            'ycm(j) = temp(2)
            'Next
            reader.Close()
            For m = 0 To Nparticles(i) - 2
                If x(m) > Maxr And x(m) < TextBox1.Text - Maxr And y(m) > Maxr And y(m) < TextBox2.Text - Maxr Then
                    For n = m + 1 To Nparticles(i) - 1
                        Dist = Math.Sqrt((x(n) - x(m)) ^ 2 + (y(n) - y(m)) ^ 2)
                        norm = norm + 1
                        If Dist < Maxr Then
                            gder(CInt(Dist / deltar)) += 1
                            'norm = norm + 1
                        End If
                    Next
                End If
            Next
            'For p = 0 To gder.Length - 1
            'gder(p) = gder(p) / Nparticles
            'Next
            Nft = Nft + 1
        Next
        For p = 0 To Nft - 1
            Npartmean = Npartmean + Nparticles(p)
        Next
        Npartmean = Npartmean / Nft
        'Label9.Text = "Done"
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ListBox1.Items.Add(name)
        ListBox1.TopIndex = ListBox1.Items.Count - 1
        Label3.Text = Label3.Text + 1
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Dim deltar As Single = TextBox3.Text
        'area=(TextBox1.Text * TextBox2.Text / (TextBox5.Text) ^ 2)
        'area = 1017415.18 / ((TextBox5.Text) ^ 2)
        Chart1.Series.Add("gofr")
        Chart1.Series("gofr").ChartType = SeriesChartType.Line
        Dim writer As New StreamWriter(startpath & "/gder" & TextBox6.Text & ".dat")
        For j = 0 To Nder - 1
            'writer.WriteLine(Math.Round((j * deltar + deltar / 2) / TextBox5.Text, 3) & Chr(9) & gder(j) * area / (norm * 3.141592 * (2 * j + 1) * (deltar / TextBox5.Text) ^ 2))
            'Chart1.Series("gofr").Points.AddXY(Math.Round((j * deltar + deltar / 2) / TextBox5.Text, 3), gder(j) * area / (norm * 3.141592 * (2 * j + 1) * (deltar / TextBox5.Text) ^ 2))
            writer.WriteLine(Math.Round((j * deltar + deltar / 2) / TextBox5.Text, 3) & Chr(9) & gder(j) * area / (norm * 3.141592 * (2 * j + 1) * (deltar / TextBox5.Text) ^ 2))
            Chart1.Series("gofr").Points.AddXY(Math.Round((j * deltar + deltar / 2) / TextBox5.Text, 3), gder(j) * area / (norm * 3.141592 * (2 * j + 1) * (deltar / TextBox5.Text) ^ 2))
        Next
        writer.Close()
        Label13.Text = (Npartmean / area)
        Label10.Text = Npartmean
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        BackgroundWorker1.CancelAsync()
    End Sub
End Class
