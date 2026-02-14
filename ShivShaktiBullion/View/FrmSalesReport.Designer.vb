<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSalesReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSalesReport))
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lkpCustomerName = New DevExpress.XtraEditors.LookUpEdit()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.lkpItemName = New DevExpress.XtraEditors.LookUpEdit()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbiTItemName = New System.Windows.Forms.Label()
        Me.cmbRptType = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnPtint = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExport = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.lkpCustomerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpItemName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbRptType.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = Global.ShivShaktiBullion.My.Resources.Resources._42a
        Me.btnRefresh.Location = New System.Drawing.Point(914, 25)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(109, 39)
        Me.btnRefresh.TabIndex = 319
        Me.btnRefresh.Text = "Re&fresh"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Location = New System.Drawing.Point(4, 86)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1254, 517)
        Me.gcData.TabIndex = 320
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
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportToExcelToolStripMenuItem, Me.RenameFieldToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(180, 76)
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(179, 24)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'RenameFieldToolStripMenuItem
        '
        Me.RenameFieldToolStripMenuItem.Name = "RenameFieldToolStripMenuItem"
        Me.RenameFieldToolStripMenuItem.Size = New System.Drawing.Size(179, 24)
        Me.RenameFieldToolStripMenuItem.Text = "Rename Field"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(179, 24)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout "
        '
        'lkpCustomerName
        '
        Me.lkpCustomerName.EditValue = ""
        Me.lkpCustomerName.Location = New System.Drawing.Point(636, 32)
        Me.lkpCustomerName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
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
        Me.lkpCustomerName.Size = New System.Drawing.Size(183, 28)
        Me.lkpCustomerName.TabIndex = 328
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustomer.Location = New System.Drawing.Point(636, 10)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(82, 18)
        Me.lblCustomer.TabIndex = 327
        Me.lblCustomer.Text = "Customer"
        '
        'lkpItemName
        '
        Me.lkpItemName.Location = New System.Drawing.Point(841, 32)
        Me.lkpItemName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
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
        Me.lkpItemName.Size = New System.Drawing.Size(183, 28)
        Me.lkpItemName.TabIndex = 330
        '
        'dtpF_To
        '
        Me.dtpF_To.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_To.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_To.Location = New System.Drawing.Point(449, 33)
        Me.dtpF_To.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.ShowCheckBox = True
        Me.dtpF_To.Size = New System.Drawing.Size(153, 27)
        Me.dtpF_To.TabIndex = 338
        '
        'dtpF_From
        '
        Me.dtpF_From.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_From.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_From.Location = New System.Drawing.Point(271, 33)
        Me.dtpF_From.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.ShowCheckBox = True
        Me.dtpF_From.Size = New System.Drawing.Size(155, 27)
        Me.dtpF_From.TabIndex = 337
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(267, 9)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 20)
        Me.Label2.TabIndex = 340
        Me.Label2.Text = "From "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(445, 9)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(33, 20)
        Me.Label1.TabIndex = 339
        Me.Label1.Text = "To "
        '
        'lbiTItemName
        '
        Me.lbiTItemName.AutoSize = True
        Me.lbiTItemName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbiTItemName.ForeColor = System.Drawing.Color.Black
        Me.lbiTItemName.Location = New System.Drawing.Point(837, 10)
        Me.lbiTItemName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbiTItemName.Name = "lbiTItemName"
        Me.lbiTItemName.Size = New System.Drawing.Size(92, 18)
        Me.lbiTItemName.TabIndex = 341
        Me.lbiTItemName.Text = "Item Name"
        '
        'cmbRptType
        '
        Me.cmbRptType.EnterMoveNextControl = True
        Me.cmbRptType.Location = New System.Drawing.Point(16, 32)
        Me.cmbRptType.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbRptType.Name = "cmbRptType"
        Me.cmbRptType.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbRptType.Properties.Appearance.Options.UseFont = True
        Me.cmbRptType.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbRptType.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbRptType.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbRptType.Properties.DropDownRows = 22
        Me.cmbRptType.Properties.NullText = ""
        Me.cmbRptType.Properties.PopupWidth = 450
        Me.cmbRptType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbRptType.Size = New System.Drawing.Size(232, 28)
        Me.cmbRptType.TabIndex = 344
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(12, 11)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(94, 17)
        Me.Label3.TabIndex = 345
        Me.Label3.Text = "Report Type"
        '
        'btnPtint
        '
        Me.btnPtint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPtint.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPtint.Appearance.Options.UseFont = True
        Me.btnPtint.ImageOptions.Image = CType(resources.GetObject("btnPtint.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPtint.Location = New System.Drawing.Point(1149, 25)
        Me.btnPtint.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnPtint.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnPtint.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnPtint.Margin = New System.Windows.Forms.Padding(4)
        Me.btnPtint.Name = "btnPtint"
        Me.btnPtint.Size = New System.Drawing.Size(109, 39)
        Me.btnPtint.TabIndex = 346
        Me.btnPtint.Text = "&Print"
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.Appearance.Options.UseFont = True
        Me.btnExport.ImageOptions.Image = CType(resources.GetObject("btnExport.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExport.Location = New System.Drawing.Point(1031, 25)
        Me.btnExport.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExport.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExport.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExport.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(109, 39)
        Me.btnExport.TabIndex = 347
        Me.btnExport.Text = "&Export"
        '
        'FrmSalesReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1265, 618)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.btnPtint)
        Me.Controls.Add(Me.cmbRptType)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lbiTItemName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpF_To)
        Me.Controls.Add(Me.dtpF_From)
        Me.Controls.Add(Me.lkpItemName)
        Me.Controls.Add(Me.lkpCustomerName)
        Me.Controls.Add(Me.lblCustomer)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.gcData)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmSalesReport"
        Me.Text = "SalesReport"
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.lkpCustomerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpItemName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbRptType.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lkpCustomerName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lblCustomer As Label
    Friend WithEvents lkpItemName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lbiTItemName As Label
    Friend WithEvents cmbRptType As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents btnPtint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExport As DevExpress.XtraEditors.SimpleButton
End Class
