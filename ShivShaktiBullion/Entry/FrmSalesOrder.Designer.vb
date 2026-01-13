<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSalesOrder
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSalesOrder))
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lblSOId = New System.Windows.Forms.Label()
        Me.lblTItem = New System.Windows.Forms.Label()
        Me.txtS_ItemName = New System.Windows.Forms.TextBox()
        Me.txtS_LedgerName = New System.Windows.Forms.TextBox()
        Me.lblF_LedgerName = New System.Windows.Forms.Label()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gbSales = New System.Windows.Forms.GroupBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.gcSalesQtyDetail = New DevExpress.XtraGrid.GridControl()
        Me.gvSalesQtyDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.dtpSODate = New System.Windows.Forms.DateTimePicker()
        Me.lkpCustomerName = New DevExpress.XtraEditors.LookUpEdit()
        Me.lkpItemName = New DevExpress.XtraEditors.LookUpEdit()
        Me.lblSORate = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.lblRemark = New System.Windows.Forms.Label()
        Me.txtTotalRate = New System.Windows.Forms.TextBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtSOQty = New System.Windows.Forms.TextBox()
        Me.txtSORate = New System.Windows.Forms.TextBox()
        Me.txtSONumber = New System.Windows.Forms.TextBox()
        Me.txtSONo = New System.Windows.Forms.TextBox()
        Me.lblSOQty = New System.Windows.Forms.Label()
        Me.lblSODate = New System.Windows.Forms.Label()
        Me.lblTItemId = New System.Windows.Forms.Label()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.lblSONumber = New System.Windows.Forms.Label()
        Me.lblSONo = New System.Windows.Forms.Label()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportToExcelToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbSales.SuspendLayout()
        CType(Me.gcSalesQtyDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvSalesQtyDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpCustomerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpItemName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GridView1
        '
        Me.GridView1.Name = "GridView1"
        '
        'GridView2
        '
        Me.GridView2.Name = "GridView2"
        '
        'GridView3
        '
        Me.GridView3.Name = "GridView3"
        '
        'lblSOId
        '
        Me.lblSOId.AutoSize = True
        Me.lblSOId.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSOId.Location = New System.Drawing.Point(490, 325)
        Me.lblSOId.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSOId.Name = "lblSOId"
        Me.lblSOId.Size = New System.Drawing.Size(43, 17)
        Me.lblSOId.TabIndex = 306
        Me.lblSOId.Text = "SOId"
        Me.lblSOId.Visible = False
        '
        'lblTItem
        '
        Me.lblTItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTItem.AutoSize = True
        Me.lblTItem.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTItem.ForeColor = System.Drawing.Color.Black
        Me.lblTItem.Location = New System.Drawing.Point(700, 378)
        Me.lblTItem.Name = "lblTItem"
        Me.lblTItem.Size = New System.Drawing.Size(76, 14)
        Me.lblTItem.TabIndex = 305
        Me.lblTItem.Text = "Item Name"
        '
        'txtS_ItemName
        '
        Me.txtS_ItemName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtS_ItemName.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtS_ItemName.Location = New System.Drawing.Point(775, 374)
        Me.txtS_ItemName.MaxLength = 50
        Me.txtS_ItemName.Name = "txtS_ItemName"
        Me.txtS_ItemName.Size = New System.Drawing.Size(97, 24)
        Me.txtS_ItemName.TabIndex = 7
        '
        'txtS_LedgerName
        '
        Me.txtS_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtS_LedgerName.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtS_LedgerName.Location = New System.Drawing.Point(598, 374)
        Me.txtS_LedgerName.MaxLength = 50
        Me.txtS_LedgerName.Name = "txtS_LedgerName"
        Me.txtS_LedgerName.Size = New System.Drawing.Size(97, 24)
        Me.txtS_LedgerName.TabIndex = 6
        '
        'lblF_LedgerName
        '
        Me.lblF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblF_LedgerName.AutoSize = True
        Me.lblF_LedgerName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblF_LedgerName.ForeColor = System.Drawing.Color.Black
        Me.lblF_LedgerName.Location = New System.Drawing.Point(523, 378)
        Me.lblF_LedgerName.Name = "lblF_LedgerName"
        Me.lblF_LedgerName.Size = New System.Drawing.Size(80, 14)
        Me.lblF_LedgerName.TabIndex = 304
        Me.lblF_LedgerName.Text = "Cust. Name"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.Location = New System.Drawing.Point(9, 247)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1131, 110)
        Me.gcData.TabIndex = 303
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
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        '
        'gbSales
        '
        Me.gbSales.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbSales.Controls.Add(Me.txtAddress)
        Me.gbSales.Controls.Add(Me.lblAddress)
        Me.gbSales.Controls.Add(Me.gcSalesQtyDetail)
        Me.gbSales.Controls.Add(Me.dtpSODate)
        Me.gbSales.Controls.Add(Me.lkpCustomerName)
        Me.gbSales.Controls.Add(Me.lkpItemName)
        Me.gbSales.Controls.Add(Me.lblSORate)
        Me.gbSales.Controls.Add(Me.txtRemark)
        Me.gbSales.Controls.Add(Me.lblRemark)
        Me.gbSales.Controls.Add(Me.txtTotalRate)
        Me.gbSales.Controls.Add(Me.lblTotal)
        Me.gbSales.Controls.Add(Me.txtSOQty)
        Me.gbSales.Controls.Add(Me.txtSORate)
        Me.gbSales.Controls.Add(Me.txtSONumber)
        Me.gbSales.Controls.Add(Me.txtSONo)
        Me.gbSales.Controls.Add(Me.lblSOQty)
        Me.gbSales.Controls.Add(Me.lblSODate)
        Me.gbSales.Controls.Add(Me.lblTItemId)
        Me.gbSales.Controls.Add(Me.lblCustomer)
        Me.gbSales.Controls.Add(Me.lblSONumber)
        Me.gbSales.Controls.Add(Me.lblSONo)
        Me.gbSales.Location = New System.Drawing.Point(9, 3)
        Me.gbSales.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.gbSales.Name = "gbSales"
        Me.gbSales.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.gbSales.Size = New System.Drawing.Size(1131, 238)
        Me.gbSales.TabIndex = 0
        Me.gbSales.TabStop = False
        Me.gbSales.Text = "Sales Order"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtAddress.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(86, 67)
        Me.txtAddress.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ReadOnly = True
        Me.txtAddress.Size = New System.Drawing.Size(311, 54)
        Me.txtAddress.TabIndex = 4
        Me.txtAddress.TabStop = False
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddress.Location = New System.Drawing.Point(14, 67)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(58, 14)
        Me.lblAddress.TabIndex = 297
        Me.lblAddress.Text = "Address"
        '
        'gcSalesQtyDetail
        '
        Me.gcSalesQtyDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcSalesQtyDetail.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.gcSalesQtyDetail.Location = New System.Drawing.Point(852, 13)
        Me.gcSalesQtyDetail.MainView = Me.gvSalesQtyDetail
        Me.gcSalesQtyDetail.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.gcSalesQtyDetail.Name = "gcSalesQtyDetail"
        Me.gcSalesQtyDetail.Size = New System.Drawing.Size(274, 220)
        Me.gcSalesQtyDetail.TabIndex = 296
        Me.gcSalesQtyDetail.TabStop = False
        Me.gcSalesQtyDetail.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvSalesQtyDetail})
        '
        'gvSalesQtyDetail
        '
        Me.gvSalesQtyDetail.GridControl = Me.gcSalesQtyDetail
        Me.gvSalesQtyDetail.Name = "gvSalesQtyDetail"
        Me.gvSalesQtyDetail.OptionsView.ShowGroupPanel = False
        '
        'dtpSODate
        '
        Me.dtpSODate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpSODate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpSODate.Location = New System.Drawing.Point(303, 16)
        Me.dtpSODate.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dtpSODate.Name = "dtpSODate"
        Me.dtpSODate.Size = New System.Drawing.Size(93, 22)
        Me.dtpSODate.TabIndex = 2
        '
        'lkpCustomerName
        '
        Me.lkpCustomerName.EditValue = ""
        Me.lkpCustomerName.Location = New System.Drawing.Point(86, 41)
        Me.lkpCustomerName.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.lkpCustomerName.Name = "lkpCustomerName"
        Me.lkpCustomerName.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpCustomerName.Properties.Appearance.Options.UseFont = True
        Me.lkpCustomerName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpCustomerName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.lkpCustomerName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpCustomerName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.lkpCustomerName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lkpCustomerName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.lkpCustomerName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.lkpCustomerName.Properties.NullText = ""
        Me.lkpCustomerName.Size = New System.Drawing.Size(310, 24)
        Me.lkpCustomerName.TabIndex = 3
        '
        'lkpItemName
        '
        Me.lkpItemName.Location = New System.Drawing.Point(86, 124)
        Me.lkpItemName.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.lkpItemName.Name = "lkpItemName"
        Me.lkpItemName.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.Appearance.Options.UseFont = True
        Me.lkpItemName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.lkpItemName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpItemName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.lkpItemName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lkpItemName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.lkpItemName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.lkpItemName.Properties.NullText = ""
        Me.lkpItemName.Size = New System.Drawing.Size(310, 24)
        Me.lkpItemName.TabIndex = 4
        '
        'lblSORate
        '
        Me.lblSORate.AutoSize = True
        Me.lblSORate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSORate.Location = New System.Drawing.Point(157, 154)
        Me.lblSORate.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSORate.Name = "lblSORate"
        Me.lblSORate.Size = New System.Drawing.Size(36, 14)
        Me.lblSORate.TabIndex = 295
        Me.lblSORate.Text = "Rate"
        '
        'txtRemark
        '
        Me.txtRemark.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Location = New System.Drawing.Point(86, 175)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtRemark.Multiline = True
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(311, 54)
        Me.txtRemark.TabIndex = 7
        '
        'lblRemark
        '
        Me.lblRemark.AutoSize = True
        Me.lblRemark.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemark.Location = New System.Drawing.Point(14, 175)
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
        Me.txtTotalRate.Location = New System.Drawing.Point(328, 150)
        Me.txtTotalRate.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtTotalRate.Name = "txtTotalRate"
        Me.txtTotalRate.ReadOnly = True
        Me.txtTotalRate.Size = New System.Drawing.Size(68, 22)
        Me.txtTotalRate.TabIndex = 292
        Me.txtTotalRate.TabStop = False
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(283, 153)
        Me.lblTotal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(37, 14)
        Me.lblTotal.TabIndex = 291
        Me.lblTotal.Text = "Total"
        '
        'txtSOQty
        '
        Me.txtSOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSOQty.Location = New System.Drawing.Point(86, 150)
        Me.txtSOQty.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtSOQty.Name = "txtSOQty"
        Me.txtSOQty.Size = New System.Drawing.Size(68, 22)
        Me.txtSOQty.TabIndex = 5
        '
        'txtSORate
        '
        Me.txtSORate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSORate.Location = New System.Drawing.Point(197, 150)
        Me.txtSORate.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtSORate.Name = "txtSORate"
        Me.txtSORate.Size = New System.Drawing.Size(68, 22)
        Me.txtSORate.TabIndex = 6
        '
        'txtSONumber
        '
        Me.txtSONumber.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSONumber.Location = New System.Drawing.Point(756, 19)
        Me.txtSONumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtSONumber.Name = "txtSONumber"
        Me.txtSONumber.Size = New System.Drawing.Size(68, 22)
        Me.txtSONumber.TabIndex = 1
        Me.txtSONumber.Visible = False
        '
        'txtSONo
        '
        Me.txtSONo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtSONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSONo.Location = New System.Drawing.Point(86, 16)
        Me.txtSONo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtSONo.Name = "txtSONo"
        Me.txtSONo.Size = New System.Drawing.Size(104, 22)
        Me.txtSONo.TabIndex = 0
        '
        'lblSOQty
        '
        Me.lblSOQty.AutoSize = True
        Me.lblSOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSOQty.Location = New System.Drawing.Point(14, 154)
        Me.lblSOQty.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSOQty.Name = "lblSOQty"
        Me.lblSOQty.Size = New System.Drawing.Size(61, 14)
        Me.lblSOQty.TabIndex = 5
        Me.lblSOQty.Text = "Quantity"
        '
        'lblSODate
        '
        Me.lblSODate.AutoSize = True
        Me.lblSODate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSODate.Location = New System.Drawing.Point(237, 20)
        Me.lblSODate.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSODate.Name = "lblSODate"
        Me.lblSODate.Size = New System.Drawing.Size(59, 14)
        Me.lblSODate.TabIndex = 4
        Me.lblSODate.Text = "SO Date"
        '
        'lblTItemId
        '
        Me.lblTItemId.AutoSize = True
        Me.lblTItemId.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTItemId.Location = New System.Drawing.Point(14, 128)
        Me.lblTItemId.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTItemId.Name = "lblTItemId"
        Me.lblTItemId.Size = New System.Drawing.Size(36, 14)
        Me.lblTItemId.TabIndex = 3
        Me.lblTItemId.Text = "Item"
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustomer.Location = New System.Drawing.Point(14, 46)
        Me.lblCustomer.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(68, 14)
        Me.lblCustomer.TabIndex = 2
        Me.lblCustomer.Text = "Customer"
        '
        'lblSONumber
        '
        Me.lblSONumber.AutoSize = True
        Me.lblSONumber.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSONumber.Location = New System.Drawing.Point(676, 22)
        Me.lblSONumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSONumber.Name = "lblSONumber"
        Me.lblSONumber.Size = New System.Drawing.Size(78, 14)
        Me.lblSONumber.TabIndex = 1
        Me.lblSONumber.Text = "SO Number"
        Me.lblSONumber.Visible = False
        '
        'lblSONo
        '
        Me.lblSONo.AutoSize = True
        Me.lblSONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSONo.Location = New System.Drawing.Point(14, 20)
        Me.lblSONo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSONo.Name = "lblSONo"
        Me.lblSONo.Size = New System.Drawing.Size(46, 14)
        Me.lblSONo.TabIndex = 0
        Me.lblSONo.Text = "SO No"
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportToExcelToolStripMenuItem1, Me.RenameFieldToolStripMenuItem1, Me.SaveLayoutToolStripMenuItem1})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(168, 70)
        '
        'ExportToExcelToolStripMenuItem1
        '
        Me.ExportToExcelToolStripMenuItem1.Name = "ExportToExcelToolStripMenuItem1"
        Me.ExportToExcelToolStripMenuItem1.Size = New System.Drawing.Size(167, 22)
        Me.ExportToExcelToolStripMenuItem1.Text = "Export to Excel"
        '
        'RenameFieldToolStripMenuItem1
        '
        Me.RenameFieldToolStripMenuItem1.Name = "RenameFieldToolStripMenuItem1"
        Me.RenameFieldToolStripMenuItem1.Size = New System.Drawing.Size(167, 22)
        Me.RenameFieldToolStripMenuItem1.Text = "Rename Field"
        '
        'SaveLayoutToolStripMenuItem1
        '
        Me.SaveLayoutToolStripMenuItem1.Name = "SaveLayoutToolStripMenuItem1"
        Me.SaveLayoutToolStripMenuItem1.Size = New System.Drawing.Size(167, 22)
        Me.SaveLayoutToolStripMenuItem1.Text = "Save Layout"
        '
        'dtpF_From
        '
        Me.dtpF_From.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpF_From.Location = New System.Drawing.Point(936, 363)
        Me.dtpF_From.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.Size = New System.Drawing.Size(92, 20)
        Me.dtpF_From.TabIndex = 8
        '
        'dtpF_To
        '
        Me.dtpF_To.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpF_To.Location = New System.Drawing.Point(936, 383)
        Me.dtpF_To.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.Size = New System.Drawing.Size(92, 20)
        Me.dtpF_To.TabIndex = 9
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(894, 385)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 14)
        Me.Label1.TabIndex = 309
        Me.Label1.Text = "To :"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(877, 365)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 14)
        Me.Label2.TabIndex = 310
        Me.Label2.Text = "From :"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(436, 370)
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
        Me.btnCancel.Location = New System.Drawing.Point(345, 370)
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
        Me.btnDelete.Location = New System.Drawing.Point(254, 370)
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
        Me.btnSave.Location = New System.Drawing.Point(173, 370)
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
        Me.btnEdit.Location = New System.Drawing.Point(92, 370)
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
        Me.btnAdd.Location = New System.Drawing.Point(11, 370)
        Me.btnAdd.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnAdd.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnAdd.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 32)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&New"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1050, 370)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 32)
        Me.btnRefresh.TabIndex = 10
        Me.btnRefresh.Text = "Re&fresh"
        '
        'FrmSalesOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1151, 409)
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
        Me.Controls.Add(Me.gbSales)
        Me.Controls.Add(Me.lblSOId)
        Me.Controls.Add(Me.lblTItem)
        Me.Controls.Add(Me.txtS_ItemName)
        Me.Controls.Add(Me.txtS_LedgerName)
        Me.Controls.Add(Me.lblF_LedgerName)
        Me.Controls.Add(Me.gcData)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "FrmSalesOrder"
        Me.Text = "Sales Order"
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbSales.ResumeLayout(False)
        Me.gbSales.PerformLayout()
        CType(Me.gcSalesQtyDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvSalesQtyDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpCustomerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpItemName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lblSOId As Label
    Friend WithEvents lblTItem As Label
    Friend WithEvents txtS_ItemName As TextBox
    Friend WithEvents txtS_LedgerName As TextBox
    Friend WithEvents lblF_LedgerName As Label
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gbSales As GroupBox
    Friend WithEvents dtpSODate As DateTimePicker
    Friend WithEvents lkpItemName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lblSORate As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents lblRemark As Label
    Friend WithEvents txtTotalRate As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtSOQty As TextBox
    Friend WithEvents txtSORate As TextBox
    Friend WithEvents txtSONumber As TextBox
    Friend WithEvents txtSONo As TextBox
    Friend WithEvents lblSOQty As Label
    Friend WithEvents lblSODate As Label
    Friend WithEvents lblTItemId As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents lblSONumber As Label
    Friend WithEvents lblSONo As Label
    Friend WithEvents gcSalesQtyDetail As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvSalesQtyDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lkpCustomerName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents ExportToExcelToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
End Class