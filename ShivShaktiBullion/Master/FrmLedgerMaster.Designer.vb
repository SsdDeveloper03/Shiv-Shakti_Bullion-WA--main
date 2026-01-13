<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLedgerMaster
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLedgerMaster))
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SortByAToZToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DownloadTemplateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UploadCustomerUsingExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupByColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearGroupingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportContectListToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblLedgerId = New System.Windows.Forms.Label()
        Me.gbMainDetail = New System.Windows.Forms.GroupBox()
        Me.chkIsActive = New System.Windows.Forms.CheckBox()
        Me.txtAcContactNo = New System.Windows.Forms.TextBox()
        Me.lblAcContactNo = New System.Windows.Forms.Label()
        Me.txtCountryCode = New System.Windows.Forms.TextBox()
        Me.txtBlackListReason = New System.Windows.Forms.TextBox()
        Me.lblReason = New System.Windows.Forms.Label()
        Me.txtAge = New System.Windows.Forms.TextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.lblCustType = New System.Windows.Forms.Label()
        Me.cmbCustType = New System.Windows.Forms.ComboBox()
        Me.txtOpBal = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtPANNo = New System.Windows.Forms.TextBox()
        Me.lblTaxation = New System.Windows.Forms.Label()
        Me.cmbTaxation = New System.Windows.Forms.ComboBox()
        Me.txtGSTNo = New System.Windows.Forms.TextBox()
        Me.lblPAN = New System.Windows.Forms.Label()
        Me.lblGSTNo = New System.Windows.Forms.Label()
        Me.lblPromoSMS = New System.Windows.Forms.Label()
        Me.cmbPromoSMS = New System.Windows.Forms.ComboBox()
        Me.lbltranSMS = New System.Windows.Forms.Label()
        Me.cmbTranSMS = New System.Windows.Forms.ComboBox()
        Me.txtMobileNo2 = New System.Windows.Forms.TextBox()
        Me.lblMobile2 = New System.Windows.Forms.Label()
        Me.lblAnniDate = New System.Windows.Forms.Label()
        Me.dtpAnniDate = New System.Windows.Forms.DateTimePicker()
        Me.lblBirthDate = New System.Windows.Forms.Label()
        Me.dtpBirthDate = New System.Windows.Forms.DateTimePicker()
        Me.txtIsBlock = New System.Windows.Forms.TextBox()
        Me.lblBlackList = New System.Windows.Forms.Label()
        Me.txtFax = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtEMail = New System.Windows.Forms.TextBox()
        Me.lblEMail = New System.Windows.Forms.Label()
        Me.txtMobile = New System.Windows.Forms.TextBox()
        Me.lblMobile1 = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblPhoneNo = New System.Windows.Forms.Label()
        Me.txtPincode = New System.Windows.Forms.TextBox()
        Me.lblPincode = New System.Windows.Forms.Label()
        Me.txtCountry = New System.Windows.Forms.TextBox()
        Me.lblCountry = New System.Windows.Forms.Label()
        Me.txtState = New System.Windows.Forms.TextBox()
        Me.lblState = New System.Windows.Forms.Label()
        Me.txtCity = New System.Windows.Forms.TextBox()
        Me.lblCity = New System.Windows.Forms.Label()
        Me.txtAddress2 = New System.Windows.Forms.TextBox()
        Me.lblAddress2 = New System.Windows.Forms.Label()
        Me.txtAddress1 = New System.Windows.Forms.TextBox()
        Me.lblAddress1 = New System.Windows.Forms.Label()
        Me.txtLedgerName = New System.Windows.Forms.TextBox()
        Me.txtLedgerCode = New System.Windows.Forms.TextBox()
        Me.lblCodeName = New System.Windows.Forms.Label()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.txtF_LedgerName = New System.Windows.Forms.TextBox()
        Me.lblF_LedgerName = New System.Windows.Forms.Label()
        Me.txtF_MobileNo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.gbMainDetail.SuspendLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SortByAToZToolStripMenuItem, Me.DownloadTemplateToolStripMenuItem, Me.UploadCustomerUsingExcelToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.GroupByColumnToolStripMenuItem, Me.ClearGroupingToolStripMenuItem, Me.SaveLayoutToolStripMenuItem, Me.ExportContectListToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(342, 292)
        '
        'SortByAToZToolStripMenuItem
        '
        Me.SortByAToZToolStripMenuItem.Name = "SortByAToZToolStripMenuItem"
        Me.SortByAToZToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.SortByAToZToolStripMenuItem.Text = "Sort By A to Z"
        Me.SortByAToZToolStripMenuItem.Visible = False
        '
        'DownloadTemplateToolStripMenuItem
        '
        Me.DownloadTemplateToolStripMenuItem.Name = "DownloadTemplateToolStripMenuItem"
        Me.DownloadTemplateToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.DownloadTemplateToolStripMenuItem.Text = "Download Template"
        Me.DownloadTemplateToolStripMenuItem.Visible = False
        '
        'UploadCustomerUsingExcelToolStripMenuItem
        '
        Me.UploadCustomerUsingExcelToolStripMenuItem.Name = "UploadCustomerUsingExcelToolStripMenuItem"
        Me.UploadCustomerUsingExcelToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.UploadCustomerUsingExcelToolStripMenuItem.Text = "Upload Customer Using Excel"
        Me.UploadCustomerUsingExcelToolStripMenuItem.Visible = False
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'GroupByColumnToolStripMenuItem
        '
        Me.GroupByColumnToolStripMenuItem.Name = "GroupByColumnToolStripMenuItem"
        Me.GroupByColumnToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.GroupByColumnToolStripMenuItem.Text = "Group By Column"
        Me.GroupByColumnToolStripMenuItem.Visible = False
        '
        'ClearGroupingToolStripMenuItem
        '
        Me.ClearGroupingToolStripMenuItem.Name = "ClearGroupingToolStripMenuItem"
        Me.ClearGroupingToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.ClearGroupingToolStripMenuItem.Text = "Clear Grouping"
        Me.ClearGroupingToolStripMenuItem.Visible = False
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'ExportContectListToolStripMenuItem
        '
        Me.ExportContectListToolStripMenuItem.Name = "ExportContectListToolStripMenuItem"
        Me.ExportContectListToolStripMenuItem.Size = New System.Drawing.Size(341, 32)
        Me.ExportContectListToolStripMenuItem.Text = "Export Contact List"
        Me.ExportContectListToolStripMenuItem.Visible = False
        '
        'lblLedgerId
        '
        Me.lblLedgerId.AutoSize = True
        Me.lblLedgerId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLedgerId.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerId.Location = New System.Drawing.Point(300, 654)
        Me.lblLedgerId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLedgerId.Name = "lblLedgerId"
        Me.lblLedgerId.Size = New System.Drawing.Size(70, 17)
        Me.lblLedgerId.TabIndex = 73
        Me.lblLedgerId.Text = "LedgerId"
        Me.lblLedgerId.Visible = False
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.Controls.Add(Me.chkIsActive)
        Me.gbMainDetail.Controls.Add(Me.txtAcContactNo)
        Me.gbMainDetail.Controls.Add(Me.lblAcContactNo)
        Me.gbMainDetail.Controls.Add(Me.txtCountryCode)
        Me.gbMainDetail.Controls.Add(Me.txtBlackListReason)
        Me.gbMainDetail.Controls.Add(Me.lblReason)
        Me.gbMainDetail.Controls.Add(Me.txtAge)
        Me.gbMainDetail.Controls.Add(Me.Label28)
        Me.gbMainDetail.Controls.Add(Me.lblCustType)
        Me.gbMainDetail.Controls.Add(Me.cmbCustType)
        Me.gbMainDetail.Controls.Add(Me.txtOpBal)
        Me.gbMainDetail.Controls.Add(Me.Label26)
        Me.gbMainDetail.Controls.Add(Me.txtPANNo)
        Me.gbMainDetail.Controls.Add(Me.lblTaxation)
        Me.gbMainDetail.Controls.Add(Me.cmbTaxation)
        Me.gbMainDetail.Controls.Add(Me.txtGSTNo)
        Me.gbMainDetail.Controls.Add(Me.lblPAN)
        Me.gbMainDetail.Controls.Add(Me.lblGSTNo)
        Me.gbMainDetail.Controls.Add(Me.lblPromoSMS)
        Me.gbMainDetail.Controls.Add(Me.cmbPromoSMS)
        Me.gbMainDetail.Controls.Add(Me.lbltranSMS)
        Me.gbMainDetail.Controls.Add(Me.cmbTranSMS)
        Me.gbMainDetail.Controls.Add(Me.txtMobileNo2)
        Me.gbMainDetail.Controls.Add(Me.lblMobile2)
        Me.gbMainDetail.Controls.Add(Me.lblAnniDate)
        Me.gbMainDetail.Controls.Add(Me.dtpAnniDate)
        Me.gbMainDetail.Controls.Add(Me.lblBirthDate)
        Me.gbMainDetail.Controls.Add(Me.dtpBirthDate)
        Me.gbMainDetail.Controls.Add(Me.txtIsBlock)
        Me.gbMainDetail.Controls.Add(Me.lblBlackList)
        Me.gbMainDetail.Controls.Add(Me.txtFax)
        Me.gbMainDetail.Controls.Add(Me.Label13)
        Me.gbMainDetail.Controls.Add(Me.txtEMail)
        Me.gbMainDetail.Controls.Add(Me.lblEMail)
        Me.gbMainDetail.Controls.Add(Me.txtMobile)
        Me.gbMainDetail.Controls.Add(Me.lblMobile1)
        Me.gbMainDetail.Controls.Add(Me.txtPhone)
        Me.gbMainDetail.Controls.Add(Me.lblPhoneNo)
        Me.gbMainDetail.Controls.Add(Me.txtPincode)
        Me.gbMainDetail.Controls.Add(Me.lblPincode)
        Me.gbMainDetail.Controls.Add(Me.txtCountry)
        Me.gbMainDetail.Controls.Add(Me.lblCountry)
        Me.gbMainDetail.Controls.Add(Me.txtState)
        Me.gbMainDetail.Controls.Add(Me.lblState)
        Me.gbMainDetail.Controls.Add(Me.txtCity)
        Me.gbMainDetail.Controls.Add(Me.lblCity)
        Me.gbMainDetail.Controls.Add(Me.txtAddress2)
        Me.gbMainDetail.Controls.Add(Me.lblAddress2)
        Me.gbMainDetail.Controls.Add(Me.txtAddress1)
        Me.gbMainDetail.Controls.Add(Me.lblAddress1)
        Me.gbMainDetail.Controls.Add(Me.txtLedgerName)
        Me.gbMainDetail.Controls.Add(Me.txtLedgerCode)
        Me.gbMainDetail.Controls.Add(Me.lblCodeName)
        Me.gbMainDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbMainDetail.Location = New System.Drawing.Point(8, 4)
        Me.gbMainDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbMainDetail.Size = New System.Drawing.Size(1619, 255)
        Me.gbMainDetail.TabIndex = 9
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Ledger Details"
        '
        'chkIsActive
        '
        Me.chkIsActive.AutoSize = True
        Me.chkIsActive.Checked = True
        Me.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkIsActive.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkIsActive.Location = New System.Drawing.Point(612, 214)
        Me.chkIsActive.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkIsActive.Name = "chkIsActive"
        Me.chkIsActive.Size = New System.Drawing.Size(99, 27)
        Me.chkIsActive.TabIndex = 21
        Me.chkIsActive.TabStop = False
        Me.chkIsActive.Text = "Is Active"
        Me.chkIsActive.UseVisualStyleBackColor = True
        '
        'txtAcContactNo
        '
        Me.txtAcContactNo.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAcContactNo.Location = New System.Drawing.Point(369, 215)
        Me.txtAcContactNo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtAcContactNo.MaxLength = 100
        Me.txtAcContactNo.Name = "txtAcContactNo"
        Me.txtAcContactNo.Size = New System.Drawing.Size(155, 26)
        Me.txtAcContactNo.TabIndex = 7
        '
        'lblAcContactNo
        '
        Me.lblAcContactNo.AutoSize = True
        Me.lblAcContactNo.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAcContactNo.ForeColor = System.Drawing.Color.Black
        Me.lblAcContactNo.Location = New System.Drawing.Point(283, 220)
        Me.lblAcContactNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAcContactNo.Name = "lblAcContactNo"
        Me.lblAcContactNo.Size = New System.Drawing.Size(72, 18)
        Me.lblAcContactNo.TabIndex = 267
        Me.lblAcContactNo.Text = "Reference"
        '
        'txtCountryCode
        '
        Me.txtCountryCode.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtCountryCode.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCountryCode.Location = New System.Drawing.Point(713, 54)
        Me.txtCountryCode.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCountryCode.MaxLength = 30
        Me.txtCountryCode.Name = "txtCountryCode"
        Me.txtCountryCode.ReadOnly = True
        Me.txtCountryCode.Size = New System.Drawing.Size(45, 24)
        Me.txtCountryCode.TabIndex = 13
        Me.txtCountryCode.Tag = "Country_Customer"
        '
        'txtBlackListReason
        '
        Me.txtBlackListReason.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBlackListReason.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBlackListReason.Location = New System.Drawing.Point(820, 184)
        Me.txtBlackListReason.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtBlackListReason.MaxLength = 250
        Me.txtBlackListReason.Name = "txtBlackListReason"
        Me.txtBlackListReason.Size = New System.Drawing.Size(308, 26)
        Me.txtBlackListReason.TabIndex = 20
        Me.txtBlackListReason.TabStop = False
        '
        'lblReason
        '
        Me.lblReason.AutoSize = True
        Me.lblReason.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReason.ForeColor = System.Drawing.Color.Black
        Me.lblReason.Location = New System.Drawing.Point(749, 189)
        Me.lblReason.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblReason.Name = "lblReason"
        Me.lblReason.Size = New System.Drawing.Size(53, 18)
        Me.lblReason.TabIndex = 262
        Me.lblReason.Text = "Reason"
        '
        'txtAge
        '
        Me.txtAge.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAge.Location = New System.Drawing.Point(1453, 82)
        Me.txtAge.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtAge.MaxLength = 10
        Me.txtAge.Name = "txtAge"
        Me.txtAge.Size = New System.Drawing.Size(155, 26)
        Me.txtAge.TabIndex = 25
        Me.txtAge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAge.Visible = False
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.ForeColor = System.Drawing.Color.Black
        Me.Label28.Location = New System.Drawing.Point(1409, 87)
        Me.Label28.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(32, 18)
        Me.Label28.TabIndex = 260
        Me.Label28.Text = "Age"
        Me.Label28.Visible = False
        '
        'lblCustType
        '
        Me.lblCustType.AutoSize = True
        Me.lblCustType.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustType.Location = New System.Drawing.Point(8, 59)
        Me.lblCustType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCustType.Name = "lblCustType"
        Me.lblCustType.Size = New System.Drawing.Size(71, 18)
        Me.lblCustType.TabIndex = 256
        Me.lblCustType.Text = "Cust. Type"
        '
        'cmbCustType
        '
        Me.cmbCustType.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCustType.FormattingEnabled = True
        Me.cmbCustType.Location = New System.Drawing.Point(109, 54)
        Me.cmbCustType.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbCustType.Name = "cmbCustType"
        Me.cmbCustType.Size = New System.Drawing.Size(415, 26)
        Me.cmbCustType.TabIndex = 2
        '
        'txtOpBal
        '
        Me.txtOpBal.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpBal.Location = New System.Drawing.Point(1453, 20)
        Me.txtOpBal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtOpBal.MaxLength = 10
        Me.txtOpBal.Name = "txtOpBal"
        Me.txtOpBal.Size = New System.Drawing.Size(155, 26)
        Me.txtOpBal.TabIndex = 22
        Me.txtOpBal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtOpBal.Visible = False
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(1353, 23)
        Me.Label26.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(60, 18)
        Me.Label26.TabIndex = 186
        Me.Label26.Text = "Opn. Bal"
        Me.Label26.Visible = False
        '
        'txtPANNo
        '
        Me.txtPANNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPANNo.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPANNo.Location = New System.Drawing.Point(973, 86)
        Me.txtPANNo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtPANNo.MaxLength = 30
        Me.txtPANNo.Name = "txtPANNo"
        Me.txtPANNo.Size = New System.Drawing.Size(155, 26)
        Me.txtPANNo.TabIndex = 14
        Me.txtPANNo.Tag = "COUNTRY"
        '
        'lblTaxation
        '
        Me.lblTaxation.AutoSize = True
        Me.lblTaxation.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTaxation.Location = New System.Drawing.Point(891, 57)
        Me.lblTaxation.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTaxation.Name = "lblTaxation"
        Me.lblTaxation.Size = New System.Drawing.Size(59, 18)
        Me.lblTaxation.TabIndex = 184
        Me.lblTaxation.Text = "Taxation"
        '
        'cmbTaxation
        '
        Me.cmbTaxation.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbTaxation.FormattingEnabled = True
        Me.cmbTaxation.Location = New System.Drawing.Point(973, 54)
        Me.cmbTaxation.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbTaxation.Name = "cmbTaxation"
        Me.cmbTaxation.Size = New System.Drawing.Size(155, 26)
        Me.cmbTaxation.TabIndex = 13
        '
        'txtGSTNo
        '
        Me.txtGSTNo.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGSTNo.Location = New System.Drawing.Point(713, 88)
        Me.txtGSTNo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtGSTNo.MaxLength = 30
        Me.txtGSTNo.Name = "txtGSTNo"
        Me.txtGSTNo.Size = New System.Drawing.Size(155, 26)
        Me.txtGSTNo.TabIndex = 12
        '
        'lblPAN
        '
        Me.lblPAN.AutoSize = True
        Me.lblPAN.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPAN.ForeColor = System.Drawing.Color.Black
        Me.lblPAN.Location = New System.Drawing.Point(924, 89)
        Me.lblPAN.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPAN.Name = "lblPAN"
        Me.lblPAN.Size = New System.Drawing.Size(34, 18)
        Me.lblPAN.TabIndex = 183
        Me.lblPAN.Text = "PAN"
        '
        'lblGSTNo
        '
        Me.lblGSTNo.AutoSize = True
        Me.lblGSTNo.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGSTNo.ForeColor = System.Drawing.Color.Black
        Me.lblGSTNo.Location = New System.Drawing.Point(612, 93)
        Me.lblGSTNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGSTNo.Name = "lblGSTNo"
        Me.lblGSTNo.Size = New System.Drawing.Size(45, 18)
        Me.lblGSTNo.TabIndex = 182
        Me.lblGSTNo.Text = "GSTIN"
        '
        'lblPromoSMS
        '
        Me.lblPromoSMS.AutoSize = True
        Me.lblPromoSMS.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPromoSMS.Location = New System.Drawing.Point(872, 155)
        Me.lblPromoSMS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPromoSMS.Name = "lblPromoSMS"
        Me.lblPromoSMS.Size = New System.Drawing.Size(78, 18)
        Me.lblPromoSMS.TabIndex = 171
        Me.lblPromoSMS.Text = "Promo SMS"
        '
        'cmbPromoSMS
        '
        Me.cmbPromoSMS.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPromoSMS.FormattingEnabled = True
        Me.cmbPromoSMS.Items.AddRange(New Object() {"-", "YES", "NO"})
        Me.cmbPromoSMS.Location = New System.Drawing.Point(973, 153)
        Me.cmbPromoSMS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbPromoSMS.Name = "cmbPromoSMS"
        Me.cmbPromoSMS.Size = New System.Drawing.Size(155, 26)
        Me.cmbPromoSMS.TabIndex = 18
        '
        'lbltranSMS
        '
        Me.lbltranSMS.AutoSize = True
        Me.lbltranSMS.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltranSMS.Location = New System.Drawing.Point(612, 158)
        Me.lbltranSMS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltranSMS.Name = "lbltranSMS"
        Me.lbltranSMS.Size = New System.Drawing.Size(67, 18)
        Me.lbltranSMS.TabIndex = 169
        Me.lbltranSMS.Text = "Tran. SMS"
        '
        'cmbTranSMS
        '
        Me.cmbTranSMS.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbTranSMS.FormattingEnabled = True
        Me.cmbTranSMS.Items.AddRange(New Object() {"-", "YES", "NO"})
        Me.cmbTranSMS.Location = New System.Drawing.Point(713, 153)
        Me.cmbTranSMS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbTranSMS.Name = "cmbTranSMS"
        Me.cmbTranSMS.Size = New System.Drawing.Size(155, 26)
        Me.cmbTranSMS.TabIndex = 17
        '
        'txtMobileNo2
        '
        Me.txtMobileNo2.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMobileNo2.Location = New System.Drawing.Point(369, 86)
        Me.txtMobileNo2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMobileNo2.MaxLength = 50
        Me.txtMobileNo2.Name = "txtMobileNo2"
        Me.txtMobileNo2.Size = New System.Drawing.Size(155, 26)
        Me.txtMobileNo2.TabIndex = 4
        '
        'lblMobile2
        '
        Me.lblMobile2.AutoSize = True
        Me.lblMobile2.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMobile2.ForeColor = System.Drawing.Color.Black
        Me.lblMobile2.Location = New System.Drawing.Point(292, 92)
        Me.lblMobile2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMobile2.Name = "lblMobile2"
        Me.lblMobile2.Size = New System.Drawing.Size(62, 18)
        Me.lblMobile2.TabIndex = 147
        Me.lblMobile2.Text = "Mobile 2"
        '
        'lblAnniDate
        '
        Me.lblAnniDate.AutoSize = True
        Me.lblAnniDate.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAnniDate.ForeColor = System.Drawing.Color.Black
        Me.lblAnniDate.Location = New System.Drawing.Point(875, 122)
        Me.lblAnniDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAnniDate.Name = "lblAnniDate"
        Me.lblAnniDate.Size = New System.Drawing.Size(73, 18)
        Me.lblAnniDate.TabIndex = 145
        Me.lblAnniDate.Text = "Anni. Date"
        '
        'dtpAnniDate
        '
        Me.dtpAnniDate.Checked = False
        Me.dtpAnniDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpAnniDate.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpAnniDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpAnniDate.Location = New System.Drawing.Point(973, 120)
        Me.dtpAnniDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpAnniDate.Name = "dtpAnniDate"
        Me.dtpAnniDate.ShowCheckBox = True
        Me.dtpAnniDate.Size = New System.Drawing.Size(155, 24)
        Me.dtpAnniDate.TabIndex = 16
        '
        'lblBirthDate
        '
        Me.lblBirthDate.AutoSize = True
        Me.lblBirthDate.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBirthDate.ForeColor = System.Drawing.Color.Black
        Me.lblBirthDate.Location = New System.Drawing.Point(612, 126)
        Me.lblBirthDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblBirthDate.Name = "lblBirthDate"
        Me.lblBirthDate.Size = New System.Drawing.Size(70, 18)
        Me.lblBirthDate.TabIndex = 143
        Me.lblBirthDate.Text = "Birth Date"
        '
        'dtpBirthDate
        '
        Me.dtpBirthDate.Checked = False
        Me.dtpBirthDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpBirthDate.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBirthDate.Location = New System.Drawing.Point(713, 121)
        Me.dtpBirthDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpBirthDate.Name = "dtpBirthDate"
        Me.dtpBirthDate.ShowCheckBox = True
        Me.dtpBirthDate.Size = New System.Drawing.Size(155, 24)
        Me.dtpBirthDate.TabIndex = 15
        '
        'txtIsBlock
        '
        Me.txtIsBlock.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtIsBlock.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIsBlock.Location = New System.Drawing.Point(713, 184)
        Me.txtIsBlock.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtIsBlock.MaxLength = 1
        Me.txtIsBlock.Name = "txtIsBlock"
        Me.txtIsBlock.Size = New System.Drawing.Size(29, 26)
        Me.txtIsBlock.TabIndex = 19
        Me.txtIsBlock.TabStop = False
        '
        'lblBlackList
        '
        Me.lblBlackList.AutoSize = True
        Me.lblBlackList.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBlackList.ForeColor = System.Drawing.Color.Black
        Me.lblBlackList.Location = New System.Drawing.Point(612, 189)
        Me.lblBlackList.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblBlackList.Name = "lblBlackList"
        Me.lblBlackList.Size = New System.Drawing.Size(64, 18)
        Me.lblBlackList.TabIndex = 53
        Me.lblBlackList.Text = "Black List"
        '
        'txtFax
        '
        Me.txtFax.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFax.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFax.Location = New System.Drawing.Point(1453, 49)
        Me.txtFax.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtFax.MaxLength = 30
        Me.txtFax.Name = "txtFax"
        Me.txtFax.Size = New System.Drawing.Size(155, 26)
        Me.txtFax.TabIndex = 16
        Me.txtFax.Visible = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(1353, 54)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(65, 18)
        Me.Label13.TabIndex = 53
        Me.Label13.Text = "Grouping"
        Me.Label13.Visible = False
        '
        'txtEMail
        '
        Me.txtEMail.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEMail.Location = New System.Drawing.Point(369, 185)
        Me.txtEMail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtEMail.MaxLength = 100
        Me.txtEMail.Name = "txtEMail"
        Me.txtEMail.Size = New System.Drawing.Size(155, 26)
        Me.txtEMail.TabIndex = 8
        '
        'lblEMail
        '
        Me.lblEMail.AutoSize = True
        Me.lblEMail.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEMail.ForeColor = System.Drawing.Color.Black
        Me.lblEMail.Location = New System.Drawing.Point(296, 190)
        Me.lblEMail.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEMail.Name = "lblEMail"
        Me.lblEMail.Size = New System.Drawing.Size(57, 18)
        Me.lblEMail.TabIndex = 49
        Me.lblEMail.Text = "Email Id"
        '
        'txtMobile
        '
        Me.txtMobile.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMobile.Location = New System.Drawing.Point(109, 86)
        Me.txtMobile.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMobile.MaxLength = 50
        Me.txtMobile.Name = "txtMobile"
        Me.txtMobile.Size = New System.Drawing.Size(155, 26)
        Me.txtMobile.TabIndex = 3
        '
        'lblMobile1
        '
        Me.lblMobile1.AutoSize = True
        Me.lblMobile1.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMobile1.ForeColor = System.Drawing.Color.Black
        Me.lblMobile1.Location = New System.Drawing.Point(8, 92)
        Me.lblMobile1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMobile1.Name = "lblMobile1"
        Me.lblMobile1.Size = New System.Drawing.Size(62, 18)
        Me.lblMobile1.TabIndex = 48
        Me.lblMobile1.Text = "Mobile 1"
        '
        'txtPhone
        '
        Me.txtPhone.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhone.Location = New System.Drawing.Point(109, 215)
        Me.txtPhone.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtPhone.MaxLength = 30
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(155, 26)
        Me.txtPhone.TabIndex = 9
        '
        'lblPhoneNo
        '
        Me.lblPhoneNo.AutoSize = True
        Me.lblPhoneNo.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPhoneNo.ForeColor = System.Drawing.Color.Black
        Me.lblPhoneNo.Location = New System.Drawing.Point(8, 220)
        Me.lblPhoneNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPhoneNo.Name = "lblPhoneNo"
        Me.lblPhoneNo.Size = New System.Drawing.Size(73, 18)
        Me.lblPhoneNo.TabIndex = 47
        Me.lblPhoneNo.Text = "Phone No."
        '
        'txtPincode
        '
        Me.txtPincode.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPincode.Location = New System.Drawing.Point(109, 185)
        Me.txtPincode.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtPincode.MaxLength = 30
        Me.txtPincode.Name = "txtPincode"
        Me.txtPincode.Size = New System.Drawing.Size(155, 26)
        Me.txtPincode.TabIndex = 10
        '
        'lblPincode
        '
        Me.lblPincode.AutoSize = True
        Me.lblPincode.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPincode.ForeColor = System.Drawing.Color.Black
        Me.lblPincode.Location = New System.Drawing.Point(8, 190)
        Me.lblPincode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPincode.Name = "lblPincode"
        Me.lblPincode.Size = New System.Drawing.Size(58, 18)
        Me.lblPincode.TabIndex = 46
        Me.lblPincode.Text = "Pincode"
        '
        'txtCountry
        '
        Me.txtCountry.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtCountry.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCountry.Location = New System.Drawing.Point(768, 54)
        Me.txtCountry.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCountry.MaxLength = 30
        Me.txtCountry.Name = "txtCountry"
        Me.txtCountry.ReadOnly = True
        Me.txtCountry.Size = New System.Drawing.Size(100, 26)
        Me.txtCountry.TabIndex = 14
        Me.txtCountry.Tag = "Country_Customer"
        '
        'lblCountry
        '
        Me.lblCountry.AutoSize = True
        Me.lblCountry.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCountry.ForeColor = System.Drawing.Color.Black
        Me.lblCountry.Location = New System.Drawing.Point(612, 59)
        Me.lblCountry.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCountry.Name = "lblCountry"
        Me.lblCountry.Size = New System.Drawing.Size(57, 18)
        Me.lblCountry.TabIndex = 45
        Me.lblCountry.Text = "Country"
        '
        'txtState
        '
        Me.txtState.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtState.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtState.Location = New System.Drawing.Point(973, 21)
        Me.txtState.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtState.MaxLength = 30
        Me.txtState.Name = "txtState"
        Me.txtState.ReadOnly = True
        Me.txtState.Size = New System.Drawing.Size(155, 26)
        Me.txtState.TabIndex = 11
        Me.txtState.Tag = "State_Customer"
        '
        'lblState
        '
        Me.lblState.AutoSize = True
        Me.lblState.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblState.ForeColor = System.Drawing.Color.Black
        Me.lblState.Location = New System.Drawing.Point(913, 24)
        Me.lblState.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblState.Name = "lblState"
        Me.lblState.Size = New System.Drawing.Size(40, 18)
        Me.lblState.TabIndex = 43
        Me.lblState.Text = "State"
        '
        'txtCity
        '
        Me.txtCity.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCity.Location = New System.Drawing.Point(713, 21)
        Me.txtCity.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCity.MaxLength = 30
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Size = New System.Drawing.Size(155, 26)
        Me.txtCity.TabIndex = 11
        Me.txtCity.Tag = "CITY"
        '
        'lblCity
        '
        Me.lblCity.AutoSize = True
        Me.lblCity.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCity.ForeColor = System.Drawing.Color.Black
        Me.lblCity.Location = New System.Drawing.Point(612, 27)
        Me.lblCity.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCity.Name = "lblCity"
        Me.lblCity.Size = New System.Drawing.Size(32, 18)
        Me.lblCity.TabIndex = 39
        Me.lblCity.Text = "City"
        '
        'txtAddress2
        '
        Me.txtAddress2.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress2.Location = New System.Drawing.Point(109, 150)
        Me.txtAddress2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtAddress2.MaxLength = 100
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Size = New System.Drawing.Size(415, 26)
        Me.txtAddress2.TabIndex = 6
        '
        'lblAddress2
        '
        Me.lblAddress2.AutoSize = True
        Me.lblAddress2.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddress2.ForeColor = System.Drawing.Color.Black
        Me.lblAddress2.Location = New System.Drawing.Point(8, 155)
        Me.lblAddress2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAddress2.Name = "lblAddress2"
        Me.lblAddress2.Size = New System.Drawing.Size(68, 18)
        Me.lblAddress2.TabIndex = 37
        Me.lblAddress2.Text = "Address 2"
        '
        'txtAddress1
        '
        Me.txtAddress1.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress1.Location = New System.Drawing.Point(109, 118)
        Me.txtAddress1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtAddress1.MaxLength = 100
        Me.txtAddress1.Name = "txtAddress1"
        Me.txtAddress1.Size = New System.Drawing.Size(415, 26)
        Me.txtAddress1.TabIndex = 5
        '
        'lblAddress1
        '
        Me.lblAddress1.AutoSize = True
        Me.lblAddress1.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddress1.ForeColor = System.Drawing.Color.Black
        Me.lblAddress1.Location = New System.Drawing.Point(8, 123)
        Me.lblAddress1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAddress1.Name = "lblAddress1"
        Me.lblAddress1.Size = New System.Drawing.Size(68, 18)
        Me.lblAddress1.TabIndex = 34
        Me.lblAddress1.Text = "Address 1"
        '
        'txtLedgerName
        '
        Me.txtLedgerName.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLedgerName.Location = New System.Drawing.Point(221, 23)
        Me.txtLedgerName.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtLedgerName.MaxLength = 50
        Me.txtLedgerName.Name = "txtLedgerName"
        Me.txtLedgerName.Size = New System.Drawing.Size(303, 26)
        Me.txtLedgerName.TabIndex = 1
        '
        'txtLedgerCode
        '
        Me.txtLedgerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtLedgerCode.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLedgerCode.Location = New System.Drawing.Point(109, 23)
        Me.txtLedgerCode.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtLedgerCode.MaxLength = 10
        Me.txtLedgerCode.Name = "txtLedgerCode"
        Me.txtLedgerCode.Size = New System.Drawing.Size(105, 26)
        Me.txtLedgerCode.TabIndex = 0
        Me.txtLedgerCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblCodeName
        '
        Me.lblCodeName.AutoSize = True
        Me.lblCodeName.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodeName.ForeColor = System.Drawing.Color.Black
        Me.lblCodeName.Location = New System.Drawing.Point(8, 28)
        Me.lblCodeName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCodeName.Name = "lblCodeName"
        Me.lblCodeName.Size = New System.Drawing.Size(83, 18)
        Me.lblCodeName.TabIndex = 28
        Me.lblCodeName.Text = "Code/Name"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gcData.Location = New System.Drawing.Point(8, 266)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1619, 300)
        Me.gcData.TabIndex = 267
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
        'txtF_LedgerName
        '
        Me.txtF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_LedgerName.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtF_LedgerName.Location = New System.Drawing.Point(787, 586)
        Me.txtF_LedgerName.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtF_LedgerName.MaxLength = 50
        Me.txtF_LedgerName.Name = "txtF_LedgerName"
        Me.txtF_LedgerName.Size = New System.Drawing.Size(180, 30)
        Me.txtF_LedgerName.TabIndex = 6
        '
        'lblF_LedgerName
        '
        Me.lblF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblF_LedgerName.AutoSize = True
        Me.lblF_LedgerName.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblF_LedgerName.ForeColor = System.Drawing.Color.Black
        Me.lblF_LedgerName.Location = New System.Drawing.Point(693, 591)
        Me.lblF_LedgerName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblF_LedgerName.Name = "lblF_LedgerName"
        Me.lblF_LedgerName.Size = New System.Drawing.Size(88, 21)
        Me.lblF_LedgerName.TabIndex = 273
        Me.lblF_LedgerName.Text = "Cus. Name "
        '
        'txtF_MobileNo
        '
        Me.txtF_MobileNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_MobileNo.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtF_MobileNo.Location = New System.Drawing.Point(1061, 586)
        Me.txtF_MobileNo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtF_MobileNo.MaxLength = 50
        Me.txtF_MobileNo.Name = "txtF_MobileNo"
        Me.txtF_MobileNo.Size = New System.Drawing.Size(156, 30)
        Me.txtF_MobileNo.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(971, 591)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 21)
        Me.Label1.TabIndex = 275
        Me.Label1.Text = "Mobile No."
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(573, 581)
        Me.btnExit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(107, 39)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "Cl&ose"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.Location = New System.Drawing.Point(453, 581)
        Me.btnCancel.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnCancel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnCancel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(113, 39)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ImageOptions.Image = CType(resources.GetObject("btnDelete.ImageOptions.Image"), System.Drawing.Image)
        Me.btnDelete.Location = New System.Drawing.Point(332, 581)
        Me.btnDelete.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnDelete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnDelete.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(113, 39)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "&Delete"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(224, 581)
        Me.btnSave.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnSave.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 39)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "&Save"
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.Location = New System.Drawing.Point(116, 581)
        Me.btnEdit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnEdit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(100, 39)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.Text = "&Edit"
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.ImageOptions.Image = CType(resources.GetObject("btnAdd.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAdd.Location = New System.Drawing.Point(8, 581)
        Me.btnAdd.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnAdd.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnAdd.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(100, 39)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&New"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1507, 578)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(120, 39)
        Me.btnRefresh.TabIndex = 8
        Me.btnRefresh.Text = "Re&fresh"
        '
        'FrmLedgerMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1633, 629)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtF_MobileNo)
        Me.Controls.Add(Me.txtF_LedgerName)
        Me.Controls.Add(Me.lblF_LedgerName)
        Me.Controls.Add(Me.lblLedgerId)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMainDetail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLedgerMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ledger Master"
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblLedgerId As System.Windows.Forms.Label
    Friend WithEvents gbMainDetail As System.Windows.Forms.GroupBox
    Friend WithEvents txtEMail As System.Windows.Forms.TextBox
    Friend WithEvents lblEMail As System.Windows.Forms.Label
    Friend WithEvents txtMobile As System.Windows.Forms.TextBox
    Friend WithEvents lblMobile1 As System.Windows.Forms.Label
    Friend WithEvents txtPhone As System.Windows.Forms.TextBox
    Friend WithEvents lblPhoneNo As System.Windows.Forms.Label
    Friend WithEvents txtPincode As System.Windows.Forms.TextBox
    Friend WithEvents lblPincode As System.Windows.Forms.Label
    Friend WithEvents txtCountry As System.Windows.Forms.TextBox
    Friend WithEvents lblCountry As System.Windows.Forms.Label
    Friend WithEvents txtState As System.Windows.Forms.TextBox
    Friend WithEvents lblState As System.Windows.Forms.Label
    Friend WithEvents txtCity As System.Windows.Forms.TextBox
    Friend WithEvents lblCity As System.Windows.Forms.Label
    Friend WithEvents txtAddress2 As System.Windows.Forms.TextBox
    Friend WithEvents lblAddress2 As System.Windows.Forms.Label
    Friend WithEvents txtAddress1 As System.Windows.Forms.TextBox
    Friend WithEvents lblAddress1 As System.Windows.Forms.Label
    Friend WithEvents txtLedgerName As System.Windows.Forms.TextBox
    Friend WithEvents txtLedgerCode As System.Windows.Forms.TextBox
    Friend WithEvents lblCodeName As System.Windows.Forms.Label
    Friend WithEvents txtFax As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblAnniDate As System.Windows.Forms.Label
    Friend WithEvents dtpAnniDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblBirthDate As System.Windows.Forms.Label
    Friend WithEvents dtpBirthDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtMobileNo2 As System.Windows.Forms.TextBox
    Friend WithEvents lblMobile2 As System.Windows.Forms.Label
    Friend WithEvents lblPromoSMS As System.Windows.Forms.Label
    Friend WithEvents cmbPromoSMS As System.Windows.Forms.ComboBox
    Friend WithEvents lbltranSMS As System.Windows.Forms.Label
    Friend WithEvents cmbTranSMS As System.Windows.Forms.ComboBox
    Friend WithEvents txtPANNo As System.Windows.Forms.TextBox
    Friend WithEvents lblTaxation As System.Windows.Forms.Label
    Friend WithEvents cmbTaxation As System.Windows.Forms.ComboBox
    Friend WithEvents txtGSTNo As System.Windows.Forms.TextBox
    Friend WithEvents lblPAN As System.Windows.Forms.Label
    Friend WithEvents lblGSTNo As System.Windows.Forms.Label
    Friend WithEvents txtOpBal As System.Windows.Forms.TextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents lblCustType As System.Windows.Forms.Label
    Friend WithEvents cmbCustType As System.Windows.Forms.ComboBox
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents SortByAToZToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtAge As TextBox
    Friend WithEvents Label28 As Label
    Friend WithEvents lblReason As Label
    Friend WithEvents txtIsBlock As TextBox
    Friend WithEvents lblBlackList As Label
    Friend WithEvents txtBlackListReason As TextBox
    Friend WithEvents DownloadTemplateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UploadCustomerUsingExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtCountryCode As TextBox
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtAcContactNo As TextBox
    Friend WithEvents lblAcContactNo As Label
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupByColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearGroupingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtF_LedgerName As TextBox
    Friend WithEvents lblF_LedgerName As Label
    Friend WithEvents txtF_MobileNo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ExportContectListToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents chkIsActive As CheckBox
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
End Class