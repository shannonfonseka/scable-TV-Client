Imports System.ComponentModel
Imports System.IO
Public Class Form1
    Dim file As IO.StreamReader
    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        frmSettings.Show()
        frmSettings.Focus()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If My.Settings.settingsTheme = "Light" Then
            Me.BackColor = Color.White
            Me.ForeColor = Color.Black
            lstbxChannels.BackColor = Color.White
            lstbxChannels.ForeColor = Color.Black
            StatusStrip1.BackColor = Color.White
            txtbxSearch.BackColor = Color.White
            txtbxSearch.ForeColor = Color.Black
            trkbrSeekbar.Theme = MetroFramework.MetroThemeStyle.Light
        ElseIf My.Settings.settingsTheme = "Dark" Then
            Me.BackColor = Color.FromArgb(20, 20, 20)
            Me.ForeColor = Color.White
            lstbxChannels.BackColor = Color.FromArgb(20, 20, 20)
            lstbxChannels.ForeColor = Color.White
            StatusStrip1.BackColor = Color.FromArgb(20, 20, 20)
            txtbxSearch.BackColor = Color.FromArgb(20, 20, 20)
            txtbxSearch.ForeColor = Color.White
            trkbrSeekbar.Theme = MetroFramework.MetroThemeStyle.Dark
        End If
        Timer1.Enabled = False
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If lstbxChannels.Items.Count = 1 Then
            toolstriplblCount.Text = "1 channel"
        Else
            toolstriplblCount.Text = lstbxChannels.Items.Count.ToString + " channels"
        End If
        Me.WindowState = FormWindowState.Maximized
        SplitContainer1.Panel1Collapsed = True
        downloadplaylist()
    End Sub

    Private Sub btnLibrary_Click(sender As Object, e As EventArgs) Handles btnLibrary.Click
        If SplitContainer1.Panel1Collapsed = True Then
            SplitContainer1.Panel1Collapsed = False
            SplitContainer1.BorderStyle = BorderStyle.FixedSingle
        Else
            SplitContainer1.Panel1Collapsed = True
            SplitContainer1.BorderStyle = BorderStyle.None
        End If
    End Sub

    Private Sub axvlcVideoPlayer_ClickEvent(sender As Object, e As EventArgs) Handles axvlcVideoPlayer.ClickEvent
        If flwlayoutMain.Visible = True Then
            flwlayoutMain.Visible = False
        Else
            flwlayoutMain.Visible = True
        End If
        panelHint.Hide()
    End Sub
    Private Sub downloadplaylist()
        Dim filepath As String = Application.StartupPath & "\Playlists\"
        Dim filename As String
        Directory.CreateDirectory(filepath)

        'Delete lists
        filename = filepath + "n.scable_playlist"
        If System.IO.File.Exists(filename) = True Then
            System.IO.File.Delete(filename)
        End If
        filename = filepath + "l.scable_playlist"
        If System.IO.File.Exists(filename) = True Then
            System.IO.File.Delete(filename)
        End If

        Try
            If My.Settings.settingsDeliveryType = "scable TV" Then
                'Load Live TV
                toolstriplblCount.Text = "Connecting to server..."
                filename = filepath + "n.scable_playlist"
                My.Computer.Network.DownloadFile("https://pastebin.com/raw/uqXQzxVj", filename)

                'Load Live TV links
                filename = filepath + "l.scable_playlist"
                My.Computer.Network.DownloadFile("https://pastebin.com/raw/iNdWJ43m", filename)
            End If

        Catch ex As Exception

        End Try

        Try
            lstbxLinks.Items.Clear()
            lstbxChannels.Items.Clear()
            file = New IO.StreamReader(Application.StartupPath & "\Playlists\n.scable_playlist")
            While file.Peek() > -1
                lstbxChannels.Items.Add(file.ReadLine)
            End While
            file.Close()

            file = New IO.StreamReader(Application.StartupPath & "\Playlists\l.scable_playlist")
            While file.Peek() > -1
                lstbxLinks.Items.Add(file.ReadLine)
            End While

            file.Close()
            file.Dispose()
            lstbxChannels.SelectedIndex = 0

            If lstbxChannels.Items.Count = 1 Then
                toolstriplblCount.Text = "1 channel"
            Else
                toolstriplblCount.Text = lstbxChannels.Items.Count.ToString + " channels"
            End If
        Catch ex As Exception

            If lstbxChannels.Items.Count = 1 Then
                toolstriplblCount.Text = "1 channel"
            Else
                toolstriplblCount.Text = lstbxChannels.Items.Count.ToString + " channels"
            End If

        End Try
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Dim totallength As Double = axvlcVideoPlayer.input.length
        Dim lengthplayed As Double = axvlcVideoPlayer.input.time
        Dim tl As TimeSpan = TimeSpan.FromMilliseconds(totallength)
        Dim lp As TimeSpan = TimeSpan.FromMilliseconds(lengthplayed)
        Try
            With trkbrSeekbar
                .Minimum = 0
                .Maximum = axvlcVideoPlayer.input.length
            End With
            trkbrSeekbar.Value = axvlcVideoPlayer.input.time
        Catch ex As Exception

        End Try
        Try
            'playstatus = Me.axvlcVideoPlayer.mediaDescription.title + " - " + Me.axvlcVideoPlayer.mediaDescription.nowPlaying
            If tl.Hours.ToString > 0 Then
                lblVideoTime.Text = lp.Hours.ToString & ":" & lp.Minutes.ToString & ":" & lp.Seconds.ToString & "/" & tl.Hours.ToString & ":" & tl.Minutes.ToString & ":" & tl.Seconds.ToString
            Else
                lblVideoTime.Text = lp.Minutes.ToString & ":" & lp.Seconds.ToString & "/" & tl.Minutes.ToString & ":" & tl.Seconds.ToString
            End If
        Catch ex As Exception
            lblVideoTime.Text = lp.Minutes.ToString & ":" & lp.Seconds.ToString & "/" & tl.Minutes.ToString & ":" & tl.Seconds.ToString + " - Nothing streaming right now!"
        End Try
    End Sub

    Private Sub trkbrSeekbar_Scroll(sender As Object, e As ScrollEventArgs) Handles trkbrSeekbar.Scroll
        axvlcVideoPlayer.input.time = trkbrSeekbar.Value
        axvlcVideoPlayer.playlist.play()
        If axvlcVideoPlayer.playlist.isPlaying = True Then
        Else
            trkbrSeekbar.Value = 0
        End If
        btnPlay.Text = "" 'play
    End Sub

    Private Sub lstbxChannels_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstbxChannels.SelectedIndexChanged
        lstbxLinks.SelectedIndex = lstbxChannels.SelectedIndex
    End Sub

    Private Sub btnPlaylistRefresh_Click(sender As Object, e As EventArgs) Handles btnPlaylistRefresh.Click
        downloadplaylist()
    End Sub

    Private Sub PlayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PlayToolStripMenuItem.Click
        If lstbxChannels.Items.Count <> 0 Then
            Me.axvlcVideoPlayer.playlist.stop()
            Me.axvlcVideoPlayer.playlist.items.clear()
            Me.axvlcVideoPlayer.playlist.add(lstbxLinks.SelectedItem)
            Me.axvlcVideoPlayer.playlist.play()
            Me.btnPlay.Text = ""
            axvlcVideoPlayer.Focus()
        End If
    End Sub

    Private Sub txtbxSearch_TextChanged(sender As Object, e As EventArgs) Handles txtbxSearch.TextChanged
        SearchListBox(txtbxSearch.Text)
    End Sub
    Private Sub SearchListBox(ByVal searchTerm As String)
        ' Loop items
        For Each lbItem As Object In lstbxChannels.Items
            ' Case-sensitive match
            If lbItem.ToString = searchTerm Then
                ' Match found: set as selected item and exit procedure
                lstbxChannels.SelectedItem = lbItem
                Return
            End If
        Next
    End Sub

    Private Sub btnPlay_Click(sender As Object, e As EventArgs) Handles btnPlay.Click
        If btnPlay.Text = "" Then 'play
            'pause
            btnPlay.Text = ""
            axvlcVideoPlayer.playlist.play()
        Else
            'play
            btnPlay.Text = ""
            axvlcVideoPlayer.playlist.pause()
        End If
    End Sub

    Private Sub ShowHideToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowHideToolStripMenuItem.Click
        If flwlayoutMain.Visible = True Then
            flwlayoutMain.Visible = False
        Else
            flwlayoutMain.Visible = True
        End If
        panelHint.Hide()
    End Sub

    Private Sub ShowHideLibraryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowHideLibraryToolStripMenuItem.Click
        If SplitContainer1.Panel1Collapsed = True Then
            SplitContainer1.Panel1Collapsed = False
        Else
            SplitContainer1.Panel1Collapsed = True
        End If
    End Sub

    Private Sub Form1_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        End
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        axvlcVideoPlayer.playlist.stop()
        axvlcVideoPlayer.playlist.items.clear()
        trkbrSeekbar.Value = 0
        'play
        btnPlay.Text = ""
    End Sub
End Class
