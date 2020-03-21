Public Class frmSettings
    Private Sub frmSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reloadsettings()
    End Sub
    Private Sub reloadsettings()
        cmbxTheme.Text = My.Settings.settingsTheme
        cmbxContenttype.Text = My.Settings.settingsDeliveryType
        cmbxCrop.Text = My.Settings.settingsCrop
        cmbxRatio.Text = My.Settings.settingsAspectRatio
        cmbxRecordQuality.Text = My.Settings.settingsRecordQuality
        cmbxUpdate.Text = My.Settings.settingsUpdateCheck
        chkbxPrivacy.Checked = My.Settings.settingsCollectPrivacy
    End Sub
    Private Sub applysettings()
        Form1.Timer1.Enabled = True
        Me.Timer1.Enabled = True
    End Sub

    Private Sub cmbxTheme_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxTheme.SelectedIndexChanged
        My.Settings.settingsTheme = cmbxTheme.Text
        My.Settings.Save()
        applysettings()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If My.Settings.settingsTheme = "Light" Then
            Me.BackColor = Color.White
            Me.ForeColor = Color.FromArgb(20, 20, 20)
            cmbxTheme.BackColor = Color.White
            cmbxTheme.ForeColor = Color.FromArgb(20, 20, 20)
            cmbxContenttype.BackColor = Color.White
            cmbxContenttype.ForeColor = Color.FromArgb(20, 20, 20)
            cmbxCrop.BackColor = Color.White
            cmbxCrop.ForeColor = Color.FromArgb(20, 20, 20)
            cmbxRatio.BackColor = Color.White
            cmbxRatio.ForeColor = Color.FromArgb(20, 20, 20)
            cmbxRecordQuality.BackColor = Color.White
            cmbxRecordQuality.ForeColor = Color.FromArgb(20, 20, 20)
            cmbxUpdate.BackColor = Color.White
            cmbxUpdate.ForeColor = Color.FromArgb(20, 20, 20)
        ElseIf My.Settings.settingsTheme = "Dark" Then
            Me.BackColor = Color.FromArgb(20, 20, 20)
            Me.ForeColor = Color.White
            cmbxTheme.BackColor = Color.FromArgb(20, 20, 20)
            cmbxTheme.ForeColor = Color.White
            cmbxContenttype.BackColor = Color.FromArgb(20, 20, 20)
            cmbxContenttype.ForeColor = Color.White
            cmbxCrop.BackColor = Color.FromArgb(20, 20, 20)
            cmbxCrop.ForeColor = Color.White
            cmbxRatio.BackColor = Color.FromArgb(20, 20, 20)
            cmbxRatio.ForeColor = Color.White
            cmbxRecordQuality.BackColor = Color.FromArgb(20, 20, 20)
            cmbxRecordQuality.ForeColor = Color.White
            cmbxUpdate.BackColor = Color.FromArgb(20, 20, 20)
            cmbxUpdate.ForeColor = Color.White
        End If
        Timer1.Enabled = False
    End Sub

    Private Sub cmbxContenttype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxContenttype.SelectedIndexChanged
        My.Settings.settingsDeliveryType = cmbxContenttype.Text
        My.Settings.Save()
    End Sub

    Private Sub cmbxRatio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxRatio.SelectedIndexChanged
        My.Settings.settingsAspectRatio = cmbxRatio.Text
        My.Settings.Save()
    End Sub

    Private Sub cmbxCrop_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxCrop.SelectedIndexChanged
        My.Settings.settingsCrop = cmbxCrop.Text
        My.Settings.Save()
    End Sub

    Private Sub cmbxRecordQuality_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxRecordQuality.SelectedIndexChanged
        My.Settings.settingsRecordQuality = cmbxRecordQuality.Text
        My.Settings.Save()
    End Sub

    Private Sub cmbxUpdate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxUpdate.SelectedIndexChanged
        My.Settings.settingsUpdateCheck = cmbxUpdate.Text
        My.Settings.Save()
    End Sub

    Private Sub chkbxPrivacy_CheckedChanged(sender As Object, e As EventArgs) Handles chkbxPrivacy.CheckedChanged
        My.Settings.settingsCollectPrivacy = chkbxPrivacy.Checked
        My.Settings.Save()
    End Sub

    Private Sub frmSettings_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) / 2, (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) / 2)
        Me.Hide()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class