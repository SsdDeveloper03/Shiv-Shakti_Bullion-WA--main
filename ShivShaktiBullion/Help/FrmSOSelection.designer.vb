<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSOSelection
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSOSelection))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtBillNo = New System.Windows.Forms.TextBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.ChkAll = New System.Windows.Forms.CheckBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gcSOData = New DevExpress.XtraGrid.GridControl()
        Me.gvSOData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.repChkIsChecked = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnApplyFIFO = New DevExpress.XtraEditors.SimpleButton()
        Me.txtTotalIssueQty = New System.Windows.Forms.TextBox()
        Me.lkpF_ItemName = New DevExpress.XtraEditors.LookUpEdit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gcSOData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvSOData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repChkIsChecked, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpF_ItemName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(322, 433)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 14)
        Me.Label1.TabIndex = 125
        Me.Label1.Text = "Item Name"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(432, 318)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 14)
        Me.Label2.TabIndex = 129
        Me.Label2.Text = "SO No"
        Me.Label2.Visible = False
        '
        'txtBillNo
        '
        Me.txtBillNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBillNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBillNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBillNo.Location = New System.Drawing.Point(486, 314)
        Me.txtBillNo.MaxLength = 50
        Me.txtBillNo.Name = "txtBillNo"
        Me.txtBillNo.Size = New System.Drawing.Size(127, 22)
        Me.txtBillNo.TabIndex = 6
        Me.txtBillNo.Visible = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = CType(resources.GetObject("btnExit.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(850, 426)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(72, 29)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "Cl&ose"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(793, 426)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(54, 29)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Ok"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'ChkAll
        '
        Me.ChkAll.AutoSize = True
        Me.ChkAll.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkAll.Location = New System.Drawing.Point(12, 431)
        Me.ChkAll.Name = "ChkAll"
        Me.ChkAll.Size = New System.Drawing.Size(82, 18)
        Me.ChkAll.TabIndex = 2
        Me.ChkAll.TabStop = False
        Me.ChkAll.Text = "Select All"
        Me.ChkAll.UseVisualStyleBackColor = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RenameColumnToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(183, 76)
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(182, 24)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(182, 24)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(182, 24)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'gcSOData
        '
        Me.gcSOData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcSOData.Location = New System.Drawing.Point(12, 12)
        Me.gcSOData.MainView = Me.gvSOData
        Me.gcSOData.Name = "gcSOData"
        Me.gcSOData.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repChkIsChecked})
        Me.gcSOData.Size = New System.Drawing.Size(910, 406)
        Me.gcSOData.TabIndex = 5
        Me.gcSOData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvSOData})
        '
        'gvSOData
        '
        Me.gvSOData.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvSOData.Appearance.FocusedCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSOData.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvSOData.Appearance.FocusedCell.Options.UseFont = True
        Me.gvSOData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSOData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvSOData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSOData.Appearance.Row.Options.UseFont = True
        Me.gvSOData.GridControl = Me.gcSOData
        Me.gvSOData.Name = "gvSOData"
        Me.gvSOData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvSOData.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvSOData.OptionsView.ShowAutoFilterRow = True
        Me.gvSOData.OptionsView.ShowFooter = True
        Me.gvSOData.OptionsView.ShowGroupPanel = False
        Me.gvSOData.OptionsView.ShowIndicator = False
        Me.gvSOData.RowHeight = 26
        '
        'repChkIsChecked
        '
        Me.repChkIsChecked.AutoHeight = False
        Me.repChkIsChecked.Caption = "Check"
        Me.repChkIsChecked.Name = "repChkIsChecked"
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(520, 433)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(57, 14)
        Me.Label3.TabIndex = 137
        Me.Label3.Text = "Add Qty"
        Me.Label3.Visible = False
        '
        'btnApplyFIFO
        '
        Me.btnApplyFIFO.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnApplyFIFO.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApplyFIFO.Appearance.Options.UseFont = True
        Me.btnApplyFIFO.ImageOptions.Image = CType(resources.GetObject("btnApplyFIFO.ImageOptions.Image"), System.Drawing.Image)
        Me.btnApplyFIFO.Location = New System.Drawing.Point(651, 426)
        Me.btnApplyFIFO.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnApplyFIFO.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnApplyFIFO.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnApplyFIFO.LookAndFeel.UseWindowsXPTheme = True
        Me.btnApplyFIFO.Name = "btnApplyFIFO"
        Me.btnApplyFIFO.Size = New System.Drawing.Size(72, 28)
        Me.btnApplyFIFO.TabIndex = 2
        Me.btnApplyFIFO.Text = "&Apply"
        '
        'txtTotalIssueQty
        '
        Me.txtTotalIssueQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTotalIssueQty.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtTotalIssueQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalIssueQty.Location = New System.Drawing.Point(584, 429)
        Me.txtTotalIssueQty.MaxLength = 50
        Me.txtTotalIssueQty.Name = "txtTotalIssueQty"
        Me.txtTotalIssueQty.Size = New System.Drawing.Size(61, 22)
        Me.txtTotalIssueQty.TabIndex = 1
        '
        'lkpF_ItemName
        '
        Me.lkpF_ItemName.EditValue = ""
        Me.lkpF_ItemName.Location = New System.Drawing.Point(404, 428)
        Me.lkpF_ItemName.Margin = New System.Windows.Forms.Padding(2)
        Me.lkpF_ItemName.Name = "lkpF_ItemName"
        Me.lkpF_ItemName.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpF_ItemName.Properties.Appearance.Options.UseFont = True
        Me.lkpF_ItemName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpF_ItemName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.lkpF_ItemName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lkpF_ItemName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.lkpF_ItemName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lkpF_ItemName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.lkpF_ItemName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.lkpF_ItemName.Properties.NullText = ""
        Me.lkpF_ItemName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.lkpF_ItemName.Size = New System.Drawing.Size(110, 24)
        Me.lkpF_ItemName.TabIndex = 0
        '
        'FrmSOSelection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnExit
        Me.ClientSize = New System.Drawing.Size(934, 461)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtBillNo)
        Me.Controls.Add(Me.lkpF_ItemName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnApplyFIFO)
        Me.Controls.Add(Me.txtTotalIssueQty)
        Me.Controls.Add(Me.gcSOData)
        Me.Controls.Add(Me.ChkAll)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSave)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSOSelection"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Order Selection"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gcSOData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvSOData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repChkIsChecked, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpF_ItemName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtBillNo As System.Windows.Forms.TextBox
    Friend WithEvents ChkAll As CheckBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gcSOData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvSOData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents repChkIsChecked As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label3 As Label
    Friend WithEvents btnApplyFIFO As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtTotalIssueQty As TextBox
    Friend WithEvents lkpF_ItemName As DevExpress.XtraEditors.LookUpEdit
End Class
