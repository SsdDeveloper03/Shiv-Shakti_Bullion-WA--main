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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMDIMain))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MastersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ItemToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UserMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LedgerMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BusinessProfileMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EntryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchaseOrderEntryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesOrderToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MappingEntryToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchaseDeliveryChallanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchaseReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesDeliveryChallanReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchesToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.StockTransactionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FavouriteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurchesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IteamMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LedgerMasterToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UtilityToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChangePasswordToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UserRightsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataBackUpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MappingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MappingEntryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MappingDetailToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        Me.cmbFinYr = New System.Windows.Forms.ComboBox()
        Me.cmbCName = New System.Windows.Forms.ComboBox()
        Me.cmbLanguage = New System.Windows.Forms.ComboBox()
        Me.pnlHome = New System.Windows.Forms.Panel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.Silver
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HomeToolStripMenuItem, Me.MastersToolStripMenuItem, Me.EntryToolStripMenuItem, Me.ViewToolStripMenuItem, Me.FavouriteToolStripMenuItem, Me.ReportsToolStripMenuItem, Me.UtilityToolStripMenuItem, Me.MappingToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(8, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1133, 31)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'HomeToolStripMenuItem
        '
        Me.HomeToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.HomeToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HomeToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.HomeToolStripMenuItem.Name = "HomeToolStripMenuItem"
        Me.HomeToolStripMenuItem.Size = New System.Drawing.Size(73, 27)
        Me.HomeToolStripMenuItem.Text = "HOME"
        '
        'MastersToolStripMenuItem
        '
        Me.MastersToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ItemToolStripMenuItem, Me.UserMasterToolStripMenuItem, Me.LedgerMasterToolStripMenuItem, Me.BusinessProfileMasterToolStripMenuItem})
        Me.MastersToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MastersToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.MastersToolStripMenuItem.Name = "MastersToolStripMenuItem"
        Me.MastersToolStripMenuItem.Size = New System.Drawing.Size(80, 27)
        Me.MastersToolStripMenuItem.Text = "Master"
        '
        'ItemToolStripMenuItem
        '
        Me.ItemToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemToolStripMenuItem.Name = "ItemToolStripMenuItem"
        Me.ItemToolStripMenuItem.Size = New System.Drawing.Size(216, 28)
        Me.ItemToolStripMenuItem.Text = "Item Master"
        '
        'UserMasterToolStripMenuItem
        '
        Me.UserMasterToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UserMasterToolStripMenuItem.Name = "UserMasterToolStripMenuItem"
        Me.UserMasterToolStripMenuItem.Size = New System.Drawing.Size(216, 28)
        Me.UserMasterToolStripMenuItem.Text = "Users"
        Me.UserMasterToolStripMenuItem.Visible = False
        '
        'LedgerMasterToolStripMenuItem
        '
        Me.LedgerMasterToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LedgerMasterToolStripMenuItem.Name = "LedgerMasterToolStripMenuItem"
        Me.LedgerMasterToolStripMenuItem.Size = New System.Drawing.Size(216, 28)
        Me.LedgerMasterToolStripMenuItem.Text = "Ledger Master"
        '
        'BusinessProfileMasterToolStripMenuItem
        '
        Me.BusinessProfileMasterToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BusinessProfileMasterToolStripMenuItem.Name = "BusinessProfileMasterToolStripMenuItem"
        Me.BusinessProfileMasterToolStripMenuItem.Size = New System.Drawing.Size(216, 28)
        Me.BusinessProfileMasterToolStripMenuItem.Text = "Business Profile"
        Me.BusinessProfileMasterToolStripMenuItem.Visible = False
        '
        'EntryToolStripMenuItem
        '
        Me.EntryToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PurchaseOrderEntryToolStripMenuItem, Me.SalesOrderToolStripMenuItem, Me.SalesInvoiceToolStripMenuItem, Me.MappingEntryToolStripMenuItem1, Me.PurchaseDeliveryChallanToolStripMenuItem})
        Me.EntryToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EntryToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.EntryToolStripMenuItem.Name = "EntryToolStripMenuItem"
        Me.EntryToolStripMenuItem.Size = New System.Drawing.Size(64, 27)
        Me.EntryToolStripMenuItem.Text = "Entry"
        '
        'PurchaseOrderEntryToolStripMenuItem
        '
        Me.PurchaseOrderEntryToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PurchaseOrderEntryToolStripMenuItem.Name = "PurchaseOrderEntryToolStripMenuItem"
        Me.PurchaseOrderEntryToolStripMenuItem.Size = New System.Drawing.Size(295, 28)
        Me.PurchaseOrderEntryToolStripMenuItem.Text = "Purchase Order"
        '
        'SalesOrderToolStripMenuItem
        '
        Me.SalesOrderToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SalesOrderToolStripMenuItem.Name = "SalesOrderToolStripMenuItem"
        Me.SalesOrderToolStripMenuItem.Size = New System.Drawing.Size(295, 28)
        Me.SalesOrderToolStripMenuItem.Text = "Sales Order"
        '
        'SalesInvoiceToolStripMenuItem
        '
        Me.SalesInvoiceToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SalesInvoiceToolStripMenuItem.Name = "SalesInvoiceToolStripMenuItem"
        Me.SalesInvoiceToolStripMenuItem.Size = New System.Drawing.Size(295, 28)
        Me.SalesInvoiceToolStripMenuItem.Text = "Sales Delivery Challan"
        '
        'MappingEntryToolStripMenuItem1
        '
        Me.MappingEntryToolStripMenuItem1.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MappingEntryToolStripMenuItem1.Name = "MappingEntryToolStripMenuItem1"
        Me.MappingEntryToolStripMenuItem1.Size = New System.Drawing.Size(295, 28)
        Me.MappingEntryToolStripMenuItem1.Text = "Mapping "
        Me.MappingEntryToolStripMenuItem1.Visible = False
        '
        'PurchaseDeliveryChallanToolStripMenuItem
        '
        Me.PurchaseDeliveryChallanToolStripMenuItem.Name = "PurchaseDeliveryChallanToolStripMenuItem"
        Me.PurchaseDeliveryChallanToolStripMenuItem.Size = New System.Drawing.Size(295, 28)
        Me.PurchaseDeliveryChallanToolStripMenuItem.Text = "Purchase Delivery Challan "
        '
        'ViewToolStripMenuItem
        '
        Me.ViewToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalesReportToolStripMenuItem, Me.PurchaseReportToolStripMenuItem, Me.SalesDeliveryChallanReportToolStripMenuItem, Me.PurchesToolStripMenuItem1, Me.StockTransactionToolStripMenuItem})
        Me.ViewToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ViewToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.ViewToolStripMenuItem.Name = "ViewToolStripMenuItem"
        Me.ViewToolStripMenuItem.Size = New System.Drawing.Size(62, 27)
        Me.ViewToolStripMenuItem.Text = "View"
        '
        'SalesReportToolStripMenuItem
        '
        Me.SalesReportToolStripMenuItem.Name = "SalesReportToolStripMenuItem"
        Me.SalesReportToolStripMenuItem.Size = New System.Drawing.Size(341, 28)
        Me.SalesReportToolStripMenuItem.Text = "Sales Report"
        '
        'PurchaseReportToolStripMenuItem
        '
        Me.PurchaseReportToolStripMenuItem.Name = "PurchaseReportToolStripMenuItem"
        Me.PurchaseReportToolStripMenuItem.Size = New System.Drawing.Size(341, 28)
        Me.PurchaseReportToolStripMenuItem.Text = "Purchase Report"
        '
        'SalesDeliveryChallanReportToolStripMenuItem
        '
        Me.SalesDeliveryChallanReportToolStripMenuItem.Name = "SalesDeliveryChallanReportToolStripMenuItem"
        Me.SalesDeliveryChallanReportToolStripMenuItem.Size = New System.Drawing.Size(341, 28)
        Me.SalesDeliveryChallanReportToolStripMenuItem.Text = "Sales Delivery Challan Report"
        '
        'PurchesToolStripMenuItem1
        '
        Me.PurchesToolStripMenuItem1.Name = "PurchesToolStripMenuItem1"
        Me.PurchesToolStripMenuItem1.Size = New System.Drawing.Size(341, 28)
        Me.PurchesToolStripMenuItem1.Text = "Purches Delivery Challan Report"
        '
        'StockTransactionToolStripMenuItem
        '
        Me.StockTransactionToolStripMenuItem.Name = "StockTransactionToolStripMenuItem"
        Me.StockTransactionToolStripMenuItem.Size = New System.Drawing.Size(341, 28)
        Me.StockTransactionToolStripMenuItem.Text = "Stock Transaction"
        '
        'FavouriteToolStripMenuItem
        '
        Me.FavouriteToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalesToolStripMenuItem, Me.PurchesToolStripMenuItem, Me.IteamMasterToolStripMenuItem, Me.LedgerMasterToolStripMenuItem1})
        Me.FavouriteToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FavouriteToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.FavouriteToolStripMenuItem.Name = "FavouriteToolStripMenuItem"
        Me.FavouriteToolStripMenuItem.Size = New System.Drawing.Size(97, 27)
        Me.FavouriteToolStripMenuItem.Text = "Favourite"
        Me.FavouriteToolStripMenuItem.Visible = False
        '
        'SalesToolStripMenuItem
        '
        Me.SalesToolStripMenuItem.Name = "SalesToolStripMenuItem"
        Me.SalesToolStripMenuItem.Size = New System.Drawing.Size(158, 28)
        Me.SalesToolStripMenuItem.Text = "Sales"
        '
        'PurchesToolStripMenuItem
        '
        Me.PurchesToolStripMenuItem.Name = "PurchesToolStripMenuItem"
        Me.PurchesToolStripMenuItem.Size = New System.Drawing.Size(158, 28)
        Me.PurchesToolStripMenuItem.Text = "Purchase"
        '
        'IteamMasterToolStripMenuItem
        '
        Me.IteamMasterToolStripMenuItem.Name = "IteamMasterToolStripMenuItem"
        Me.IteamMasterToolStripMenuItem.Size = New System.Drawing.Size(158, 28)
        Me.IteamMasterToolStripMenuItem.Text = "Item"
        '
        'LedgerMasterToolStripMenuItem1
        '
        Me.LedgerMasterToolStripMenuItem1.Name = "LedgerMasterToolStripMenuItem1"
        Me.LedgerMasterToolStripMenuItem1.Size = New System.Drawing.Size(158, 28)
        Me.LedgerMasterToolStripMenuItem1.Text = "Ledger"
        '
        'ReportsToolStripMenuItem
        '
        Me.ReportsToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReportsToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem"
        Me.ReportsToolStripMenuItem.Size = New System.Drawing.Size(85, 27)
        Me.ReportsToolStripMenuItem.Text = "Reports"
        Me.ReportsToolStripMenuItem.Visible = False
        '
        'UtilityToolStripMenuItem
        '
        Me.UtilityToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChangePasswordToolStripMenuItem, Me.UserRightsToolStripMenuItem, Me.DataBackUpToolStripMenuItem, Me.SettingsToolStripMenuItem})
        Me.UtilityToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UtilityToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.UtilityToolStripMenuItem.Name = "UtilityToolStripMenuItem"
        Me.UtilityToolStripMenuItem.Size = New System.Drawing.Size(71, 27)
        Me.UtilityToolStripMenuItem.Text = "Utility"
        '
        'ChangePasswordToolStripMenuItem
        '
        Me.ChangePasswordToolStripMenuItem.Name = "ChangePasswordToolStripMenuItem"
        Me.ChangePasswordToolStripMenuItem.Size = New System.Drawing.Size(224, 28)
        Me.ChangePasswordToolStripMenuItem.Text = "Change Password"
        '
        'UserRightsToolStripMenuItem
        '
        Me.UserRightsToolStripMenuItem.Name = "UserRightsToolStripMenuItem"
        Me.UserRightsToolStripMenuItem.Size = New System.Drawing.Size(224, 28)
        Me.UserRightsToolStripMenuItem.Text = "User Rights"
        '
        'DataBackUpToolStripMenuItem
        '
        Me.DataBackUpToolStripMenuItem.Name = "DataBackUpToolStripMenuItem"
        Me.DataBackUpToolStripMenuItem.Size = New System.Drawing.Size(224, 28)
        Me.DataBackUpToolStripMenuItem.Text = "Data BackUp"
        '
        'SettingsToolStripMenuItem
        '
        Me.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        Me.SettingsToolStripMenuItem.Size = New System.Drawing.Size(224, 28)
        Me.SettingsToolStripMenuItem.Text = "Settings"
        '
        'MappingToolStripMenuItem
        '
        Me.MappingToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MappingEntryToolStripMenuItem, Me.MappingDetailToolStripMenuItem})
        Me.MappingToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MappingToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.MappingToolStripMenuItem.Name = "MappingToolStripMenuItem"
        Me.MappingToolStripMenuItem.Size = New System.Drawing.Size(92, 27)
        Me.MappingToolStripMenuItem.Text = "Mapping"
        '
        'MappingEntryToolStripMenuItem
        '
        Me.MappingEntryToolStripMenuItem.Name = "MappingEntryToolStripMenuItem"
        Me.MappingEntryToolStripMenuItem.Size = New System.Drawing.Size(216, 28)
        Me.MappingEntryToolStripMenuItem.Text = "Mapping Entry"
        '
        'MappingDetailToolStripMenuItem
        '
        Me.MappingDetailToolStripMenuItem.Name = "MappingDetailToolStripMenuItem"
        Me.MappingDetailToolStripMenuItem.Size = New System.Drawing.Size(216, 28)
        Me.MappingDetailToolStripMenuItem.Text = "Mapping Detail"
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
        Me.cmbFinYr.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbFinYr.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbFinYr.FormattingEnabled = True
        Me.cmbFinYr.Location = New System.Drawing.Point(993, 2)
        Me.cmbFinYr.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbFinYr.Name = "cmbFinYr"
        Me.cmbFinYr.Size = New System.Drawing.Size(133, 27)
        Me.cmbFinYr.TabIndex = 3
        Me.cmbFinYr.TabStop = False
        '
        'cmbCName
        '
        Me.cmbCName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbCName.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbCName.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCName.FormattingEnabled = True
        Me.cmbCName.Location = New System.Drawing.Point(763, 2)
        Me.cmbCName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbCName.Name = "cmbCName"
        Me.cmbCName.Size = New System.Drawing.Size(223, 27)
        Me.cmbCName.TabIndex = 2
        Me.cmbCName.TabStop = False
        '
        'cmbLanguage
        '
        Me.cmbLanguage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbLanguage.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cmbLanguage.FormattingEnabled = True
        Me.cmbLanguage.Items.AddRange(New Object() {"ENGLISH", "GUJARATI", "HINDI"})
        Me.cmbLanguage.Location = New System.Drawing.Point(1033, 2)
        Me.cmbLanguage.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbLanguage.Name = "cmbLanguage"
        Me.cmbLanguage.Size = New System.Drawing.Size(95, 24)
        Me.cmbLanguage.TabIndex = 4
        Me.cmbLanguage.TabStop = False
        Me.cmbLanguage.Visible = False
        '
        'pnlHome
        '
        Me.pnlHome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHome.BackgroundImage = CType(resources.GetObject("pnlHome.BackgroundImage"), System.Drawing.Image)
        Me.pnlHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlHome.Location = New System.Drawing.Point(0, 33)
        Me.pnlHome.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlHome.Name = "pnlHome"
        Me.pnlHome.Size = New System.Drawing.Size(1129, 584)
        Me.pnlHome.TabIndex = 1
        '
        'FrmMDIMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1133, 618)
        Me.Controls.Add(Me.cmbLanguage)
        Me.Controls.Add(Me.cmbFinYr)
        Me.Controls.Add(Me.cmbCName)
        Me.Controls.Add(Me.pnlHome)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmMDIMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sunrise ERP"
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
    Friend WithEvents SalesOrderToolStripMenuItem As ToolStripMenuItem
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
    Friend WithEvents SalesReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchaseReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchaseDeliveryChallanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MappingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesDeliveryChallanReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchesToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents Timer1 As Timer
    Friend WithEvents MappingEntryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MappingDetailToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StockTransactionToolStripMenuItem As ToolStripMenuItem
End Class