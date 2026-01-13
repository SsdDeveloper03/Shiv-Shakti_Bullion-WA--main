<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmHelpMapping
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmHelpMapping))
        Me.gbMapping = New System.Windows.Forms.GroupBox()
        Me.txtSOQty = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtItemName = New System.Windows.Forms.TextBox()
        Me.txtPartyName = New System.Windows.Forms.TextBox()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.txtMQty = New System.Windows.Forms.TextBox()
        Me.lblMapQty = New System.Windows.Forms.Label()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.lblPORate = New System.Windows.Forms.Label()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.txtTotalRate = New System.Windows.Forms.TextBox()
        Me.dtpMDate = New System.Windows.Forms.DateTimePicker()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblMDate = New System.Windows.Forms.Label()
        Me.txtPOQty = New System.Windows.Forms.TextBox()
        Me.txtPONo = New System.Windows.Forms.TextBox()
        Me.lblPOQty = New System.Windows.Forms.Label()
        Me.lblTItemId = New System.Windows.Forms.Label()
        Me.txtPORate = New System.Windows.Forms.TextBox()
        Me.lblPONo = New System.Windows.Forms.Label()
        Me.lblVendor = New System.Windows.Forms.Label()
        Me.dtpSODate = New System.Windows.Forms.DateTimePicker()
        Me.lblSODate = New System.Windows.Forms.Label()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gbMapping.SuspendLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gbMapping
        '
        Me.gbMapping.Controls.Add(Me.txtSOQty)
        Me.gbMapping.Controls.Add(Me.Label1)
        Me.gbMapping.Controls.Add(Me.txtItemName)
        Me.gbMapping.Controls.Add(Me.txtPartyName)
        Me.gbMapping.Controls.Add(Me.btnRefresh)
        Me.gbMapping.Controls.Add(Me.txtMQty)
        Me.gbMapping.Controls.Add(Me.lblMapQty)
        Me.gbMapping.Controls.Add(Me.btnExit)
        Me.gbMapping.Controls.Add(Me.lblPORate)
        Me.gbMapping.Controls.Add(Me.btnSave)
        Me.gbMapping.Controls.Add(Me.txtTotalRate)
        Me.gbMapping.Controls.Add(Me.dtpMDate)
        Me.gbMapping.Controls.Add(Me.lblTotal)
        Me.gbMapping.Controls.Add(Me.lblMDate)
        Me.gbMapping.Controls.Add(Me.txtPOQty)
        Me.gbMapping.Controls.Add(Me.txtPONo)
        Me.gbMapping.Controls.Add(Me.lblPOQty)
        Me.gbMapping.Controls.Add(Me.lblTItemId)
        Me.gbMapping.Controls.Add(Me.txtPORate)
        Me.gbMapping.Controls.Add(Me.lblPONo)
        Me.gbMapping.Controls.Add(Me.lblVendor)
        Me.gbMapping.Location = New System.Drawing.Point(9, 3)
        Me.gbMapping.Margin = New System.Windows.Forms.Padding(4)
        Me.gbMapping.Name = "gbMapping"
        Me.gbMapping.Padding = New System.Windows.Forms.Padding(4)
        Me.gbMapping.Size = New System.Drawing.Size(1049, 127)
        Me.gbMapping.TabIndex = 0
        Me.gbMapping.TabStop = False
        Me.gbMapping.Text = "Mapping"
        '
        'txtSOQty
        '
        Me.txtSOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSOQty.Location = New System.Drawing.Point(657, 88)
        Me.txtSOQty.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSOQty.Name = "txtSOQty"
        Me.txtSOQty.ReadOnly = True
        Me.txtSOQty.Size = New System.Drawing.Size(70, 26)
        Me.txtSOQty.TabIndex = 313
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(571, 93)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 18)
        Me.Label1.TabIndex = 314
        Me.Label1.Text = "Sales Qty"
        '
        'txtItemName
        '
        Me.txtItemName.Location = New System.Drawing.Point(365, 56)
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.ReadOnly = True
        Me.txtItemName.Size = New System.Drawing.Size(237, 22)
        Me.txtItemName.TabIndex = 312
        '
        'txtPartyName
        '
        Me.txtPartyName.Location = New System.Drawing.Point(365, 24)
        Me.txtPartyName.Name = "txtPartyName"
        Me.txtPartyName.Size = New System.Drawing.Size(237, 22)
        Me.txtPartyName.TabIndex = 311
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.btnRefresh.Appearance.BackColor2 = System.Drawing.Color.Transparent
        Me.btnRefresh.Appearance.BorderColor = System.Drawing.Color.Transparent
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Image = CType(resources.GetObject("btnRefresh.Appearance.Image"), System.Drawing.Image)
        Me.btnRefresh.Appearance.Options.UseBackColor = True
        Me.btnRefresh.Appearance.Options.UseBorderColor = True
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.Appearance.Options.UseImage = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(967, 17)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(25, 25)
        Me.btnRefresh.TabIndex = 310
        '
        'txtMQty
        '
        Me.txtMQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMQty.Location = New System.Drawing.Point(810, 56)
        Me.txtMQty.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMQty.Name = "txtMQty"
        Me.txtMQty.Size = New System.Drawing.Size(93, 26)
        Me.txtMQty.TabIndex = 309
        '
        'lblMapQty
        '
        Me.lblMapQty.AutoSize = True
        Me.lblMapQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMapQty.Location = New System.Drawing.Point(734, 61)
        Me.lblMapQty.Name = "lblMapQty"
        Me.lblMapQty.Size = New System.Drawing.Size(66, 18)
        Me.lblMapQty.TabIndex = 308
        Me.lblMapQty.Text = "MapQty"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.Location = New System.Drawing.Point(967, 86)
        Me.btnExit.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnExit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnExit.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(69, 28)
        Me.btnExit.TabIndex = 309
        Me.btnExit.Text = "Cl&ose"
        '
        'lblPORate
        '
        Me.lblPORate.AutoSize = True
        Me.lblPORate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPORate.Location = New System.Drawing.Point(608, 25)
        Me.lblPORate.Name = "lblPORate"
        Me.lblPORate.Size = New System.Drawing.Size(42, 18)
        Me.lblPORate.TabIndex = 307
        Me.lblPORate.Text = "Rate"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.Location = New System.Drawing.Point(967, 50)
        Me.btnSave.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnSave.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(69, 28)
        Me.btnSave.TabIndex = 307
        Me.btnSave.Text = "&Save"
        '
        'txtTotalRate
        '
        Me.txtTotalRate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtTotalRate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalRate.Location = New System.Drawing.Point(810, 20)
        Me.txtTotalRate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTotalRate.Name = "txtTotalRate"
        Me.txtTotalRate.ReadOnly = True
        Me.txtTotalRate.Size = New System.Drawing.Size(93, 26)
        Me.txtTotalRate.TabIndex = 306
        Me.txtTotalRate.TabStop = False
        '
        'dtpMDate
        '
        Me.dtpMDate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpMDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpMDate.Location = New System.Drawing.Point(129, 54)
        Me.dtpMDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpMDate.Name = "dtpMDate"
        Me.dtpMDate.Size = New System.Drawing.Size(123, 26)
        Me.dtpMDate.TabIndex = 5
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(757, 25)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(43, 18)
        Me.lblTotal.TabIndex = 305
        Me.lblTotal.Text = "Total"
        '
        'lblMDate
        '
        Me.lblMDate.AutoSize = True
        Me.lblMDate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMDate.Location = New System.Drawing.Point(7, 58)
        Me.lblMDate.Name = "lblMDate"
        Me.lblMDate.Size = New System.Drawing.Size(109, 18)
        Me.lblMDate.TabIndex = 6
        Me.lblMDate.Text = "Mapping Date"
        '
        'txtPOQty
        '
        Me.txtPOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOQty.Location = New System.Drawing.Point(657, 56)
        Me.txtPOQty.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtPOQty.Name = "txtPOQty"
        Me.txtPOQty.ReadOnly = True
        Me.txtPOQty.Size = New System.Drawing.Size(70, 26)
        Me.txtPOQty.TabIndex = 302
        '
        'txtPONo
        '
        Me.txtPONo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPONo.Location = New System.Drawing.Point(129, 20)
        Me.txtPONo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtPONo.Name = "txtPONo"
        Me.txtPONo.Size = New System.Drawing.Size(123, 26)
        Me.txtPONo.TabIndex = 296
        '
        'lblPOQty
        '
        Me.lblPOQty.AutoSize = True
        Me.lblPOQty.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPOQty.Location = New System.Drawing.Point(615, 61)
        Me.lblPOQty.Name = "lblPOQty"
        Me.lblPOQty.Size = New System.Drawing.Size(35, 18)
        Me.lblPOQty.TabIndex = 303
        Me.lblPOQty.Text = "Qty"
        '
        'lblTItemId
        '
        Me.lblTItemId.AutoSize = True
        Me.lblTItemId.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTItemId.Location = New System.Drawing.Point(263, 58)
        Me.lblTItemId.Name = "lblTItemId"
        Me.lblTItemId.Size = New System.Drawing.Size(92, 18)
        Me.lblTItemId.TabIndex = 300
        Me.lblTItemId.Text = "Item Name"
        '
        'txtPORate
        '
        Me.txtPORate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPORate.Location = New System.Drawing.Point(657, 20)
        Me.txtPORate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtPORate.Name = "txtPORate"
        Me.txtPORate.ReadOnly = True
        Me.txtPORate.Size = New System.Drawing.Size(72, 26)
        Me.txtPORate.TabIndex = 304
        '
        'lblPONo
        '
        Me.lblPONo.AutoSize = True
        Me.lblPONo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPONo.Location = New System.Drawing.Point(7, 25)
        Me.lblPONo.Name = "lblPONo"
        Me.lblPONo.Size = New System.Drawing.Size(55, 18)
        Me.lblPONo.TabIndex = 297
        Me.lblPONo.Text = "PO No"
        '
        'lblVendor
        '
        Me.lblVendor.AutoSize = True
        Me.lblVendor.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVendor.Location = New System.Drawing.Point(263, 28)
        Me.lblVendor.Name = "lblVendor"
        Me.lblVendor.Size = New System.Drawing.Size(96, 18)
        Me.lblVendor.TabIndex = 298
        Me.lblVendor.Text = "Party Name"
        '
        'dtpSODate
        '
        Me.dtpSODate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpSODate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpSODate.Location = New System.Drawing.Point(3, -335)
        Me.dtpSODate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpSODate.Name = "dtpSODate"
        Me.dtpSODate.Size = New System.Drawing.Size(123, 26)
        Me.dtpSODate.TabIndex = 306
        '
        'lblSODate
        '
        Me.lblSODate.AutoSize = True
        Me.lblSODate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSODate.Location = New System.Drawing.Point(-85, -330)
        Me.lblSODate.Name = "lblSODate"
        Me.lblSODate.Size = New System.Drawing.Size(70, 18)
        Me.lblSODate.TabIndex = 308
        Me.lblSODate.Text = "SO Date"
        '
        'gcData
        '
        Me.gcData.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.Location = New System.Drawing.Point(9, 138)
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1049, 404)
        Me.gcData.TabIndex = 309
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.GridControl = Me.gcData
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        '
        'FrmHelpMapping
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1067, 554)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.dtpSODate)
        Me.Controls.Add(Me.lblSODate)
        Me.Controls.Add(Me.gbMapping)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmHelpMapping"
        Me.Text = "HelpMapping"
        Me.gbMapping.ResumeLayout(False)
        Me.gbMapping.PerformLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbMapping As GroupBox
    Friend WithEvents dtpMDate As DateTimePicker
    Friend WithEvents lblMDate As Label
    Friend WithEvents lblPORate As Label
    Friend WithEvents txtTotalRate As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtPOQty As TextBox
    Friend WithEvents txtPONo As TextBox
    Friend WithEvents lblPOQty As Label
    Friend WithEvents lblTItemId As Label
    Friend WithEvents txtPORate As TextBox
    Friend WithEvents lblPONo As Label
    Friend WithEvents lblVendor As Label
    Friend WithEvents txtMQty As TextBox
    Friend WithEvents lblMapQty As Label


    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents dtpSODate As DateTimePicker
    Friend WithEvents lblSODate As Label
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents txtPartyName As TextBox
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents txtSOQty As TextBox
    Friend WithEvents Label1 As Label
End Class