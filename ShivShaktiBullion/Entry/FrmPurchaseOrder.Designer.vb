<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPurchaseOrder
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseOrder))
        Me.gbPurchase = New System.Windows.Forms.GroupBox()
        Me.gcPurchaseQtyDetail = New DevExpress.XtraGrid.GridControl()
        Me.gvPurchaseQtyDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LayoutView1 = New DevExpress.XtraGrid.Views.Layout.LayoutView()
        Me.LayoutViewCard1 = New DevExpress.XtraGrid.Views.Layout.LayoutViewCard()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.dtpPODate = New System.Windows.Forms.DateTimePicker()
        Me.lkpVendorName = New DevExpress.XtraEditors.LookUpEdit()
        Me.lkpItemName = New DevExpress.XtraEditors.LookUpEdit()
        Me.lblPORate = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.lblRemark = New System.Windows.Forms.Label()
        Me.txtTotalRate = New System.Windows.Forms.TextBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtPOQty = New System.Windows.Forms.TextBox()
        Me.txtPORate = New System.Windows.Forms.TextBox()
        Me.txtPONumber = New System.Windows.Forms.TextBox()
        Me.txtPONo = New System.Windows.Forms.TextBox()
        Me.lblPOQty = New System.Windows.Forms.Label()
        Me.lblPODate = New System.Windows.Forms.Label()
        Me.lblTItemId = New System.Windows.Forms.Label()
        Me.lblVendor = New System.Windows.Forms.Label()
        Me.lblPONumber = New System.Windows.Forms.Label()
        Me.lblPONo = New System.Windows.Forms.Label()
        Me.lblTItem = New System.Windows.Forms.Label()
        Me.txtS_ItemName = New System.Windows.Forms.TextBox()
        Me.txtS_LedgerName = New System.Windows.Forms.TextBox()
        Me.lblF_LedgerName = New System.Windows.Forms.Label()
        Me.lblPOId = New System.Windows.Forms.Label()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.gbPurchase.SuspendLayout()
        CType(Me.gcPurchaseQtyDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvPurchaseQtyDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpVendorName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpItemName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gbPurchase
        '
        Me.gbPurchase.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbPurchase.Controls.Add(Me.gcPurchaseQtyDetail)
        Me.gbPurchase.Controls.Add(Me.lblAddress)
        Me.gbPurchase.Controls.Add(Me.txtAddress)
        Me.gbPurchase.Controls.Add(Me.dtpPODate)
        Me.gbPurchase.Controls.Add(Me.lkpVendorName)
        Me.gbPurchase.Controls.Add(Me.lkpItemName)
        Me.gbPurchase.Controls.Add(Me.lblPORate)
        Me.gbPurchase.Controls.Add(Me.txtRemark)
        Me.gbPurchase.Controls.Add(Me.lblRemark)
        Me.gbPurchase.Controls.Add(Me.txtTotalRate)
        Me.gbPurchase.Controls.Add(Me.lblTotal)
        Me.gbPurchase.Controls.Add(Me.txtPOQty)
        Me.gbPurchase.Controls.Add(Me.txtPORate)
        Me.gbPurchase.Controls.Add(Me.txtPONumber)
        Me.gbPurchase.Controls.Add(Me.txtPONo)
        Me.gbPurchase.Controls.Add(Me.lblPOQty)
        Me.gbPurchase.Controls.Add(Me.lblPODate)
        Me.gbPurchase.Controls.Add(Me.lblTItemId)
        Me.gbPurchase.Controls.Add(Me.lblVendor)
        Me.gbPurchase.Controls.Add(Me.lblPONumber)
        Me.gbPurchase.Controls.Add(Me.lblPONo)
        Me.gbPurchase.Location = New System.Drawing.Point(10, 6)
        Me.gbPurchase.Margin = New System.Windows.Forms.Padding(2)
        Me.gbPurchase.Name = "gbPurchase"
        Me.gbPurchase.Padding = New System.Windows.Forms.Padding(2)
        Me.gbPurchase.Size = New System.Drawing.Size(1196, 262)
        Me.gbPurchase.TabIndex = 11
        Me.gbPurchase.TabStop = False
        Me.gbPurchase.Text = "Purchase Order"
        '
        'gcPurchaseQtyDetail
        '
        Me.gcPurchaseQtyDetail.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcPurchaseQtyDetail.Location = New System.Drawing.Point(882, 17)
        Me.gcPurchaseQtyDetail.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcPurchaseQtyDetail.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcPurchaseQtyDetail.MainView = Me.gvPurchaseQtyDetail
        Me.gcPurchaseQtyDetail.Name = "gcPurchaseQtyDetail"
        Me.gcPurchaseQtyDetail.Size = New System.Drawing.Size(302, 219)
        Me.gcPurchaseQtyDetail.TabIndex = 308
        Me.gcPurchaseQtyDetail.TabStop = False
        Me.gcPurchaseQtyDetail.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvPurchaseQtyDetail, Me.GridView4, Me.LayoutView1})
        '
        'gvPurchaseQtyDetail
        '
        Me.gvPurchaseQtyDetail.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvPurchaseQtyDetail.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvPurchaseQtyDetail.GridControl = Me.gcPurchaseQtyDetail
        Me.gvPurchaseQtyDetail.Name = "gvPurchaseQtyDetail"
        Me.gvPurchaseQtyDetail.OptionsBehavior.Editable = False
        Me.gvPurchaseQtyDetail.OptionsBehavior.ReadOnly = True
        Me.gvPurchaseQtyDetail.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvPurchaseQtyDetail.OptionsView.ShowGroupPanel = False
        '
        'GridView4
        '
        Me.GridView4.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.GridView4.Appearance.FooterPanel.Options.UseFont = True
        Me.GridView4.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.GridView4.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView4.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.GridView4.Appearance.Row.Options.UseFont = True
        Me.GridView4.GridControl = Me.gcPurchaseQtyDetail
        Me.GridView4.Name = "GridView4"
        Me.GridView4.OptionsBehavior.Editable = False
        Me.GridView4.OptionsBehavior.ReadOnly = True
        Me.GridView4.OptionsLayout.Columns.StoreAllOptions = True
        Me.GridView4.OptionsView.ShowAutoFilterRow = True
        Me.GridView4.OptionsView.ShowFooter = True
        Me.GridView4.OptionsView.ShowGroupPanel = False
        '
        'LayoutView1
        '
        Me.LayoutView1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.LayoutView1.Appearance.HeaderPanel.Options.UseFont = True
        Me.LayoutView1.GridControl = Me.gcPurchaseQtyDetail
        Me.LayoutView1.Name = "LayoutView1"
        Me.LayoutView1.OptionsBehavior.Editable = False
        Me.LayoutView1.OptionsBehavior.ReadOnly = True
        Me.LayoutView1.OptionsLayout.Columns.StoreAllOptions = True
        Me.LayoutView1.TemplateCard = Me.LayoutViewCard1
        '
        'LayoutViewCard1
        '
        Me.LayoutViewCard1.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.AfterText
        Me.LayoutViewCard1.Name = "layoutViewTemplateCard"
        Me.LayoutViewCard1.OptionsItemText.TextToControlDistance = 4
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddress.Location = New System.Drawing.Point(20, 77)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(58, 14)
        Me.lblAddress.TabIndex = 298
        Me.lblAddress.Text = "Address"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtAddress.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(100, 77)
        Me.txtAddress.Margin = New System.Windows.Forms.Padding(2)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ReadOnly = True
        Me.txtAddress.Size = New System.Drawing.Size(327, 54)
        Me.txtAddress.TabIndex = 4
        Me.txtAddress.TabStop = False
        '
        'dtpPODate
        '
        Me.dtpPODate.CustomFormat = "dd/MM/yyyy"
        Me.dtpPODate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpPODate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpPODate.Location = New System.Drawing.Point(334, 20)
        Me.dtpPODate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpPODate.Name = "dtpPODate"
        Me.dtpPODate.Size = New System.Drawing.Size(94, 22)
        Me.dtpPODate.TabIndex = 2
        '
        'lkpVendorName
        '
        Me.lkpVendorName.Location = New System.Drawing.Point(100, 49)
        Me.lkpVendorName.Name = "lkpVendorName"
        Me.lkpVendorName.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.lkpVendorName.Properties.Appearance.Options.UseFont = True
        Me.lkpVendorName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpVendorName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.lkpVendorName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpVendorName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.lkpVendorName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lkpVendorName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.lkpVendorName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.lkpVendorName.Properties.NullText = ""
        Me.lkpVendorName.Size = New System.Drawing.Size(326, 24)
        Me.lkpVendorName.TabIndex = 3
        '
        'lkpItemName
        '
        Me.lkpItemName.EditValue = 0
        Me.lkpItemName.Location = New System.Drawing.Point(100, 136)
        Me.lkpItemName.Margin = New System.Windows.Forms.Padding(2)
        Me.lkpItemName.Name = "lkpItemName"
        Me.lkpItemName.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.lkpItemName.Properties.Appearance.Options.UseFont = True
        Me.lkpItemName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.lkpItemName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.lkpItemName.Properties.AppearanceFocused.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.AppearanceFocused.Options.UseFont = True
        Me.lkpItemName.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.lkpItemName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lkpItemName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.lkpItemName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.lkpItemName.Properties.NullText = ""
        Me.lkpItemName.Size = New System.Drawing.Size(326, 24)
        Me.lkpItemName.TabIndex = 4
        '
        'lblPORate
        '
        Me.lblPORate.AutoSize = True
        Me.lblPORate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPORate.Location = New System.Drawing.Point(172, 169)
        Me.lblPORate.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPORate.Name = "lblPORate"
        Me.lblPORate.Size = New System.Drawing.Size(36, 14)
        Me.lblPORate.TabIndex = 295
        Me.lblPORate.Text = "Rate"
        '
        'txtRemark
        '
        Me.txtRemark.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(100, 192)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(2)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(327, 54)
        Me.txtRemark.TabIndex = 7
        '
        'lblRemark
        '
        Me.lblRemark.AutoSize = True
        Me.lblRemark.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemark.Location = New System.Drawing.Point(20, 196)
        Me.lblRemark.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblRemark.Name = "lblRemark"
        Me.lblRemark.Size = New System.Drawing.Size(54, 14)
        Me.lblRemark.TabIndex = 293
        Me.lblRemark.Text = "Remark"
        '
        'txtTotalRate
        '
        Me.txtTotalRate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtTotalRate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalRate.Location = New System.Drawing.Point(334, 167)
        Me.txtTotalRate.Margin = New System.Windows.Forms.Padding(2)
        Me.txtTotalRate.Name = "txtTotalRate"
        Me.txtTotalRate.Size = New System.Drawing.Size(94, 22)
        Me.txtTotalRate.TabIndex = 292
        Me.txtTotalRate.TabStop = False
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(290, 170)
        Me.lblTotal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(37, 14)
        Me.lblTotal.TabIndex = 291
        Me.lblTotal.Text = "Total"
        '
        'txtPOQty
        '
        Me.txtPOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOQty.Location = New System.Drawing.Point(100, 166)
        Me.txtPOQty.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPOQty.Name = "txtPOQty"
        Me.txtPOQty.Size = New System.Drawing.Size(68, 22)
        Me.txtPOQty.TabIndex = 5
        '
        'txtPORate
        '
        Me.txtPORate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPORate.Location = New System.Drawing.Point(214, 166)
        Me.txtPORate.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPORate.Name = "txtPORate"
        Me.txtPORate.Size = New System.Drawing.Size(68, 22)
        Me.txtPORate.TabIndex = 6
        '
        'txtPONumber
        '
        Me.txtPONumber.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPONumber.Location = New System.Drawing.Point(593, 24)
        Me.txtPONumber.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPONumber.Name = "txtPONumber"
        Me.txtPONumber.Size = New System.Drawing.Size(68, 22)
        Me.txtPONumber.TabIndex = 1
        Me.txtPONumber.Visible = False
        '
        'txtPONo
        '
        Me.txtPONo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPONo.Location = New System.Drawing.Point(100, 21)
        Me.txtPONo.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPONo.Name = "txtPONo"
        Me.txtPONo.Size = New System.Drawing.Size(104, 22)
        Me.txtPONo.TabIndex = 0
        '
        'lblPOQty
        '
        Me.lblPOQty.AutoSize = True
        Me.lblPOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPOQty.Location = New System.Drawing.Point(20, 169)
        Me.lblPOQty.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPOQty.Name = "lblPOQty"
        Me.lblPOQty.Size = New System.Drawing.Size(61, 14)
        Me.lblPOQty.TabIndex = 5
        Me.lblPOQty.Text = "Quantity"
        '
        'lblPODate
        '
        Me.lblPODate.AutoSize = True
        Me.lblPODate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPODate.Location = New System.Drawing.Point(270, 24)
        Me.lblPODate.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPODate.Name = "lblPODate"
        Me.lblPODate.Size = New System.Drawing.Size(59, 14)
        Me.lblPODate.TabIndex = 4
        Me.lblPODate.Text = "PO Date"
        '
        'lblTItemId
        '
        Me.lblTItemId.AutoSize = True
        Me.lblTItemId.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTItemId.Location = New System.Drawing.Point(20, 142)
        Me.lblTItemId.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTItemId.Name = "lblTItemId"
        Me.lblTItemId.Size = New System.Drawing.Size(76, 14)
        Me.lblTItemId.TabIndex = 3
        Me.lblTItemId.Text = "Item Name"
        '
        'lblVendor
        '
        Me.lblVendor.AutoSize = True
        Me.lblVendor.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVendor.Location = New System.Drawing.Point(20, 54)
        Me.lblVendor.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblVendor.Name = "lblVendor"
        Me.lblVendor.Size = New System.Drawing.Size(80, 14)
        Me.lblVendor.TabIndex = 2
        Me.lblVendor.Text = "Party Name"
        '
        'lblPONumber
        '
        Me.lblPONumber.AutoSize = True
        Me.lblPONumber.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPONumber.Location = New System.Drawing.Point(512, 28)
        Me.lblPONumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPONumber.Name = "lblPONumber"
        Me.lblPONumber.Size = New System.Drawing.Size(78, 14)
        Me.lblPONumber.TabIndex = 1
        Me.lblPONumber.Text = "PO Number"
        Me.lblPONumber.Visible = False
        '
        'lblPONo
        '
        Me.lblPONo.AutoSize = True
        Me.lblPONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPONo.Location = New System.Drawing.Point(20, 24)
        Me.lblPONo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPONo.Name = "lblPONo"
        Me.lblPONo.Size = New System.Drawing.Size(46, 14)
        Me.lblPONo.TabIndex = 0
        Me.lblPONo.Text = "PO No"
        '
        'lblTItem
        '
        Me.lblTItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTItem.AutoSize = True
        Me.lblTItem.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTItem.ForeColor = System.Drawing.Color.Black
        Me.lblTItem.Location = New System.Drawing.Point(707, 534)
        Me.lblTItem.Name = "lblTItem"
        Me.lblTItem.Size = New System.Drawing.Size(72, 17)
        Me.lblTItem.TabIndex = 286
        Me.lblTItem.Text = "Item Name"
        '
        'txtS_ItemName
        '
        Me.txtS_ItemName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtS_ItemName.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtS_ItemName.Location = New System.Drawing.Point(778, 530)
        Me.txtS_ItemName.MaxLength = 50
        Me.txtS_ItemName.Name = "txtS_ItemName"
        Me.txtS_ItemName.Size = New System.Drawing.Size(80, 26)
        Me.txtS_ItemName.TabIndex = 7
        '
        'txtS_LedgerName
        '
        Me.txtS_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtS_LedgerName.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtS_LedgerName.Location = New System.Drawing.Point(611, 530)
        Me.txtS_LedgerName.MaxLength = 50
        Me.txtS_LedgerName.Name = "txtS_LedgerName"
        Me.txtS_LedgerName.Size = New System.Drawing.Size(91, 26)
        Me.txtS_LedgerName.TabIndex = 6
        '
        'lblF_LedgerName
        '
        Me.lblF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblF_LedgerName.AutoSize = True
        Me.lblF_LedgerName.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblF_LedgerName.ForeColor = System.Drawing.Color.Black
        Me.lblF_LedgerName.Location = New System.Drawing.Point(526, 534)
        Me.lblF_LedgerName.Name = "lblF_LedgerName"
        Me.lblF_LedgerName.Size = New System.Drawing.Size(85, 17)
        Me.lblF_LedgerName.TabIndex = 284
        Me.lblF_LedgerName.Text = "Vendor Name"
        '
        'lblPOId
        '
        Me.lblPOId.AutoSize = True
        Me.lblPOId.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPOId.Location = New System.Drawing.Point(538, 283)
        Me.lblPOId.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPOId.Name = "lblPOId"
        Me.lblPOId.Size = New System.Drawing.Size(35, 17)
        Me.lblPOId.TabIndex = 293
        Me.lblPOId.Text = "POId"
        Me.lblPOId.Visible = False
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportToExcelToolStripMenuItem, Me.RenameFieldToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(168, 70)
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(167, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "Export to Excel"
        '
        'RenameFieldToolStripMenuItem
        '
        Me.RenameFieldToolStripMenuItem.Name = "RenameFieldToolStripMenuItem"
        Me.RenameFieldToolStripMenuItem.Size = New System.Drawing.Size(167, 22)
        Me.RenameFieldToolStripMenuItem.Text = "Rename Field"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(167, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.Location = New System.Drawing.Point(10, 278)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1186, 237)
        Me.gcData.TabIndex = 304
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.Editable = False
        Me.gvData.OptionsBehavior.ReadOnly = True
        Me.gvData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvData.OptionsPrint.AutoWidth = False
        Me.gvData.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Full
        Me.gvData.OptionsView.ColumnAutoWidth = False
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(864, 524)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 14)
        Me.Label2.TabIndex = 314
        Me.Label2.Text = "From :"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(881, 545)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 14)
        Me.Label1.TabIndex = 313
        Me.Label1.Text = "To :"
        '
        'dtpF_To
        '
        Me.dtpF_To.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpF_To.Location = New System.Drawing.Point(923, 543)
        Me.dtpF_To.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.Size = New System.Drawing.Size(92, 20)
        Me.dtpF_To.TabIndex = 9
        '
        'dtpF_From
        '
        Me.dtpF_From.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpF_From.Location = New System.Drawing.Point(923, 523)
        Me.dtpF_From.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.Size = New System.Drawing.Size(92, 20)
        Me.dtpF_From.TabIndex = 8
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1106, 527)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 32)
        Me.btnRefresh.TabIndex = 10
        Me.btnRefresh.Text = "Re&fresh"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(436, 527)
        Me.btnExit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(80, 32)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "Cl&ose"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.Location = New System.Drawing.Point(345, 527)
        Me.btnCancel.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnCancel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnCancel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(85, 32)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ImageOptions.Image = CType(resources.GetObject("btnDelete.ImageOptions.Image"), System.Drawing.Image)
        Me.btnDelete.Location = New System.Drawing.Point(254, 527)
        Me.btnDelete.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnDelete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnDelete.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(85, 32)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "&Delete"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(173, 527)
        Me.btnSave.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnSave.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 32)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "&Save"
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.Location = New System.Drawing.Point(92, 527)
        Me.btnEdit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnEdit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(75, 32)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.Text = "&Edit"
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.ImageOptions.Image = CType(resources.GetObject("btnAdd.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAdd.Location = New System.Drawing.Point(11, 527)
        Me.btnAdd.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnAdd.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnAdd.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 32)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&New"
        '
        'FrmPurchaseOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1208, 569)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpF_To)
        Me.Controls.Add(Me.dtpF_From)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.lblPOId)
        Me.Controls.Add(Me.lblTItem)
        Me.Controls.Add(Me.txtS_ItemName)
        Me.Controls.Add(Me.txtS_LedgerName)
        Me.Controls.Add(Me.lblF_LedgerName)
        Me.Controls.Add(Me.gbPurchase)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FrmPurchaseOrder"
        Me.Text = "Purchase Order"
        Me.gbPurchase.ResumeLayout(False)
        Me.gbPurchase.PerformLayout()
        CType(Me.gcPurchaseQtyDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvPurchaseQtyDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpVendorName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpItemName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbPurchase As GroupBox
    Friend WithEvents lblTItem As Label
    Friend WithEvents txtS_ItemName As TextBox
    Friend WithEvents txtS_LedgerName As TextBox
    Friend WithEvents lblF_LedgerName As Label
    Friend WithEvents lblVendor As Label
    Friend WithEvents lblPONumber As Label
    Friend WithEvents lblPONo As Label
    Friend WithEvents lblPOQty As Label
    Friend WithEvents lblPODate As Label
    Friend WithEvents lblTItemId As Label
    Friend WithEvents txtPONo As TextBox
    Friend WithEvents txtPONumber As TextBox
    Friend WithEvents txtPOQty As TextBox
    Friend WithEvents txtPORate As TextBox
    Friend WithEvents txtTotalRate As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblRemark As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents lblPORate As Label
    Friend WithEvents lblPOId As Label
    Friend WithEvents lkpItemName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents dtpPODate As DateTimePicker
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents lkpVendorName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gcPurchaseQtyDetail As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvPurchaseQtyDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LayoutView1 As DevExpress.XtraGrid.Views.Layout.LayoutView
    Friend WithEvents LayoutViewCard1 As DevExpress.XtraGrid.Views.Layout.LayoutViewCard
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
End Class