<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDeliveryChallan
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeliveryChallan))
        Me.gbMainDetail = New System.Windows.Forms.GroupBox()
        Me.gcChallanDetail = New DevExpress.XtraGrid.GridControl()
        Me.CMSDetail = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvChallanDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.SRNo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ChDetailId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ChId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SOId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SONo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.RepItemId = New DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit()
        Me.RepositoryItemSearchLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Qty = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Rate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Amt = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CreatedBy = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CreatedDtm = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CreatedSysName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CreatedIP = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ModifiedBy = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ModifiedDtm = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ModifiedSysName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ModifiedIP = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.txtChNumber = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnSelectSO = New DevExpress.XtraEditors.SimpleButton()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbLedger = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtChNo = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.dtpChDate = New System.Windows.Forms.DateTimePicker()
        Me.lblPurchaseAcType = New System.Windows.Forms.Label()
        Me.cmbChType = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtCreditdays = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtpDocDate = New System.Windows.Forms.DateTimePicker()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.CMSMain = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExperttoExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtF_LedgerName = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.lblChId = New System.Windows.Forms.Label()
        Me.gbMainDetail.SuspendLayout()
        CType(Me.gcChallanDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSDetail.SuspendLayout()
        CType(Me.gvChallanDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepItemId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemSearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbLedger.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSMain.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.Controls.Add(Me.gcChallanDetail)
        Me.gbMainDetail.Controls.Add(Me.txtChNumber)
        Me.gbMainDetail.Controls.Add(Me.Label2)
        Me.gbMainDetail.Controls.Add(Me.btnSelectSO)
        Me.gbMainDetail.Controls.Add(Me.txtAddress)
        Me.gbMainDetail.Controls.Add(Me.txtRemark)
        Me.gbMainDetail.Controls.Add(Me.Label1)
        Me.gbMainDetail.Controls.Add(Me.cmbLedger)
        Me.gbMainDetail.Controls.Add(Me.Label7)
        Me.gbMainDetail.Controls.Add(Me.Label6)
        Me.gbMainDetail.Controls.Add(Me.txtChNo)
        Me.gbMainDetail.Controls.Add(Me.Label15)
        Me.gbMainDetail.Controls.Add(Me.dtpChDate)
        Me.gbMainDetail.Controls.Add(Me.lblPurchaseAcType)
        Me.gbMainDetail.Controls.Add(Me.cmbChType)
        Me.gbMainDetail.Controls.Add(Me.Label9)
        Me.gbMainDetail.Controls.Add(Me.txtCreditdays)
        Me.gbMainDetail.Controls.Add(Me.Label10)
        Me.gbMainDetail.Controls.Add(Me.dtpDueDate)
        Me.gbMainDetail.Controls.Add(Me.Label8)
        Me.gbMainDetail.Controls.Add(Me.dtpDocDate)
        Me.gbMainDetail.Location = New System.Drawing.Point(8, 7)
        Me.gbMainDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbMainDetail.Size = New System.Drawing.Size(1365, 389)
        Me.gbMainDetail.TabIndex = 0
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Delivery Challan"
        '
        'gcChallanDetail
        '
        Me.gcChallanDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcChallanDetail.ContextMenuStrip = Me.CMSDetail
        Me.gcChallanDetail.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gcChallanDetail.Location = New System.Drawing.Point(8, 134)
        Me.gcChallanDetail.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcChallanDetail.MainView = Me.gvChallanDetail
        Me.gcChallanDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gcChallanDetail.Name = "gcChallanDetail"
        Me.gcChallanDetail.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepItemId})
        Me.gcChallanDetail.Size = New System.Drawing.Size(1349, 246)
        Me.gcChallanDetail.TabIndex = 5
        Me.gcChallanDetail.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvChallanDetail})
        '
        'CMSDetail
        '
        Me.CMSDetail.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CMSDetail.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.CMSDetail.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem1, Me.ToolStripMenuItem2, Me.ToolStripMenuItem3})
        Me.CMSDetail.Name = "ContextMenuStrip2"
        Me.CMSDetail.Size = New System.Drawing.Size(208, 88)
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(207, 28)
        Me.ToolStripMenuItem1.Text = "Export to Excel"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(207, 28)
        Me.ToolStripMenuItem2.Text = "Rename Field"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(207, 28)
        Me.ToolStripMenuItem3.Text = "Save Layout"
        '
        'gvChallanDetail
        '
        Me.gvChallanDetail.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvChallanDetail.Appearance.FocusedCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvChallanDetail.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvChallanDetail.Appearance.FocusedCell.Options.UseFont = True
        Me.gvChallanDetail.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvChallanDetail.Appearance.FooterPanel.Options.UseFont = True
        Me.gvChallanDetail.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.gvChallanDetail.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvChallanDetail.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.gvChallanDetail.Appearance.Row.Options.UseFont = True
        Me.gvChallanDetail.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.SRNo, Me.ChDetailId, Me.ChId, Me.SOId, Me.SONo, Me.ItemId, Me.Qty, Me.Rate, Me.Amt, Me.Remark, Me.CreatedBy, Me.CreatedDtm, Me.CreatedSysName, Me.CreatedIP, Me.ModifiedBy, Me.ModifiedDtm, Me.ModifiedSysName, Me.ModifiedIP})
        Me.gvChallanDetail.GridControl = Me.gcChallanDetail
        Me.gvChallanDetail.Name = "gvChallanDetail"
        Me.gvChallanDetail.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvChallanDetail.OptionsView.ShowFooter = True
        Me.gvChallanDetail.OptionsView.ShowGroupPanel = False
        '
        'SRNo
        '
        Me.SRNo.Caption = "SR No."
        Me.SRNo.FieldName = "SRNo"
        Me.SRNo.Name = "SRNo"
        Me.SRNo.OptionsColumn.AllowEdit = False
        Me.SRNo.OptionsColumn.ReadOnly = True
        Me.SRNo.Visible = True
        Me.SRNo.VisibleIndex = 15
        '
        'ChDetailId
        '
        Me.ChDetailId.Caption = "ChDetailId"
        Me.ChDetailId.FieldName = "ChDetailId"
        Me.ChDetailId.Name = "ChDetailId"
        Me.ChDetailId.OptionsColumn.AllowEdit = False
        Me.ChDetailId.OptionsColumn.AllowFocus = False
        Me.ChDetailId.OptionsColumn.ReadOnly = True
        Me.ChDetailId.Width = 101
        '
        'ChId
        '
        Me.ChId.Caption = "ChId"
        Me.ChId.FieldName = "ChId"
        Me.ChId.Name = "ChId"
        Me.ChId.OptionsColumn.AllowEdit = False
        Me.ChId.OptionsColumn.AllowFocus = False
        Me.ChId.OptionsColumn.ReadOnly = True
        Me.ChId.Width = 74
        '
        'SOId
        '
        Me.SOId.Caption = "SOId"
        Me.SOId.FieldName = "SOId"
        Me.SOId.Name = "SOId"
        Me.SOId.OptionsColumn.AllowEdit = False
        Me.SOId.OptionsColumn.AllowFocus = False
        Me.SOId.OptionsColumn.ReadOnly = True
        Me.SOId.Visible = True
        Me.SOId.VisibleIndex = 0
        Me.SOId.Width = 85
        '
        'SONo
        '
        Me.SONo.Caption = "SO No"
        Me.SONo.FieldName = "SONo"
        Me.SONo.Name = "SONo"
        Me.SONo.OptionsColumn.AllowEdit = False
        Me.SONo.OptionsColumn.AllowFocus = False
        Me.SONo.OptionsColumn.ReadOnly = True
        Me.SONo.Visible = True
        Me.SONo.VisibleIndex = 1
        Me.SONo.Width = 67
        '
        'ItemId
        '
        Me.ItemId.Caption = "Item Name"
        Me.ItemId.ColumnEdit = Me.RepItemId
        Me.ItemId.FieldName = "ItemId"
        Me.ItemId.Name = "ItemId"
        Me.ItemId.OptionsColumn.AllowEdit = False
        Me.ItemId.OptionsColumn.AllowFocus = False
        Me.ItemId.OptionsColumn.ReadOnly = True
        Me.ItemId.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "ItemId", "Total: {0}")})
        Me.ItemId.Visible = True
        Me.ItemId.VisibleIndex = 2
        Me.ItemId.Width = 87
        '
        'RepItemId
        '
        Me.RepItemId.AutoHeight = False
        Me.RepItemId.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepItemId.Name = "RepItemId"
        Me.RepItemId.PopupFindMode = DevExpress.XtraEditors.FindMode.Always
        Me.RepItemId.View = Me.RepositoryItemSearchLookUpEdit1View
        '
        'RepositoryItemSearchLookUpEdit1View
        '
        Me.RepositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.RepositoryItemSearchLookUpEdit1View.Name = "RepositoryItemSearchLookUpEdit1View"
        Me.RepositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.RepositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = False
        '
        'Qty
        '
        Me.Qty.Caption = "Qty"
        Me.Qty.FieldName = "Qty"
        Me.Qty.Name = "Qty"
        Me.Qty.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Qty", "{0}")})
        Me.Qty.Visible = True
        Me.Qty.VisibleIndex = 3
        Me.Qty.Width = 56
        '
        'Rate
        '
        Me.Rate.Caption = "Rate"
        Me.Rate.FieldName = "Rate"
        Me.Rate.Name = "Rate"
        Me.Rate.Visible = True
        Me.Rate.VisibleIndex = 4
        Me.Rate.Width = 105
        '
        'Amt
        '
        Me.Amt.Caption = "Amount"
        Me.Amt.FieldName = "Amt"
        Me.Amt.Name = "Amt"
        Me.Amt.OptionsColumn.AllowEdit = False
        Me.Amt.OptionsColumn.AllowFocus = False
        Me.Amt.OptionsColumn.ReadOnly = True
        Me.Amt.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amt", "{0}")})
        Me.Amt.Visible = True
        Me.Amt.VisibleIndex = 5
        Me.Amt.Width = 112
        '
        'Remark
        '
        Me.Remark.Caption = "Remark"
        Me.Remark.FieldName = "Remark"
        Me.Remark.Name = "Remark"
        Me.Remark.Visible = True
        Me.Remark.VisibleIndex = 6
        Me.Remark.Width = 130
        '
        'CreatedBy
        '
        Me.CreatedBy.Caption = "CreatedBy"
        Me.CreatedBy.FieldName = "CreatedBy"
        Me.CreatedBy.Name = "CreatedBy"
        Me.CreatedBy.OptionsColumn.AllowEdit = False
        Me.CreatedBy.OptionsColumn.AllowFocus = False
        Me.CreatedBy.OptionsColumn.ReadOnly = True
        Me.CreatedBy.Visible = True
        Me.CreatedBy.VisibleIndex = 7
        Me.CreatedBy.Width = 78
        '
        'CreatedDtm
        '
        Me.CreatedDtm.Caption = "CreatedDtm"
        Me.CreatedDtm.FieldName = "CreatedDtm"
        Me.CreatedDtm.Name = "CreatedDtm"
        Me.CreatedDtm.OptionsColumn.AllowEdit = False
        Me.CreatedDtm.OptionsColumn.AllowFocus = False
        Me.CreatedDtm.OptionsColumn.ReadOnly = True
        Me.CreatedDtm.Visible = True
        Me.CreatedDtm.VisibleIndex = 8
        Me.CreatedDtm.Width = 78
        '
        'CreatedSysName
        '
        Me.CreatedSysName.Caption = "CreatedSysName"
        Me.CreatedSysName.FieldName = "CreatedSysName"
        Me.CreatedSysName.Name = "CreatedSysName"
        Me.CreatedSysName.OptionsColumn.AllowEdit = False
        Me.CreatedSysName.OptionsColumn.AllowFocus = False
        Me.CreatedSysName.OptionsColumn.ReadOnly = True
        Me.CreatedSysName.Visible = True
        Me.CreatedSysName.VisibleIndex = 9
        Me.CreatedSysName.Width = 78
        '
        'CreatedIP
        '
        Me.CreatedIP.Caption = "CreatedIP"
        Me.CreatedIP.FieldName = "CreatedIP"
        Me.CreatedIP.Name = "CreatedIP"
        Me.CreatedIP.OptionsColumn.AllowEdit = False
        Me.CreatedIP.OptionsColumn.AllowFocus = False
        Me.CreatedIP.OptionsColumn.ReadOnly = True
        Me.CreatedIP.Visible = True
        Me.CreatedIP.VisibleIndex = 10
        Me.CreatedIP.Width = 78
        '
        'ModifiedBy
        '
        Me.ModifiedBy.Caption = "ModifiedBy"
        Me.ModifiedBy.FieldName = "ModifiedBy"
        Me.ModifiedBy.Name = "ModifiedBy"
        Me.ModifiedBy.OptionsColumn.AllowEdit = False
        Me.ModifiedBy.OptionsColumn.AllowFocus = False
        Me.ModifiedBy.OptionsColumn.ReadOnly = True
        Me.ModifiedBy.Visible = True
        Me.ModifiedBy.VisibleIndex = 11
        Me.ModifiedBy.Width = 78
        '
        'ModifiedDtm
        '
        Me.ModifiedDtm.Caption = "ModifiedDtm"
        Me.ModifiedDtm.FieldName = "ModifiedDtm"
        Me.ModifiedDtm.Name = "ModifiedDtm"
        Me.ModifiedDtm.OptionsColumn.AllowEdit = False
        Me.ModifiedDtm.OptionsColumn.AllowFocus = False
        Me.ModifiedDtm.OptionsColumn.ReadOnly = True
        Me.ModifiedDtm.Visible = True
        Me.ModifiedDtm.VisibleIndex = 12
        Me.ModifiedDtm.Width = 78
        '
        'ModifiedSysName
        '
        Me.ModifiedSysName.Caption = "ModifiedSysName"
        Me.ModifiedSysName.FieldName = "ModifiedSysName"
        Me.ModifiedSysName.Name = "ModifiedSysName"
        Me.ModifiedSysName.OptionsColumn.AllowEdit = False
        Me.ModifiedSysName.OptionsColumn.AllowFocus = False
        Me.ModifiedSysName.OptionsColumn.ReadOnly = True
        Me.ModifiedSysName.Visible = True
        Me.ModifiedSysName.VisibleIndex = 13
        Me.ModifiedSysName.Width = 78
        '
        'ModifiedIP
        '
        Me.ModifiedIP.Caption = "ModifiedIP"
        Me.ModifiedIP.FieldName = "ModifiedIP"
        Me.ModifiedIP.Name = "ModifiedIP"
        Me.ModifiedIP.OptionsColumn.AllowEdit = False
        Me.ModifiedIP.OptionsColumn.AllowFocus = False
        Me.ModifiedIP.OptionsColumn.ReadOnly = True
        Me.ModifiedIP.Visible = True
        Me.ModifiedIP.VisibleIndex = 14
        Me.ModifiedIP.Width = 114
        '
        'txtChNumber
        '
        Me.txtChNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtChNumber.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txtChNumber.Location = New System.Drawing.Point(1179, 28)
        Me.txtChNumber.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtChNumber.MaxLength = 20
        Me.txtChNumber.Name = "txtChNumber"
        Me.txtChNumber.Size = New System.Drawing.Size(147, 27)
        Me.txtChNumber.TabIndex = 168
        Me.txtChNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtChNumber.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(1089, 31)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 23)
        Me.Label2.TabIndex = 169
        Me.Label2.Text = "ChNumber"
        Me.Label2.Visible = False
        '
        'btnSelectSO
        '
        Me.btnSelectSO.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSelectSO.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectSO.Appearance.Options.UseFont = True
        Me.btnSelectSO.ImageOptions.Image = CType(resources.GetObject("btnSelectSO.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSelectSO.Location = New System.Drawing.Point(1215, 96)
        Me.btnSelectSO.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnSelectSO.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnSelectSO.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSelectSO.Name = "btnSelectSO"
        Me.btnSelectSO.Size = New System.Drawing.Size(143, 33)
        Me.btnSelectSO.TabIndex = 4
        Me.btnSelectSO.Text = "Select SO"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtAddress.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(376, 62)
        Me.txtAddress.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtAddress.MaxLength = 250
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ReadOnly = True
        Me.txtAddress.Size = New System.Drawing.Size(380, 61)
        Me.txtAddress.TabIndex = 167
        Me.txtAddress.TabStop = False
        '
        'txtRemark
        '
        Me.txtRemark.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtRemark.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txtRemark.Location = New System.Drawing.Point(877, 98)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtRemark.MaxLength = 40
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(256, 27)
        Me.txtRemark.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(796, 101)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 23)
        Me.Label1.TabIndex = 166
        Me.Label1.Text = "Remark"
        '
        'cmbLedger
        '
        Me.cmbLedger.EditValue = ""
        Me.cmbLedger.EnterMoveNextControl = True
        Me.cmbLedger.Location = New System.Drawing.Point(376, 27)
        Me.cmbLedger.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbLedger.Name = "cmbLedger"
        Me.cmbLedger.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.cmbLedger.Properties.Appearance.Options.UseFont = True
        Me.cmbLedger.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.cmbLedger.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbLedger.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbLedger.Properties.LookAndFeel.SkinName = "Office 2013"
        Me.cmbLedger.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbLedger.Properties.NullText = ""
        Me.cmbLedger.Properties.PopupFormSize = New System.Drawing.Size(0, 300)
        Me.cmbLedger.Properties.ValidateOnEnterKey = True
        Me.cmbLedger.Properties.View = Me.GridView1
        Me.cmbLedger.Size = New System.Drawing.Size(381, 26)
        Me.cmbLedger.TabIndex = 2
        '
        'GridView1
        '
        Me.GridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(16, 101)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 23)
        Me.Label7.TabIndex = 164
        Me.Label7.Text = "Ch Date"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(265, 30)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(93, 23)
        Me.Label6.TabIndex = 163
        Me.Label6.Text = "Cust Name"
        '
        'txtChNo
        '
        Me.txtChNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtChNo.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txtChNo.Location = New System.Drawing.Point(105, 63)
        Me.txtChNo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtChNo.MaxLength = 20
        Me.txtChNo.Name = "txtChNo"
        Me.txtChNo.Size = New System.Drawing.Size(147, 27)
        Me.txtChNo.TabIndex = 0
        Me.txtChNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(16, 65)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(61, 23)
        Me.Label15.TabIndex = 162
        Me.Label15.Text = "Ch No."
        '
        'dtpChDate
        '
        Me.dtpChDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpChDate.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.dtpChDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpChDate.Location = New System.Drawing.Point(105, 98)
        Me.dtpChDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpChDate.Name = "dtpChDate"
        Me.dtpChDate.Size = New System.Drawing.Size(147, 27)
        Me.dtpChDate.TabIndex = 1
        '
        'lblPurchaseAcType
        '
        Me.lblPurchaseAcType.AutoSize = True
        Me.lblPurchaseAcType.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.lblPurchaseAcType.ForeColor = System.Drawing.Color.Black
        Me.lblPurchaseAcType.Location = New System.Drawing.Point(16, 30)
        Me.lblPurchaseAcType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPurchaseAcType.Name = "lblPurchaseAcType"
        Me.lblPurchaseAcType.Size = New System.Drawing.Size(46, 23)
        Me.lblPurchaseAcType.TabIndex = 158
        Me.lblPurchaseAcType.Text = "Type"
        '
        'cmbChType
        '
        Me.cmbChType.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.cmbChType.FormattingEnabled = True
        Me.cmbChType.Items.AddRange(New Object() {"Tax Invoice", "Retail Invoice", "Other"})
        Me.cmbChType.Location = New System.Drawing.Point(105, 27)
        Me.cmbChType.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbChType.Name = "cmbChType"
        Me.cmbChType.Size = New System.Drawing.Size(147, 27)
        Me.cmbChType.TabIndex = 0
        Me.cmbChType.TabStop = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(945, 65)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(41, 23)
        Me.Label9.TabIndex = 156
        Me.Label9.Text = "Due"
        Me.Label9.Visible = False
        '
        'txtCreditdays
        '
        Me.txtCreditdays.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCreditdays.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txtCreditdays.Location = New System.Drawing.Point(877, 63)
        Me.txtCreditdays.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCreditdays.MaxLength = 3
        Me.txtCreditdays.Name = "txtCreditdays"
        Me.txtCreditdays.Size = New System.Drawing.Size(57, 27)
        Me.txtCreditdays.TabIndex = 5
        Me.txtCreditdays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCreditdays.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(765, 65)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(98, 23)
        Me.Label10.TabIndex = 155
        Me.Label10.Text = "Credit Days"
        Me.Label10.Visible = False
        '
        'dtpDueDate
        '
        Me.dtpDueDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDueDate.Enabled = False
        Me.dtpDueDate.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDueDate.Location = New System.Drawing.Point(989, 63)
        Me.dtpDueDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(144, 27)
        Me.dtpDueDate.TabIndex = 6
        Me.dtpDueDate.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(780, 30)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(85, 23)
        Me.Label8.TabIndex = 154
        Me.Label8.Text = "Doc. Date"
        Me.Label8.Visible = False
        '
        'dtpDocDate
        '
        Me.dtpDocDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDocDate.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.dtpDocDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocDate.Location = New System.Drawing.Point(877, 27)
        Me.dtpDocDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpDocDate.Name = "dtpDocDate"
        Me.dtpDocDate.Size = New System.Drawing.Size(140, 27)
        Me.dtpDocDate.TabIndex = 4
        Me.dtpDocDate.Visible = False
        '
        'gcData
        '
        Me.gcData.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.CMSMain
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gcData.Location = New System.Drawing.Point(8, 405)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1365, 226)
        Me.gcData.TabIndex = 0
        Me.gcData.TabStop = False
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'CMSMain
        '
        Me.CMSMain.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CMSMain.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.CMSMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExperttoExcelToolStripMenuItem, Me.RenameFieldToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.CMSMain.Name = "ContextMenuStrip2"
        Me.CMSMain.Size = New System.Drawing.Size(208, 88)
        '
        'ExperttoExcelToolStripMenuItem
        '
        Me.ExperttoExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExperttoExcelToolStripMenuItem.Name = "ExperttoExcelToolStripMenuItem"
        Me.ExperttoExcelToolStripMenuItem.Size = New System.Drawing.Size(207, 28)
        Me.ExperttoExcelToolStripMenuItem.Text = "Export to Excel"
        '
        'RenameFieldToolStripMenuItem
        '
        Me.RenameFieldToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RenameFieldToolStripMenuItem.Name = "RenameFieldToolStripMenuItem"
        Me.RenameFieldToolStripMenuItem.Size = New System.Drawing.Size(207, 28)
        Me.RenameFieldToolStripMenuItem.Text = "Rename Field"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(207, 28)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'gvData
        '
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.Editable = False
        Me.gvData.OptionsBehavior.ReadOnly = True
        Me.gvData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1261, 640)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(112, 39)
        Me.btnRefresh.TabIndex = 9
        Me.btnRefresh.Text = "Re&fresh"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(523, 640)
        Me.btnExit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(95, 39)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "Cl&ose"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.Location = New System.Drawing.Point(420, 640)
        Me.btnCancel.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnCancel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnCancel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(95, 39)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ImageOptions.Image = CType(resources.GetObject("btnDelete.ImageOptions.Image"), System.Drawing.Image)
        Me.btnDelete.Location = New System.Drawing.Point(316, 640)
        Me.btnDelete.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnDelete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnDelete.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(95, 39)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "&Delete"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(213, 640)
        Me.btnSave.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnSave.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(95, 39)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "&Save"
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.Location = New System.Drawing.Point(111, 640)
        Me.btnEdit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnEdit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(95, 39)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.Text = "&Edit"
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.ImageOptions.Image = CType(resources.GetObject("btnAdd.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAdd.Location = New System.Drawing.Point(8, 640)
        Me.btnAdd.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnAdd.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnAdd.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(95, 39)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&New"
        '
        'Label23
        '
        Me.Label23.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.Black
        Me.Label23.Location = New System.Drawing.Point(901, 634)
        Me.Label23.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(122, 17)
        Me.Label23.TabIndex = 284
        Me.Label23.Text = "Vendor / Bill No."
        '
        'txtF_LedgerName
        '
        Me.txtF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_LedgerName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtF_LedgerName.Location = New System.Drawing.Point(905, 652)
        Me.txtF_LedgerName.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtF_LedgerName.MaxLength = 100
        Me.txtF_LedgerName.Name = "txtF_LedgerName"
        Me.txtF_LedgerName.Size = New System.Drawing.Size(173, 24)
        Me.txtF_LedgerName.TabIndex = 8
        '
        'Label26
        '
        Me.Label26.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(775, 634)
        Me.Label26.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(24, 17)
        Me.Label26.TabIndex = 283
        Me.Label26.Text = "To"
        '
        'Label28
        '
        Me.Label28.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.ForeColor = System.Drawing.Color.Black
        Me.Label28.Location = New System.Drawing.Point(641, 634)
        Me.Label28.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(44, 17)
        Me.Label28.TabIndex = 282
        Me.Label28.Text = "From"
        '
        'dtpF_To
        '
        Me.dtpF_To.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpF_To.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_To.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_To.Location = New System.Drawing.Point(775, 652)
        Me.dtpF_To.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.Size = New System.Drawing.Size(123, 24)
        Me.dtpF_To.TabIndex = 7
        '
        'dtpF_From
        '
        Me.dtpF_From.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpF_From.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_From.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_From.Location = New System.Drawing.Point(645, 652)
        Me.dtpF_From.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.Size = New System.Drawing.Size(123, 24)
        Me.dtpF_From.TabIndex = 6
        '
        'lblChId
        '
        Me.lblChId.AutoSize = True
        Me.lblChId.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.lblChId.ForeColor = System.Drawing.Color.Black
        Me.lblChId.Location = New System.Drawing.Point(589, 500)
        Me.lblChId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblChId.Name = "lblChId"
        Me.lblChId.Size = New System.Drawing.Size(64, 23)
        Me.lblChId.TabIndex = 170
        Me.lblChId.Text = "lblChId"
        Me.lblChId.Visible = False
        '
        'FrmDeliveryChallan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1381, 690)
        Me.Controls.Add(Me.lblChId)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.txtF_LedgerName)
        Me.Controls.Add(Me.Label26)
        Me.Controls.Add(Me.Label28)
        Me.Controls.Add(Me.dtpF_To)
        Me.Controls.Add(Me.dtpF_From)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMainDetail)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "FrmDeliveryChallan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Delivery Challan"
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        CType(Me.gcChallanDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSDetail.ResumeLayout(False)
        CType(Me.gvChallanDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepItemId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemSearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbLedger.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSMain.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbMainDetail As GroupBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCreditdays As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents dtpDueDate As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents dtpDocDate As DateTimePicker
    Friend WithEvents lblPurchaseAcType As Label
    Friend WithEvents cmbChType As ComboBox
    Friend WithEvents cmbLedger As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtChNo As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents dtpChDate As DateTimePicker
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcChallanDetail As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvChallanDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnSelectSO As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label23 As Label
    Friend WithEvents txtF_LedgerName As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents CMSMain As ContextMenuStrip
    Friend WithEvents ExperttoExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CMSDetail As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents txtChNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ChDetailId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ChId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SOId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Qty As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Rate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Amt As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CreatedBy As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CreatedDtm As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CreatedSysName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CreatedIP As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModifiedBy As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModifiedDtm As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModifiedSysName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModifiedIP As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents RepItemId As DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit
    Friend WithEvents RepositoryItemSearchLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SONo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lblChId As Label
    Friend WithEvents SRNo As DevExpress.XtraGrid.Columns.GridColumn
End Class
