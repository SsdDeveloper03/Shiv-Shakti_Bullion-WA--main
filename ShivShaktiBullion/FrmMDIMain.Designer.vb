<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMDIMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MastersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ItemToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UserMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LedgerMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BusinessProfileMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EntryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesEntryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchaseOrderEntryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MappingEntryToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.FavouriteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IteamMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LedgerMasterToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchaseReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UtilityToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChangePasswordToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UserRightsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataBackUpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        Me.cmbFinYr = New System.Windows.Forms.ComboBox()
        Me.cmbCName = New System.Windows.Forms.ComboBox()
        Me.cmbLanguage = New System.Windows.Forms.ComboBox()
        Me.pnlHome = New System.Windows.Forms.Panel()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HomeToolStripMenuItem, Me.MastersToolStripMenuItem, Me.EntryToolStripMenuItem, Me.FavouriteToolStripMenuItem, Me.ViewToolStripMenuItem, Me.ReportsToolStripMenuItem, Me.UtilityToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 25)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'HomeToolStripMenuItem
        '
        Me.HomeToolStripMenuItem.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.HomeToolStripMenuItem.Name = "HomeToolStripMenuItem"
        Me.HomeToolStripMenuItem.Size = New System.Drawing.Size(54, 21)
        Me.HomeToolStripMenuItem.Text = "HOME"
        '
        'MastersToolStripMenuItem
        '
        Me.MastersToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ItemToolStripMenuItem, Me.UserMasterToolStripMenuItem, Me.LedgerMasterToolStripMenuItem, Me.BusinessProfileMasterToolStripMenuItem})
        Me.MastersToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MastersToolStripMenuItem.Name = "MastersToolStripMenuItem"
        Me.MastersToolStripMenuItem.Size = New System.Drawing.Size(61, 21)
        Me.MastersToolStripMenuItem.Text = "Master"
        '
        'ItemToolStripMenuItem
        '
        Me.ItemToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemToolStripMenuItem.Name = "ItemToolStripMenuItem"
        Me.ItemToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.ItemToolStripMenuItem.Text = "Item"
        '
        'UserMasterToolStripMenuItem
        '
        Me.UserMasterToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UserMasterToolStripMenuItem.Name = "UserMasterToolStripMenuItem"
        Me.UserMasterToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.UserMasterToolStripMenuItem.Text = "Users"
        Me.UserMasterToolStripMenuItem.Visible = False
        '
        'LedgerMasterToolStripMenuItem
        '
        Me.LedgerMasterToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LedgerMasterToolStripMenuItem.Name = "LedgerMasterToolStripMenuItem"
        Me.LedgerMasterToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.LedgerMasterToolStripMenuItem.Text = "Ledger"
        '
        'BusinessProfileMasterToolStripMenuItem
        '
        Me.BusinessProfileMasterToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BusinessProfileMasterToolStripMenuItem.Name = "BusinessProfileMasterToolStripMenuItem"
        Me.BusinessProfileMasterToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.BusinessProfileMasterToolStripMenuItem.Text = "Business Profile"
        Me.BusinessProfileMasterToolStripMenuItem.Visible = False
        '
        'EntryToolStripMenuItem
        '
        Me.EntryToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalesEntryToolStripMenuItem, Me.PurchaseOrderEntryToolStripMenuItem, Me.MappingEntryToolStripMenuItem1})
        Me.EntryToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EntryToolStripMenuItem.Name = "EntryToolStripMenuItem"
        Me.EntryToolStripMenuItem.Size = New System.Drawing.Size(50, 21)
        Me.EntryToolStripMenuItem.Text = "Entry"
        '
        'SalesEntryToolStripMenuItem
        '
        Me.SalesEntryToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SalesEntryToolStripMenuItem.Name = "SalesEntryToolStripMenuItem"
        Me.SalesEntryToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.SalesEntryToolStripMenuItem.Text = "Sales Invoice"
        '
        'PurchaseOrderEntryToolStripMenuItem
        '
        Me.PurchaseOrderEntryToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PurchaseOrderEntryToolStripMenuItem.Name = "PurchaseOrderEntryToolStripMenuItem"
        Me.PurchaseOrderEntryToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.PurchaseOrderEntryToolStripMenuItem.Text = "Purchase Invoice"
        '
        'MappingEntryToolStripMenuItem1
        '
        Me.MappingEntryToolStripMenuItem1.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MappingEntryToolStripMenuItem1.Name = "MappingEntryToolStripMenuItem1"
        Me.MappingEntryToolStripMenuItem1.Size = New System.Drawing.Size(180, 22)
        Me.MappingEntryToolStripMenuItem1.Text = "Mapping "
        '
        'FavouriteToolStripMenuItem
        '
        Me.FavouriteToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalesToolStripMenuItem, Me.PurchesToolStripMenuItem, Me.IteamMasterToolStripMenuItem, Me.LedgerMasterToolStripMenuItem1})
        Me.FavouriteToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FavouriteToolStripMenuItem.Name = "FavouriteToolStripMenuItem"
        Me.FavouriteToolStripMenuItem.Size = New System.Drawing.Size(73, 21)
        Me.FavouriteToolStripMenuItem.Text = "Favourite"
        '
        'SalesToolStripMenuItem
        '
        Me.SalesToolStripMenuItem.Name = "SalesToolStripMenuItem"
        Me.SalesToolStripMenuItem.Size = New System.Drawing.Size(120, 22)
        Me.SalesToolStripMenuItem.Text = "Sales"
        '
        'PurchesToolStripMenuItem
        '
        Me.PurchesToolStripMenuItem.Name = "PurchesToolStripMenuItem"
        Me.PurchesToolStripMenuItem.Size = New System.Drawing.Size(120, 22)
        Me.PurchesToolStripMenuItem.Text = "Purches"
        '
        'IteamMasterToolStripMenuItem
        '
        Me.IteamMasterToolStripMenuItem.Name = "IteamMasterToolStripMenuItem"
        Me.IteamMasterToolStripMenuItem.Size = New System.Drawing.Size(120, 22)
        Me.IteamMasterToolStripMenuItem.Text = "Item"
        '
        'LedgerMasterToolStripMenuItem1
        '
        Me.LedgerMasterToolStripMenuItem1.Name = "LedgerMasterToolStripMenuItem1"
        Me.LedgerMasterToolStripMenuItem1.Size = New System.Drawing.Size(120, 22)
        Me.LedgerMasterToolStripMenuItem1.Text = "Ledger"
        '
        'ViewToolStripMenuItem
        '
        Me.ViewToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LToolStripMenuItem, Me.SalesReportToolStripMenuItem, Me.PurchaseReportToolStripMenuItem})
        Me.ViewToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ViewToolStripMenuItem.Name = "ViewToolStripMenuItem"
        Me.ViewToolStripMenuItem.Size = New System.Drawing.Size(48, 21)
        Me.ViewToolStripMenuItem.Text = "View"
        '
        'LToolStripMenuItem
        '
        Me.LToolStripMenuItem.Name = "LToolStripMenuItem"
        Me.LToolStripMenuItem.Size = New System.Drawing.Size(184, 22)
        Me.LToolStripMenuItem.Text = "LR / Challan Report"
        '
        'SalesReportToolStripMenuItem
        '
        Me.SalesReportToolStripMenuItem.Name = "SalesReportToolStripMenuItem"
        Me.SalesReportToolStripMenuItem.Size = New System.Drawing.Size(184, 22)
        Me.SalesReportToolStripMenuItem.Text = "Sales Report"
        '
        'PurchaseReportToolStripMenuItem
        '
        Me.PurchaseReportToolStripMenuItem.Name = "PurchaseReportToolStripMenuItem"
        Me.PurchaseReportToolStripMenuItem.Size = New System.Drawing.Size(184, 22)
        Me.PurchaseReportToolStripMenuItem.Text = "Purchase Report"
        '
        'ReportsToolStripMenuItem
        '
        Me.ReportsToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem"
        Me.ReportsToolStripMenuItem.Size = New System.Drawing.Size(64, 21)
        Me.ReportsToolStripMenuItem.Text = "Reports"
        '
        'UtilityToolStripMenuItem
        '
        Me.UtilityToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChangePasswordToolStripMenuItem, Me.UserRightsToolStripMenuItem, Me.DataBackUpToolStripMenuItem, Me.SettingsToolStripMenuItem})
        Me.UtilityToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UtilityToolStripMenuItem.Name = "UtilityToolStripMenuItem"
        Me.UtilityToolStripMenuItem.Size = New System.Drawing.Size(54, 21)
        Me.UtilityToolStripMenuItem.Text = "Utility"
        '
        'ChangePasswordToolStripMenuItem
        '
        Me.ChangePasswordToolStripMenuItem.Name = "ChangePasswordToolStripMenuItem"
        Me.ChangePasswordToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.ChangePasswordToolStripMenuItem.Text = "Change Password"
        '
        'UserRightsToolStripMenuItem
        '
        Me.UserRightsToolStripMenuItem.Name = "UserRightsToolStripMenuItem"
        Me.UserRightsToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.UserRightsToolStripMenuItem.Text = "User Rights"
        '
        'DataBackUpToolStripMenuItem
        '
        Me.DataBackUpToolStripMenuItem.Name = "DataBackUpToolStripMenuItem"
        Me.DataBackUpToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.DataBackUpToolStripMenuItem.Text = "Data BackUp"
        '
        'SettingsToolStripMenuItem
        '
        Me.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        Me.SettingsToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.SettingsToolStripMenuItem.Text = "Settings"
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders
        Me.XtraTabbedMdiManager1.MdiParent = Me
        '
        'cmbFinYr
        '
        Me.cmbFinYr.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbFinYr.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cmbFinYr.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbFinYr.FormattingEnabled = True
        Me.cmbFinYr.Location = New System.Drawing.Point(632, 2)
        Me.cmbFinYr.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbFinYr.Name = "cmbFinYr"
        Me.cmbFinYr.Size = New System.Drawing.Size(90, 21)
        Me.cmbFinYr.TabIndex = 3
        Me.cmbFinYr.TabStop = False
        '
        'cmbCName
        '
        Me.cmbCName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbCName.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cmbCName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCName.FormattingEnabled = True
        Me.cmbCName.Location = New System.Drawing.Point(460, 2)
        Me.cmbCName.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbCName.Name = "cmbCName"
        Me.cmbCName.Size = New System.Drawing.Size(168, 21)
        Me.cmbCName.TabIndex = 2
        Me.cmbCName.TabStop = False
        '
        'cmbLanguage
        '
        Me.cmbLanguage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbLanguage.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cmbLanguage.FormattingEnabled = True
        Me.cmbLanguage.Items.AddRange(New Object() {"ENGLISH", "GUJARATI", "HINDI"})
        Me.cmbLanguage.Location = New System.Drawing.Point(725, 2)
        Me.cmbLanguage.Name = "cmbLanguage"
        Me.cmbLanguage.Size = New System.Drawing.Size(72, 21)
        Me.cmbLanguage.TabIndex = 4
        Me.cmbLanguage.TabStop = False
        Me.cmbLanguage.Visible = False
        '
        'pnlHome
        '
        Me.pnlHome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHome.BackgroundImage = Global.ShivShaktiBullion.My.Resources.Resources._20251222_112813_0000
        Me.pnlHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlHome.Location = New System.Drawing.Point(0, 27)
        Me.pnlHome.Name = "pnlHome"
        Me.pnlHome.Size = New System.Drawing.Size(797, 422)
        Me.pnlHome.TabIndex = 1
        '
        'FrmMDIMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmbLanguage)
        Me.Controls.Add(Me.cmbFinYr)
        Me.Controls.Add(Me.cmbCName)
        Me.Controls.Add(Me.pnlHome)
        Me.Controls.Add(Me.MenuStrip1)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "FrmMDIMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "IDEW"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents HomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents pnlHome As Panel
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents MastersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UserMasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ItemToolStripMenuItem As ToolStripMenuItem



    Friend WithEvents LedgerMasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EntryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesEntryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchaseOrderEntryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BusinessProfileMasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MappingEntryToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents cmbFinYr As ComboBox
    Friend WithEvents cmbCName As ComboBox
    Friend WithEvents FavouriteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IteamMasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LedgerMasterToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents cmbLanguage As ComboBox
    Friend WithEvents ViewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UtilityToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangePasswordToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UserRightsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataBackUpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchaseReportToolStripMenuItem As ToolStripMenuItem
End Class