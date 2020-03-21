<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.flwlayoutMain = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnPlay = New System.Windows.Forms.Button()
        Me.btnStop = New System.Windows.Forms.Button()
        Me.btn10 = New System.Windows.Forms.Button()
        Me.btn30 = New System.Windows.Forms.Button()
        Me.trkbrSeekbar = New MetroFramework.Controls.MetroTrackBar()
        Me.lblVideoTime = New System.Windows.Forms.Label()
        Me.btnLibrary = New System.Windows.Forms.Button()
        Me.lblSeparator1 = New System.Windows.Forms.Label()
        Me.btnSubtitle = New System.Windows.Forms.Button()
        Me.btnGuide = New System.Windows.Forms.Button()
        Me.btnDVR = New System.Windows.Forms.Button()
        Me.btnInfo = New System.Windows.Forms.Button()
        Me.lblSeparator2 = New System.Windows.Forms.Label()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.btnFullscreen = New System.Windows.Forms.Button()
        Me.axvlcVideoPlayer = New AxAXVLC.AxVLCPlugin2()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.txtbxSearch = New System.Windows.Forms.TextBox()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnPlaylistRefresh = New System.Windows.Forms.Button()
        Me.lstbxLinks = New System.Windows.Forms.ListBox()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolstriplblCount = New System.Windows.Forms.ToolStripStatusLabel()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ControlsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ShowHideToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ShowHideLibraryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lstbxChannels = New System.Windows.Forms.ListBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.PlayToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblLibrary = New System.Windows.Forms.Label()
        Me.lblLibraryIcon = New System.Windows.Forms.Label()
        Me.panelHint = New System.Windows.Forms.Panel()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.lblHintIcon = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.flwlayoutMain.SuspendLayout()
        CType(Me.axvlcVideoPlayer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.panelHint.SuspendLayout()
        Me.SuspendLayout()
        '
        'flwlayoutMain
        '
        Me.flwlayoutMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwlayoutMain.Controls.Add(Me.btnPlay)
        Me.flwlayoutMain.Controls.Add(Me.btnStop)
        Me.flwlayoutMain.Controls.Add(Me.btn10)
        Me.flwlayoutMain.Controls.Add(Me.btn30)
        Me.flwlayoutMain.Controls.Add(Me.trkbrSeekbar)
        Me.flwlayoutMain.Controls.Add(Me.lblVideoTime)
        Me.flwlayoutMain.Controls.Add(Me.btnLibrary)
        Me.flwlayoutMain.Controls.Add(Me.lblSeparator1)
        Me.flwlayoutMain.Controls.Add(Me.btnSubtitle)
        Me.flwlayoutMain.Controls.Add(Me.btnGuide)
        Me.flwlayoutMain.Controls.Add(Me.btnDVR)
        Me.flwlayoutMain.Controls.Add(Me.btnInfo)
        Me.flwlayoutMain.Controls.Add(Me.lblSeparator2)
        Me.flwlayoutMain.Controls.Add(Me.btnSettings)
        Me.flwlayoutMain.Controls.Add(Me.btnFullscreen)
        Me.flwlayoutMain.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flwlayoutMain.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.flwlayoutMain.Location = New System.Drawing.Point(0, 579)
        Me.flwlayoutMain.Name = "flwlayoutMain"
        Me.flwlayoutMain.Size = New System.Drawing.Size(837, 45)
        Me.flwlayoutMain.TabIndex = 1
        Me.flwlayoutMain.WrapContents = False
        '
        'btnPlay
        '
        Me.btnPlay.FlatAppearance.BorderSize = 0
        Me.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPlay.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlay.Location = New System.Drawing.Point(3, 3)
        Me.btnPlay.Name = "btnPlay"
        Me.btnPlay.Size = New System.Drawing.Size(41, 37)
        Me.btnPlay.TabIndex = 1
        Me.btnPlay.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnPlay, "Play")
        Me.btnPlay.UseVisualStyleBackColor = True
        '
        'btnStop
        '
        Me.btnStop.FlatAppearance.BorderSize = 0
        Me.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStop.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStop.Location = New System.Drawing.Point(50, 3)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(41, 37)
        Me.btnStop.TabIndex = 2
        Me.btnStop.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnStop, "Stop")
        Me.btnStop.UseVisualStyleBackColor = True
        '
        'btn10
        '
        Me.btn10.FlatAppearance.BorderSize = 0
        Me.btn10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn10.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn10.Location = New System.Drawing.Point(97, 3)
        Me.btn10.Name = "btn10"
        Me.btn10.Size = New System.Drawing.Size(41, 37)
        Me.btn10.TabIndex = 11
        Me.btn10.Text = ""
        Me.ToolTip1.SetToolTip(Me.btn10, "Rewind by 10 seconds")
        Me.btn10.UseVisualStyleBackColor = True
        '
        'btn30
        '
        Me.btn30.FlatAppearance.BorderSize = 0
        Me.btn30.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn30.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn30.Location = New System.Drawing.Point(144, 3)
        Me.btn30.Name = "btn30"
        Me.btn30.Size = New System.Drawing.Size(41, 37)
        Me.btn30.TabIndex = 12
        Me.btn30.Text = ""
        Me.ToolTip1.SetToolTip(Me.btn30, "Fast-Forward by 30 seconds")
        Me.btn30.UseVisualStyleBackColor = True
        '
        'trkbrSeekbar
        '
        Me.trkbrSeekbar.BackColor = System.Drawing.Color.Transparent
        Me.trkbrSeekbar.Location = New System.Drawing.Point(191, 3)
        Me.trkbrSeekbar.Name = "trkbrSeekbar"
        Me.trkbrSeekbar.Size = New System.Drawing.Size(207, 37)
        Me.trkbrSeekbar.TabIndex = 3
        Me.trkbrSeekbar.Text = "MetroTrackBar1"
        Me.trkbrSeekbar.Theme = MetroFramework.MetroThemeStyle.Light
        Me.ToolTip1.SetToolTip(Me.trkbrSeekbar, "Seek")
        Me.trkbrSeekbar.UseCustomBackColor = True
        Me.trkbrSeekbar.Value = 0
        '
        'lblVideoTime
        '
        Me.lblVideoTime.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVideoTime.Location = New System.Drawing.Point(404, 0)
        Me.lblVideoTime.Name = "lblVideoTime"
        Me.lblVideoTime.Size = New System.Drawing.Size(74, 43)
        Me.lblVideoTime.TabIndex = 5
        Me.lblVideoTime.Text = "Label1"
        Me.lblVideoTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnLibrary
        '
        Me.btnLibrary.FlatAppearance.BorderSize = 0
        Me.btnLibrary.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLibrary.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLibrary.Location = New System.Drawing.Point(484, 3)
        Me.btnLibrary.Name = "btnLibrary"
        Me.btnLibrary.Size = New System.Drawing.Size(41, 37)
        Me.btnLibrary.TabIndex = 8
        Me.btnLibrary.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnLibrary, "Library")
        Me.btnLibrary.UseVisualStyleBackColor = True
        '
        'lblSeparator1
        '
        Me.lblSeparator1.AutoSize = True
        Me.lblSeparator1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblSeparator1.Location = New System.Drawing.Point(531, 0)
        Me.lblSeparator1.Name = "lblSeparator1"
        Me.lblSeparator1.Size = New System.Drawing.Size(14, 19)
        Me.lblSeparator1.TabIndex = 6
        Me.lblSeparator1.Text = " "
        '
        'btnSubtitle
        '
        Me.btnSubtitle.FlatAppearance.BorderSize = 0
        Me.btnSubtitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSubtitle.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSubtitle.Location = New System.Drawing.Point(551, 3)
        Me.btnSubtitle.Name = "btnSubtitle"
        Me.btnSubtitle.Size = New System.Drawing.Size(41, 37)
        Me.btnSubtitle.TabIndex = 6
        Me.btnSubtitle.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnSubtitle, "Subtitles")
        Me.btnSubtitle.UseVisualStyleBackColor = True
        '
        'btnGuide
        '
        Me.btnGuide.FlatAppearance.BorderSize = 0
        Me.btnGuide.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuide.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGuide.Location = New System.Drawing.Point(598, 3)
        Me.btnGuide.Name = "btnGuide"
        Me.btnGuide.Size = New System.Drawing.Size(41, 37)
        Me.btnGuide.TabIndex = 7
        Me.btnGuide.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnGuide, "Guide")
        Me.btnGuide.UseVisualStyleBackColor = True
        '
        'btnDVR
        '
        Me.btnDVR.FlatAppearance.BorderSize = 0
        Me.btnDVR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDVR.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDVR.Location = New System.Drawing.Point(645, 3)
        Me.btnDVR.Name = "btnDVR"
        Me.btnDVR.Size = New System.Drawing.Size(41, 37)
        Me.btnDVR.TabIndex = 9
        Me.btnDVR.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnDVR, "DVR")
        Me.btnDVR.UseVisualStyleBackColor = True
        '
        'btnInfo
        '
        Me.btnInfo.FlatAppearance.BorderSize = 0
        Me.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInfo.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInfo.Location = New System.Drawing.Point(692, 3)
        Me.btnInfo.Name = "btnInfo"
        Me.btnInfo.Size = New System.Drawing.Size(41, 37)
        Me.btnInfo.TabIndex = 10
        Me.btnInfo.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnInfo, "Information")
        Me.btnInfo.UseVisualStyleBackColor = True
        '
        'lblSeparator2
        '
        Me.lblSeparator2.AutoSize = True
        Me.lblSeparator2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblSeparator2.Location = New System.Drawing.Point(739, 0)
        Me.lblSeparator2.Name = "lblSeparator2"
        Me.lblSeparator2.Size = New System.Drawing.Size(14, 19)
        Me.lblSeparator2.TabIndex = 13
        Me.lblSeparator2.Text = " "
        '
        'btnSettings
        '
        Me.btnSettings.FlatAppearance.BorderSize = 0
        Me.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSettings.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettings.Location = New System.Drawing.Point(759, 3)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(41, 37)
        Me.btnSettings.TabIndex = 11
        Me.btnSettings.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnSettings, "Settings")
        Me.btnSettings.UseVisualStyleBackColor = True
        '
        'btnFullscreen
        '
        Me.btnFullscreen.FlatAppearance.BorderSize = 0
        Me.btnFullscreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFullscreen.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFullscreen.Location = New System.Drawing.Point(806, 3)
        Me.btnFullscreen.Name = "btnFullscreen"
        Me.btnFullscreen.Size = New System.Drawing.Size(41, 37)
        Me.btnFullscreen.TabIndex = 12
        Me.btnFullscreen.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnFullscreen, "Fullscreen")
        Me.btnFullscreen.UseVisualStyleBackColor = True
        '
        'axvlcVideoPlayer
        '
        Me.axvlcVideoPlayer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.axvlcVideoPlayer.Enabled = True
        Me.axvlcVideoPlayer.Location = New System.Drawing.Point(0, 0)
        Me.axvlcVideoPlayer.Name = "axvlcVideoPlayer"
        Me.axvlcVideoPlayer.OcxState = CType(resources.GetObject("axvlcVideoPlayer.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axvlcVideoPlayer.Size = New System.Drawing.Size(837, 579)
        Me.axvlcVideoPlayer.TabIndex = 0
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtbxSearch)
        Me.SplitContainer1.Panel1.Controls.Add(Me.FlowLayoutPanel1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lstbxLinks)
        Me.SplitContainer1.Panel1.Controls.Add(Me.StatusStrip1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.MenuStrip1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lstbxChannels)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lblLibrary)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lblLibraryIcon)
        Me.SplitContainer1.Panel1MinSize = 260
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.panelHint)
        Me.SplitContainer1.Panel2.Controls.Add(Me.axvlcVideoPlayer)
        Me.SplitContainer1.Panel2.Controls.Add(Me.flwlayoutMain)
        Me.SplitContainer1.Panel2MinSize = 0
        Me.SplitContainer1.Size = New System.Drawing.Size(1098, 624)
        Me.SplitContainer1.SplitterDistance = 260
        Me.SplitContainer1.SplitterWidth = 1
        Me.SplitContainer1.TabIndex = 2
        '
        'txtbxSearch
        '
        Me.txtbxSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtbxSearch.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbxSearch.Location = New System.Drawing.Point(8, 64)
        Me.txtbxSearch.Name = "txtbxSearch"
        Me.txtbxSearch.Size = New System.Drawing.Size(240, 27)
        Me.txtbxSearch.TabIndex = 6
        Me.ToolTip1.SetToolTip(Me.txtbxSearch, "Search...")
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.btnPlaylistRefresh)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(0, 568)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(260, 34)
        Me.FlowLayoutPanel1.TabIndex = 5
        '
        'btnPlaylistRefresh
        '
        Me.btnPlaylistRefresh.FlatAppearance.BorderSize = 0
        Me.btnPlaylistRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPlaylistRefresh.Font = New System.Drawing.Font("Segoe MDL2 Assets", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlaylistRefresh.Location = New System.Drawing.Point(3, 3)
        Me.btnPlaylistRefresh.Name = "btnPlaylistRefresh"
        Me.btnPlaylistRefresh.Size = New System.Drawing.Size(37, 29)
        Me.btnPlaylistRefresh.TabIndex = 13
        Me.btnPlaylistRefresh.Text = ""
        Me.ToolTip1.SetToolTip(Me.btnPlaylistRefresh, "Refresh playlist")
        Me.btnPlaylistRefresh.UseVisualStyleBackColor = True
        '
        'lstbxLinks
        '
        Me.lstbxLinks.FormattingEnabled = True
        Me.lstbxLinks.ItemHeight = 15
        Me.lstbxLinks.Location = New System.Drawing.Point(16, 288)
        Me.lstbxLinks.Name = "lstbxLinks"
        Me.lstbxLinks.Size = New System.Drawing.Size(120, 94)
        Me.lstbxLinks.TabIndex = 4
        Me.lstbxLinks.Visible = False
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.White
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolstriplblCount})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 602)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(260, 22)
        Me.StatusStrip1.Stretch = False
        Me.StatusStrip1.TabIndex = 3
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'toolstriplblCount
        '
        Me.toolstriplblCount.Name = "toolstriplblCount"
        Me.toolstriplblCount.Size = New System.Drawing.Size(63, 17)
        Me.toolstriplblCount.Text = "0 channels"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ControlsToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(260, 24)
        Me.MenuStrip1.TabIndex = 7
        Me.MenuStrip1.Text = "MenuStrip1"
        Me.MenuStrip1.Visible = False
        '
        'ControlsToolStripMenuItem
        '
        Me.ControlsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ShowHideToolStripMenuItem, Me.ShowHideLibraryToolStripMenuItem})
        Me.ControlsToolStripMenuItem.Name = "ControlsToolStripMenuItem"
        Me.ControlsToolStripMenuItem.Size = New System.Drawing.Size(64, 20)
        Me.ControlsToolStripMenuItem.Text = "Controls"
        '
        'ShowHideToolStripMenuItem
        '
        Me.ShowHideToolStripMenuItem.Name = "ShowHideToolStripMenuItem"
        Me.ShowHideToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.ShowHideToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.ShowHideToolStripMenuItem.Text = "Show/Hide"
        '
        'ShowHideLibraryToolStripMenuItem
        '
        Me.ShowHideLibraryToolStripMenuItem.Name = "ShowHideLibraryToolStripMenuItem"
        Me.ShowHideLibraryToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.L), System.Windows.Forms.Keys)
        Me.ShowHideLibraryToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.ShowHideLibraryToolStripMenuItem.Text = "Show/ Hide Library"
        '
        'lstbxChannels
        '
        Me.lstbxChannels.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstbxChannels.BackColor = System.Drawing.Color.White
        Me.lstbxChannels.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstbxChannels.ContextMenuStrip = Me.ContextMenuStrip1
        Me.lstbxChannels.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstbxChannels.ForeColor = System.Drawing.Color.Black
        Me.lstbxChannels.FormattingEnabled = True
        Me.lstbxChannels.ItemHeight = 20
        Me.lstbxChannels.Location = New System.Drawing.Point(8, 96)
        Me.lstbxChannels.Name = "lstbxChannels"
        Me.lstbxChannels.Size = New System.Drawing.Size(240, 440)
        Me.lstbxChannels.TabIndex = 2
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PlayToolStripMenuItem, Me.SettingsToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(117, 48)
        '
        'PlayToolStripMenuItem
        '
        Me.PlayToolStripMenuItem.Name = "PlayToolStripMenuItem"
        Me.PlayToolStripMenuItem.Size = New System.Drawing.Size(116, 22)
        Me.PlayToolStripMenuItem.Text = "Play"
        '
        'SettingsToolStripMenuItem
        '
        Me.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        Me.SettingsToolStripMenuItem.Size = New System.Drawing.Size(116, 22)
        Me.SettingsToolStripMenuItem.Text = "Settings"
        '
        'lblLibrary
        '
        Me.lblLibrary.AutoSize = True
        Me.lblLibrary.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLibrary.Location = New System.Drawing.Point(40, 24)
        Me.lblLibrary.Name = "lblLibrary"
        Me.lblLibrary.Size = New System.Drawing.Size(75, 30)
        Me.lblLibrary.TabIndex = 1
        Me.lblLibrary.Text = "Library"
        '
        'lblLibraryIcon
        '
        Me.lblLibraryIcon.AutoSize = True
        Me.lblLibraryIcon.Font = New System.Drawing.Font("Segoe MDL2 Assets", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLibraryIcon.Location = New System.Drawing.Point(8, 29)
        Me.lblLibraryIcon.Name = "lblLibraryIcon"
        Me.lblLibraryIcon.Size = New System.Drawing.Size(34, 24)
        Me.lblLibraryIcon.TabIndex = 0
        Me.lblLibraryIcon.Text = ""
        '
        'panelHint
        '
        Me.panelHint.Controls.Add(Me.lblHint)
        Me.panelHint.Controls.Add(Me.lblHintIcon)
        Me.panelHint.Location = New System.Drawing.Point(16, 16)
        Me.panelHint.Name = "panelHint"
        Me.panelHint.Size = New System.Drawing.Size(368, 16)
        Me.panelHint.TabIndex = 4
        '
        'lblHint
        '
        Me.lblHint.AutoSize = True
        Me.lblHint.Location = New System.Drawing.Point(16, 0)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New System.Drawing.Size(347, 15)
        Me.lblHint.TabIndex = 2
        Me.lblHint.Text = "Hint: Click anywhere around here to hide/show the play controls"
        '
        'lblHintIcon
        '
        Me.lblHintIcon.AutoSize = True
        Me.lblHintIcon.Font = New System.Drawing.Font("Segoe MDL2 Assets", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHintIcon.Location = New System.Drawing.Point(2, 2)
        Me.lblHintIcon.Name = "lblHintIcon"
        Me.lblHintIcon.Size = New System.Drawing.Size(17, 12)
        Me.lblHintIcon.TabIndex = 3
        Me.lblHintIcon.Text = ""
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1
        '
        'Timer2
        '
        Me.Timer2.Enabled = True
        Me.Timer2.Interval = 1
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1098, 624)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Black
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MinimumSize = New System.Drawing.Size(800, 500)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "scable TV"
        Me.flwlayoutMain.ResumeLayout(False)
        Me.flwlayoutMain.PerformLayout()
        CType(Me.axvlcVideoPlayer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.panelHint.ResumeLayout(False)
        Me.panelHint.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents flwlayoutMain As FlowLayoutPanel
    Friend WithEvents axvlcVideoPlayer As AxAXVLC.AxVLCPlugin2
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents btnPlay As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents btnSubtitle As Button
    Friend WithEvents btnGuide As Button
    Friend WithEvents lblSeparator1 As Label
    Friend WithEvents btnLibrary As Button
    Friend WithEvents btnDVR As Button
    Friend WithEvents lblLibrary As Label
    Friend WithEvents lblLibraryIcon As Label
    Friend WithEvents lstbxChannels As ListBox
    Friend WithEvents btnInfo As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents btnFullscreen As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents Timer1 As Timer
    Friend WithEvents toolstriplblCount As ToolStripStatusLabel
    Friend WithEvents lblHint As Label
    Friend WithEvents lblHintIcon As Label
    Friend WithEvents panelHint As Panel
    Friend WithEvents lstbxLinks As ListBox
    Friend WithEvents trkbrSeekbar As MetroFramework.Controls.MetroTrackBar
    Friend WithEvents Timer2 As Timer
    Friend WithEvents lblVideoTime As Label
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnPlaylistRefresh As Button
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents PlayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtbxSearch As TextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ShowHideToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ShowHideLibraryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblSeparator2 As Label
    Friend WithEvents btn10 As Button
    Friend WithEvents btn30 As Button
End Class
