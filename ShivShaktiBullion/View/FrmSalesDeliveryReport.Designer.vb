<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSalesDeliveryReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSalesDeliveryReport))
        Me.btnExport = New DevExpress.XtraEditors.SimpleButton()
        Me.btnPtint = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbRptType = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportToExcleToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lkpCustomerName = New DevExpress.XtraEditors.LookUpEdit()
        Me.lblCustomer = New System.Windows.Forms.Label()
        CType(Me.cmbRptType.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.lkpCustomerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.Appearance.Options.UseFont = True
        Me.btnExport.ImageOptions.Image = CType(resources.GetObject("btnExport.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExport.Location = New System.Drawing.Point(712, 28)
        Me.btnExport.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExport.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExport.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(82, 32)
        Me.btnExport.TabIndex = 4
        Me.btnExport.Text = "&Export"
        '
        'btnPtint
        '
        Me.btnPtint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPtint.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPtint.Appearance.Options.UseFont = True
        Me.btnPtint.ImageOptions.Image = CType(resources.GetObject("btnPtint.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPtint.Location = New System.Drawing.Point(800, 28)
        Me.btnPtint.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnPtint.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnPtint.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnPtint.Name = "btnPtint"
        Me.btnPtint.Size = New System.Drawing.Size(82, 32)
        Me.btnPtint.TabIndex = 5
        Me.btnPtint.Text = "&Print"
        '
        'cmbRptType
        '
        Me.cmbRptType.EnterMoveNextControl = True
        Me.cmbRptType.Location = New System.Drawing.Point(9, 36)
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
        Me.cmbRptType.Size = New System.Drawing.Size(174, 24)
        Me.cmbRptType.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(6, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 13)
        Me.Label3.TabIndex = 355
        Me.Label3.Text = "Report Type"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(197, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 16)
        Me.Label2.TabIndex = 353
        Me.Label2.Text = "From "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(331, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 16)
        Me.Label1.TabIndex = 352
        Me.Label1.Text = "To "
        '
        'dtpF_To
        '
        Me.dtpF_To.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_To.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_To.Location = New System.Drawing.Point(334, 37)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.ShowCheckBox = True
        Me.dtpF_To.Size = New System.Drawing.Size(116, 23)
        Me.dtpF_To.TabIndex = 2
        '
        'dtpF_From
        '
        Me.dtpF_From.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_From.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_From.Location = New System.Drawing.Point(200, 37)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.ShowCheckBox = True
        Me.dtpF_From.Size = New System.Drawing.Size(117, 23)
        Me.dtpF_From.TabIndex = 1
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = Global.ShivShaktiBullion.My.Resources.Resources._42a
        Me.btnRefresh.Location = New System.Drawing.Point(624, 28)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(82, 32)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.Text = "Re&fresh"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.Location = New System.Drawing.Point(9, 75)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(873, 363)
        Me.gcData.TabIndex = 349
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
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportToExcleToolStripMenuItem, Me.RenameFieldToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(154, 70)
        '
        'ExportToExcleToolStripMenuItem
        '
        Me.ExportToExcleToolStripMenuItem.Name = "ExportToExcleToolStripMenuItem"
        Me.ExportToExcleToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.ExportToExcleToolStripMenuItem.Text = "Export To Excle"
        '
        'RenameFieldToolStripMenuItem
        '
        Me.RenameFieldToolStripMenuItem.Name = "RenameFieldToolStripMenuItem"
        Me.RenameFieldToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.RenameFieldToolStripMenuItem.Text = "Rename Field"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'lkpCustomerName
        '
        Me.lkpCustomerName.EditValue = ""
        Me.lkpCustomerName.Location = New System.Drawing.Point(455, 36)
        Me.lkpCustomerName.Margin = New System.Windows.Forms.Padding(2)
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
        Me.lkpCustomerName.Size = New System.Drawing.Size(137, 24)
        Me.lkpCustomerName.TabIndex = 357
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustomer.Location = New System.Drawing.Point(455, 18)
        Me.lblCustomer.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(68, 14)
        Me.lblCustomer.TabIndex = 356
        Me.lblCustomer.Text = "Customer"
        '
        'FrmSalesDeliveryReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(894, 450)
        Me.Controls.Add(Me.lkpCustomerName)
        Me.Controls.Add(Me.lblCustomer)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.btnPtint)
        Me.Controls.Add(Me.cmbRptType)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpF_To)
        Me.Controls.Add(Me.dtpF_From)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.gcData)
        Me.Name = "FrmSalesDeliveryReport"
        Me.Text = "FrmSalesDeliveryReport"
        CType(Me.cmbRptType.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.lkpCustomerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExport As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnPtint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbRptType As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ExportToExcleToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lkpCustomerName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lblCustomer As Label
End Class
