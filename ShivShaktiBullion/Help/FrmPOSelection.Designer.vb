<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPOSelection
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPOSelection))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPONo = New System.Windows.Forms.TextBox()
        Me.ChkAll = New System.Windows.Forms.CheckBox()
        Me.repChkIsChecked = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.gvPOData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcPOData = New DevExpress.XtraGrid.GridControl()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.txtTotalIssueQty = New System.Windows.Forms.TextBox()
        Me.btnApplyFIFO = New DevExpress.XtraEditors.SimpleButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lkpF_ItemName = New DevExpress.XtraEditors.LookUpEdit()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportToExcleToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameFieldToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.repChkIsChecked, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvPOData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcPOData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lkpF_ItemName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(327, 435)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 14)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Item Name"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(372, 246)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 14)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "PO No"
        Me.Label2.Visible = False
        '
        'txtPONo
        '
        Me.txtPONo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPONo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPONo.Location = New System.Drawing.Point(424, 240)
        Me.txtPONo.Name = "txtPONo"
        Me.txtPONo.Size = New System.Drawing.Size(127, 22)
        Me.txtPONo.TabIndex = 3
        Me.txtPONo.Visible = False
        '
        'ChkAll
        '
        Me.ChkAll.AutoSize = True
        Me.ChkAll.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.ChkAll.Location = New System.Drawing.Point(12, 433)
        Me.ChkAll.Name = "ChkAll"
        Me.ChkAll.Size = New System.Drawing.Size(82, 18)
        Me.ChkAll.TabIndex = 2
        Me.ChkAll.Text = "Select All"
        '
        'repChkIsChecked
        '
        Me.repChkIsChecked.Caption = "Check"
        Me.repChkIsChecked.Name = "repChkIsChecked"
        '
        'gvPOData
        '
        Me.gvPOData.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvPOData.Appearance.FocusedCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvPOData.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvPOData.Appearance.FocusedCell.Options.UseFont = True
        Me.gvPOData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.gvPOData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvPOData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvPOData.Appearance.Row.Options.UseFont = True
        Me.gvPOData.GridControl = Me.gcPOData
        Me.gvPOData.Name = "gvPOData"
        Me.gvPOData.OptionsView.ShowAutoFilterRow = True
        Me.gvPOData.OptionsView.ShowGroupPanel = False
        Me.gvPOData.RowHeight = 26
        '
        'gcPOData
        '
        Me.gcPOData.Location = New System.Drawing.Point(12, 12)
        Me.gcPOData.MainView = Me.gvPOData
        Me.gcPOData.Name = "gcPOData"
        Me.gcPOData.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repChkIsChecked})
        Me.gcPOData.Size = New System.Drawing.Size(910, 406)
        Me.gcPOData.TabIndex = 4
        Me.gcPOData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvPOData})
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = CType(resources.GetObject("btnExit.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(850, 428)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(72, 29)
        Me.btnExit.TabIndex = 8
        Me.btnExit.Text = "Cl&ose"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(794, 428)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(54, 29)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Ok"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'txtTotalIssueQty
        '
        Me.txtTotalIssueQty.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTotalIssueQty.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtTotalIssueQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalIssueQty.Location = New System.Drawing.Point(611, 431)
        Me.txtTotalIssueQty.MaxLength = 50
        Me.txtTotalIssueQty.Name = "txtTotalIssueQty"
        Me.txtTotalIssueQty.Size = New System.Drawing.Size(61, 22)
        Me.txtTotalIssueQty.TabIndex = 1
        '
        'btnApplyFIFO
        '
        Me.btnApplyFIFO.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnApplyFIFO.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApplyFIFO.Appearance.Options.UseFont = True
        Me.btnApplyFIFO.ImageOptions.Image = CType(resources.GetObject("btnApplyFIFO.ImageOptions.Image"), System.Drawing.Image)
        Me.btnApplyFIFO.Location = New System.Drawing.Point(678, 428)
        Me.btnApplyFIFO.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnApplyFIFO.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnApplyFIFO.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnApplyFIFO.LookAndFeel.UseWindowsXPTheme = True
        Me.btnApplyFIFO.Name = "btnApplyFIFO"
        Me.btnApplyFIFO.Size = New System.Drawing.Size(72, 28)
        Me.btnApplyFIFO.TabIndex = 2
        Me.btnApplyFIFO.Text = "&Apply"
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(542, 435)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 14)
        Me.Label3.TabIndex = 134
        Me.Label3.Text = "Total Qty"
        Me.Label3.Visible = False
        '
        'lkpF_ItemName
        '
        Me.lkpF_ItemName.EditValue = ""
        Me.lkpF_ItemName.Location = New System.Drawing.Point(424, 430)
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
        Me.lkpF_ItemName.Size = New System.Drawing.Size(110, 24)
        Me.lkpF_ItemName.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportToExcleToolStripMenuItem, Me.RenameFieldToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(181, 92)
        '
        'ExportToExcleToolStripMenuItem
        '
        Me.ExportToExcleToolStripMenuItem.Name = "ExportToExcleToolStripMenuItem"
        Me.ExportToExcleToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ExportToExcleToolStripMenuItem.Text = "Export To Excle"
        '
        'RenameFieldToolStripMenuItem
        '
        Me.RenameFieldToolStripMenuItem.Name = "RenameFieldToolStripMenuItem"
        Me.RenameFieldToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.RenameFieldToolStripMenuItem.Text = "Rename Field"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'FrmPOSelection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(934, 461)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtPONo)
        Me.Controls.Add(Me.lkpF_ItemName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnApplyFIFO)
        Me.Controls.Add(Me.txtTotalIssueQty)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.gcPOData)
        Me.Controls.Add(Me.ChkAll)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPOSelection"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Purchase Order Selection"
        CType(Me.repChkIsChecked, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvPOData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcPOData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lkpF_ItemName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPONo As TextBox
    Friend WithEvents ChkAll As CheckBox
    Friend WithEvents repChkIsChecked As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents gvPOData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcPOData As DevExpress.XtraGrid.GridControl
    Friend WithEvents btnExit As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents txtTotalIssueQty As TextBox
    Friend WithEvents btnApplyFIFO As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label3 As Label
    Friend WithEvents lkpF_ItemName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ExportToExcleToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameFieldToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
End Class
