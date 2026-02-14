<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmStockTransactions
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStockTransactions))
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExperttoExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.txtSItemName = New System.Windows.Forms.TextBox()
        Me.lblF_LedgerName = New System.Windows.Forms.Label()
        Me.lblItem = New System.Windows.Forms.Label()
        Me.txtTranSr = New System.Windows.Forms.TextBox()
        Me.lblTranSr = New System.Windows.Forms.Label()
        Me.grpTransactionDetails = New System.Windows.Forms.GroupBox()
        Me.lblTranId = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.lblRemark = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.lblQty = New System.Windows.Forms.Label()
        Me.txtEffect = New System.Windows.Forms.TextBox()
        Me.lblEffect = New System.Windows.Forms.Label()
        Me.cmbTranType = New System.Windows.Forms.ComboBox()
        Me.lblTranType = New System.Windows.Forms.Label()
        Me.cmbItem = New System.Windows.Forms.ComboBox()
        Me.btn_Close = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_Cancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_Delete = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_save = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_Edit = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_Add = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_Refresh = New DevExpress.XtraEditors.SimpleButton()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ContextMenuStrip2.SuspendLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpTransactionDetails.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1140, 713)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(204, 39)
        Me.btnRefresh.TabIndex = 308
        Me.btnRefresh.Text = "Re&fresh"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(580, 713)
        Me.btnExit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(191, 39)
        Me.btnExit.TabIndex = 306
        Me.btnExit.Text = "Cl&ose"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.Location = New System.Drawing.Point(459, 713)
        Me.btnCancel.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnCancel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnCancel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(197, 39)
        Me.btnCancel.TabIndex = 305
        Me.btnCancel.Text = "&Cancel"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ImageOptions.Image = CType(resources.GetObject("btnDelete.ImageOptions.Image"), System.Drawing.Image)
        Me.btnDelete.Location = New System.Drawing.Point(338, 713)
        Me.btnDelete.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnDelete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnDelete.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(197, 39)
        Me.btnDelete.TabIndex = 304
        Me.btnDelete.Text = "&Delete"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(230, 713)
        Me.btnSave.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnSave.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(184, 39)
        Me.btnSave.TabIndex = 303
        Me.btnSave.Text = "&Save"
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.ImageOptions.Image = CType(resources.GetObject("btnAdd.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAdd.Location = New System.Drawing.Point(14, 713)
        Me.btnAdd.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnAdd.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnAdd.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(184, 39)
        Me.btnAdd.TabIndex = 301
        Me.btnAdd.Text = "&New"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(193, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'RenameFieldToolStripMenuItem
        '
        Me.RenameFieldToolStripMenuItem.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RenameFieldToolStripMenuItem.Name = "RenameFieldToolStripMenuItem"
        Me.RenameFieldToolStripMenuItem.Size = New System.Drawing.Size(193, 22)
        Me.RenameFieldToolStripMenuItem.Text = "Rename Field"
        '
        'ExperttoExcelToolStripMenuItem
        '
        Me.ExperttoExcelToolStripMenuItem.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExperttoExcelToolStripMenuItem.Name = "ExperttoExcelToolStripMenuItem"
        Me.ExperttoExcelToolStripMenuItem.Size = New System.Drawing.Size(193, 22)
        Me.ExperttoExcelToolStripMenuItem.Text = "Export to Excel"
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExperttoExcelToolStripMenuItem, Me.RenameFieldToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(194, 70)
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.Location = New System.Drawing.Point(122, 713)
        Me.btnEdit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnEdit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(184, 39)
        Me.btnEdit.TabIndex = 302
        Me.btnEdit.Text = "&Edit"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(11, 211)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1331, 420)
        Me.gcData.TabIndex = 312
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.GroupPanelText = "All Department "
        Me.gvData.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsCustomization.AllowGroup = False
        Me.gvData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvData.OptionsLayout.StoreAllOptions = True
        Me.gvData.OptionsMenu.EnableFooterMenu = False
        Me.gvData.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        '
        'txtSItemName
        '
        Me.txtSItemName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtSItemName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSItemName.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSItemName.Location = New System.Drawing.Point(806, 717)
        Me.txtSItemName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSItemName.MaxLength = 50
        Me.txtSItemName.Name = "txtSItemName"
        Me.txtSItemName.Size = New System.Drawing.Size(264, 30)
        Me.txtSItemName.TabIndex = 307
        '
        'lblF_LedgerName
        '
        Me.lblF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblF_LedgerName.AutoSize = True
        Me.lblF_LedgerName.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblF_LedgerName.ForeColor = System.Drawing.Color.Black
        Me.lblF_LedgerName.Location = New System.Drawing.Point(695, 722)
        Me.lblF_LedgerName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblF_LedgerName.Name = "lblF_LedgerName"
        Me.lblF_LedgerName.Size = New System.Drawing.Size(107, 20)
        Me.lblF_LedgerName.TabIndex = 311
        Me.lblF_LedgerName.Text = "Item Name"
        '
        'lblItem
        '
        Me.lblItem.AutoSize = True
        Me.lblItem.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItem.ForeColor = System.Drawing.Color.Black
        Me.lblItem.Location = New System.Drawing.Point(16, 77)
        Me.lblItem.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblItem.Name = "lblItem"
        Me.lblItem.Size = New System.Drawing.Size(95, 23)
        Me.lblItem.TabIndex = 30
        Me.lblItem.Text = "Item Name"
        '
        'txtTranSr
        '
        Me.txtTranSr.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtTranSr.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtTranSr.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTranSr.Location = New System.Drawing.Point(170, 36)
        Me.txtTranSr.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTranSr.MaxLength = 50
        Me.txtTranSr.Name = "txtTranSr"
        Me.txtTranSr.Size = New System.Drawing.Size(142, 30)
        Me.txtTranSr.TabIndex = 0
        '
        'lblTranSr
        '
        Me.lblTranSr.AutoSize = True
        Me.lblTranSr.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTranSr.ForeColor = System.Drawing.Color.Black
        Me.lblTranSr.Location = New System.Drawing.Point(16, 39)
        Me.lblTranSr.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTranSr.Name = "lblTranSr"
        Me.lblTranSr.Size = New System.Drawing.Size(146, 23)
        Me.lblTranSr.TabIndex = 28
        Me.lblTranSr.Text = "Transaction Sr No"
        '
        'grpTransactionDetails
        '
        Me.grpTransactionDetails.Controls.Add(Me.lblTranId)
        Me.grpTransactionDetails.Controls.Add(Me.txtRemark)
        Me.grpTransactionDetails.Controls.Add(Me.lblRemark)
        Me.grpTransactionDetails.Controls.Add(Me.txtQty)
        Me.grpTransactionDetails.Controls.Add(Me.lblQty)
        Me.grpTransactionDetails.Controls.Add(Me.txtEffect)
        Me.grpTransactionDetails.Controls.Add(Me.lblEffect)
        Me.grpTransactionDetails.Controls.Add(Me.cmbTranType)
        Me.grpTransactionDetails.Controls.Add(Me.lblTranType)
        Me.grpTransactionDetails.Controls.Add(Me.cmbItem)
        Me.grpTransactionDetails.Controls.Add(Me.lblItem)
        Me.grpTransactionDetails.Controls.Add(Me.txtTranSr)
        Me.grpTransactionDetails.Controls.Add(Me.lblTranSr)
        Me.grpTransactionDetails.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpTransactionDetails.Location = New System.Drawing.Point(11, 4)
        Me.grpTransactionDetails.Margin = New System.Windows.Forms.Padding(4)
        Me.grpTransactionDetails.Name = "grpTransactionDetails"
        Me.grpTransactionDetails.Padding = New System.Windows.Forms.Padding(4)
        Me.grpTransactionDetails.Size = New System.Drawing.Size(1348, 700)
        Me.grpTransactionDetails.TabIndex = 309
        Me.grpTransactionDetails.TabStop = False
        Me.grpTransactionDetails.Text = "Transaction Details"
        '
        'lblTranId
        '
        Me.lblTranId.AutoSize = True
        Me.lblTranId.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTranId.ForeColor = System.Drawing.Color.Black
        Me.lblTranId.Location = New System.Drawing.Point(1197, 39)
        Me.lblTranId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTranId.Name = "lblTranId"
        Me.lblTranId.Size = New System.Drawing.Size(68, 23)
        Me.lblTranId.TabIndex = 40
        Me.lblTranId.Text = "TransId"
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtRemark.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtRemark.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(499, 112)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRemark.MaxLength = 50
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemark.Size = New System.Drawing.Size(466, 58)
        Me.txtRemark.TabIndex = 39
        '
        'lblRemark
        '
        Me.lblRemark.AutoSize = True
        Me.lblRemark.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemark.ForeColor = System.Drawing.Color.Black
        Me.lblRemark.Location = New System.Drawing.Point(398, 118)
        Me.lblRemark.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblRemark.Name = "lblRemark"
        Me.lblRemark.Size = New System.Drawing.Size(69, 23)
        Me.lblRemark.TabIndex = 38
        Me.lblRemark.Text = "Remark"
        '
        'txtQty
        '
        Me.txtQty.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtQty.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtQty.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(502, 74)
        Me.txtQty.Margin = New System.Windows.Forms.Padding(4)
        Me.txtQty.MaxLength = 50
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(130, 30)
        Me.txtQty.TabIndex = 37
        '
        'lblQty
        '
        Me.lblQty.AutoSize = True
        Me.lblQty.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQty.ForeColor = System.Drawing.Color.Black
        Me.lblQty.Location = New System.Drawing.Point(398, 75)
        Me.lblQty.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblQty.Name = "lblQty"
        Me.lblQty.Size = New System.Drawing.Size(78, 23)
        Me.lblQty.TabIndex = 36
        Me.lblQty.Text = "Quantity"
        '
        'txtEffect
        '
        Me.txtEffect.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtEffect.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtEffect.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEffect.Location = New System.Drawing.Point(499, 32)
        Me.txtEffect.Margin = New System.Windows.Forms.Padding(4)
        Me.txtEffect.MaxLength = 50
        Me.txtEffect.Name = "txtEffect"
        Me.txtEffect.ReadOnly = True
        Me.txtEffect.Size = New System.Drawing.Size(133, 30)
        Me.txtEffect.TabIndex = 35
        '
        'lblEffect
        '
        Me.lblEffect.AutoSize = True
        Me.lblEffect.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEffect.ForeColor = System.Drawing.Color.Black
        Me.lblEffect.Location = New System.Drawing.Point(398, 36)
        Me.lblEffect.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEffect.Name = "lblEffect"
        Me.lblEffect.Size = New System.Drawing.Size(52, 23)
        Me.lblEffect.TabIndex = 34
        Me.lblEffect.Text = "Effect"
        '
        'cmbTranType
        '
        Me.cmbTranType.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.cmbTranType.DisplayMember = "MiscName"
        Me.cmbTranType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTranType.FormattingEnabled = True
        Me.cmbTranType.Location = New System.Drawing.Point(170, 118)
        Me.cmbTranType.Name = "cmbTranType"
        Me.cmbTranType.Size = New System.Drawing.Size(142, 28)
        Me.cmbTranType.TabIndex = 33
        Me.cmbTranType.ValueMember = "MiscId"
        '
        'lblTranType
        '
        Me.lblTranType.AutoSize = True
        Me.lblTranType.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTranType.ForeColor = System.Drawing.Color.Black
        Me.lblTranType.Location = New System.Drawing.Point(16, 118)
        Me.lblTranType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTranType.Name = "lblTranType"
        Me.lblTranType.Size = New System.Drawing.Size(140, 23)
        Me.lblTranType.TabIndex = 32
        Me.lblTranType.Text = "Transaction Type"
        '
        'cmbItem
        '
        Me.cmbItem.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.cmbItem.DisplayMember = "TItemName"
        Me.cmbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbItem.FormattingEnabled = True
        Me.cmbItem.Location = New System.Drawing.Point(170, 77)
        Me.cmbItem.Name = "cmbItem"
        Me.cmbItem.Size = New System.Drawing.Size(142, 28)
        Me.cmbItem.TabIndex = 31
        Me.cmbItem.ValueMember = "TItemId"
        '
        'btn_Close
        '
        Me.btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btn_Close.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Close.Appearance.Options.UseFont = True
        Me.btn_Close.ImageOptions.Image = CType(resources.GetObject("btn_Close.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_Close.Location = New System.Drawing.Point(577, 648)
        Me.btn_Close.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_Close.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_Close.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_Close.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Close.Name = "btn_Close"
        Me.btn_Close.Size = New System.Drawing.Size(107, 39)
        Me.btn_Close.TabIndex = 318
        Me.btn_Close.Text = "Cl&ose"
        '
        'btn_Cancel
        '
        Me.btn_Cancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btn_Cancel.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Cancel.Appearance.Options.UseFont = True
        Me.btn_Cancel.ImageOptions.Image = CType(resources.GetObject("btn_Cancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_Cancel.Location = New System.Drawing.Point(456, 648)
        Me.btn_Cancel.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_Cancel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_Cancel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_Cancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Cancel.Name = "btn_Cancel"
        Me.btn_Cancel.Size = New System.Drawing.Size(113, 39)
        Me.btn_Cancel.TabIndex = 317
        Me.btn_Cancel.Text = "&Cancel"
        '
        'btn_Delete
        '
        Me.btn_Delete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btn_Delete.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Delete.Appearance.Options.UseFont = True
        Me.btn_Delete.ImageOptions.Image = CType(resources.GetObject("btn_Delete.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_Delete.Location = New System.Drawing.Point(335, 648)
        Me.btn_Delete.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_Delete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_Delete.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_Delete.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Delete.Name = "btn_Delete"
        Me.btn_Delete.Size = New System.Drawing.Size(113, 39)
        Me.btn_Delete.TabIndex = 316
        Me.btn_Delete.Text = "&Delete"
        '
        'btn_save
        '
        Me.btn_save.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btn_save.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_save.Appearance.Options.UseFont = True
        Me.btn_save.ImageOptions.Image = CType(resources.GetObject("btn_save.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_save.Location = New System.Drawing.Point(227, 648)
        Me.btn_save.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_save.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_save.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_save.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(100, 39)
        Me.btn_save.TabIndex = 315
        Me.btn_save.Text = "&Save"
        '
        'btn_Edit
        '
        Me.btn_Edit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btn_Edit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Edit.Appearance.Options.UseFont = True
        Me.btn_Edit.ImageOptions.Image = CType(resources.GetObject("btn_Edit.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_Edit.Location = New System.Drawing.Point(119, 648)
        Me.btn_Edit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_Edit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_Edit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_Edit.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Edit.Name = "btn_Edit"
        Me.btn_Edit.Size = New System.Drawing.Size(100, 39)
        Me.btn_Edit.TabIndex = 314
        Me.btn_Edit.Text = "&Edit"
        '
        'btn_Add
        '
        Me.btn_Add.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btn_Add.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Add.Appearance.Options.UseFont = True
        Me.btn_Add.ImageOptions.Image = CType(resources.GetObject("btn_Add.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_Add.Location = New System.Drawing.Point(11, 648)
        Me.btn_Add.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_Add.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_Add.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_Add.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Add.Name = "btn_Add"
        Me.btn_Add.Size = New System.Drawing.Size(100, 39)
        Me.btn_Add.TabIndex = 313
        Me.btn_Add.Text = "&New"
        '
        'btn_Refresh
        '
        Me.btn_Refresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_Refresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Refresh.Appearance.Options.UseFont = True
        Me.btn_Refresh.ImageOptions.Image = CType(resources.GetObject("btn_Refresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btn_Refresh.Location = New System.Drawing.Point(1213, 639)
        Me.btn_Refresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btn_Refresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btn_Refresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btn_Refresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Refresh.Name = "btn_Refresh"
        Me.btn_Refresh.Size = New System.Drawing.Size(120, 39)
        Me.btn_Refresh.TabIndex = 321
        Me.btn_Refresh.Text = "Re&fresh"
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSearch.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(894, 653)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSearch.MaxLength = 50
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(180, 30)
        Me.txtSearch.TabIndex = 320
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(719, 658)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(158, 20)
        Me.Label2.TabIndex = 322
        Me.Label2.Text = "Stock Trasactions"
        '
        'FrmStockTransactions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1357, 700)
        Me.Controls.Add(Me.btn_Refresh)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btn_Close)
        Me.Controls.Add(Me.btn_Cancel)
        Me.Controls.Add(Me.btn_Delete)
        Me.Controls.Add(Me.btn_save)
        Me.Controls.Add(Me.btn_Edit)
        Me.Controls.Add(Me.btn_Add)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.txtSItemName)
        Me.Controls.Add(Me.lblF_LedgerName)
        Me.Controls.Add(Me.grpTransactionDetails)
        Me.Name = "FrmStockTransactions"
        Me.Text = "FrmStockTransactions"
        Me.ContextMenuStrip2.ResumeLayout(False)
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpTransactionDetails.ResumeLayout(False)
        Me.grpTransactionDetails.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExperttoExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents txtSItemName As TextBox
    Friend WithEvents lblF_LedgerName As Label
    Friend WithEvents lblItem As Label
    Friend WithEvents txtTranSr As TextBox
    Friend WithEvents lblTranSr As Label
    Friend WithEvents grpTransactionDetails As GroupBox
    Friend WithEvents cmbTranType As ComboBox
    Friend WithEvents lblTranType As Label
    Friend WithEvents cmbItem As ComboBox
    Friend WithEvents txtEffect As TextBox
    Friend WithEvents lblEffect As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents lblRemark As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents lblQty As Label
    Friend WithEvents btn_Close As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Cancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Delete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_save As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Edit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Add As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Refresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTranId As Label
End Class
