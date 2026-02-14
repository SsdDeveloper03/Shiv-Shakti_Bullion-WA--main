Imports ShivShaktiBullion.Bullion.DB
Public Class FrmMDIMain

#Region "Declaration"
    Dim sql_query As String
    Dim obj As New DBManager
    Dim _cmbFinYrIndx, _CmbCNameIndx As Integer

#End Region

#Region "Methods"

    Private Sub FrmMDIMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        M_BranchIdList = obj.ScalarExecute("select branchidlist from tbl_tranuserwisebranchidlist where trantype = 'challan' and userid = " & loggedUserId)
        loadMenuItems("master", MastersToolStripMenuItem)
        loadMenuItems("entry", EntryToolStripMenuItem)
        loadMenuItems("view", ViewToolStripMenuItem)
        loadMenuItems("reports", ReportsToolStripMenuItem)
        loadMenuItems("utility", UtilityToolStripMenuItem)
        loadMenuItems("mapping", MappingToolStripMenuItem)

        M_loadCompanyMaster()
        M_loadCompanyMaster()
        M_loadGloabalParameters(0)
        loadFinYrMaster()
        loadLedgerMaster()
        comboFill(cmbCName, "Select CId,CName from tbl_CompanyMaster")
        comboFill(cmbFinYr, "Select FinYrId,YrText,FinYrFrom,FinYrto from tbl_FinancialYearMaster ORDER BY FinYrFrom DESC")

        cmbFinYr.SelectedIndex = 0
        cmbCName.SelectedIndex = 0
        M_YrStart = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrFrom")
        M_YrEnd = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrTo")
        M_loadUserRights()
    End Sub

    Public Sub loadMenuItems(ByVal _menuName As String, ByVal _menuItem As ToolStripMenuItem)
        'Dim dsDashboard As New Data.DataSet
        'dsDashboard.Clear()
        'sql_query = "Select * From View_UserRightsDashboard Where UserId = " & loggedUserId & " And UserRightsId <> 0 And MenuName = '" & _menuName & "' Order By MenuSrNo"
        'obj.LoadData(sql_query, dsDashboard)
        'For i As Integer = 0 To dsDashboard.Tables(0).Rows.Count - 1
        '    If dsDashboard.Tables(0).Rows(i)("AllowAccess") = True Then
        '        _menuItem.DropDownItems.Item(dsDashboard.Tables(0).Rows(i)("MenuSrNo")).Visible = True
        '    Else
        '        _menuItem.DropDownItems.Item(dsDashboard.Tables(0).Rows(i)("MenuSrNo")).Visible = False
        '    End If
        'Next
        Dim tmpMenuItemVisible As Boolean = False

        M_dsDashboard.Clear()
        sql_query = "Select * From View_UserRightsDashboard Where UserId = " & loggedUserId & " And UserRightsId <> 0 And MenuName = '" & _menuName & "' Order By MenuSrNo"
        obj.LoadData(sql_query, M_dsDashboard)
        For i As Integer = 0 To M_dsDashboard.Tables(0).Rows.Count - 1
            If M_dsDashboard.Tables(0).Rows(i)("AllowAccess") = True Then
                _menuItem.DropDownItems.Item(M_dsDashboard.Tables(0).Rows(i)("MenuSrNo")).Visible = True
                tmpMenuItemVisible = True

                If M_dsDashboard.Tables(0).Rows(i)("MenuText") = M_dsDashboard.Tables(0).Rows(i)("FormViewName") Then

                Else
                    _menuItem.DropDownItems.Item(M_dsDashboard.Tables(0).Rows(i)("MenuSrNo")).Text = M_dsDashboard.Tables(0).Rows(i)("MenuText")
                End If
            Else
                _menuItem.DropDownItems.Item(M_dsDashboard.Tables(0).Rows(i)("MenuSrNo")).Visible = False
            End If
        Next
        _menuItem.Visible = tmpMenuItemVisible
    End Sub
    Public Sub setBGIMG()
        Try
            Me.BackgroundImage = Image.FromFile(obj.ScalarExecute("Select MiscName From Tbl_MiscMaster Where MiscType = 'BGIMG'"))
            'Me.BackgroundImage = Image.FromFile(Application.StartupPath & "\bgImg.jpg")
            Select Case M_BgImgLayout
                Case "None"
                    Me.BackgroundImageLayout = ImageLayout.None
                    Exit Select
                Case "Center"
                    Me.BackgroundImageLayout = ImageLayout.Center
                    Exit Select
                Case "Stretch"
                    Me.BackgroundImageLayout = ImageLayout.Stretch
                    Exit Select
                Case "Tile"
                    Me.BackgroundImageLayout = ImageLayout.Tile
                    Exit Select
                Case "Zoom"
                    Me.BackgroundImageLayout = ImageLayout.Zoom
                    Exit Select
            End Select

        Catch ex As Exception

        End Try
    End Sub


    Public Sub reloadUserRights()
        loadMenuItems("Master", MastersToolStripMenuItem)
        loadMenuItems("Entry", EntryToolStripMenuItem)
        loadMenuItems("View", ViewToolStripMenuItem)
        loadMenuItems("Reports", ReportsToolStripMenuItem)
        loadMenuItems("Utility", UtilityToolStripMenuItem)
        loadMenuItems("Mapping", MappingToolStripMenuItem)


        M_loadUserRights()

        If M_BgImg <> "Default" Then
            setBGIMG()
        End If

        MsgBox("User Rights Loaded Successfully...", MsgBoxStyle.Information)
    End Sub

#End Region

    Private Sub XtraTabbedMdiManager1_PageAdded(sender As System.Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs) Handles XtraTabbedMdiManager1.PageAdded
        pnlHome.Visible = False
    End Sub

    Private Sub XtraTabbedMdiManager1_PageRemoved(sender As System.Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs) Handles XtraTabbedMdiManager1.PageRemoved
        If XtraTabbedMdiManager1.Pages.Count = 0 Then
            pnlHome.Visible = True
        End If
    End Sub

    Private Sub FrmMDIMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim dr As DialogResult
        'dr = MsgBox("Sure To Exit ?", MsgBoxStyle.YesNo, M_TitleBarText)
        dr = MsgBox("Sure To Exit ?", MsgBoxStyle.YesNo, "Sunrise Billing & Accounting Software")
        If dr = Windows.Forms.DialogResult.Yes Then
            'Update_Audit_Session()
            End
        Else
            e.Cancel = True
        End If
    End Sub

    Public Sub comboFill(ByVal cmb As System.Windows.Forms.ComboBox, ByVal sql As String)
        Dim dsCmb As New Data.DataSet
        dsCmb.Clear()
        sql_query = sql
        obj.LoadData(sql_query, dsCmb)
        'obj.LoadData(sql_query, ds)
        cmb.DataSource = dsCmb.Tables(0).DefaultView
        cmb.ValueMember = dsCmb.Tables(0).Columns(0).ToString
        cmb.DisplayMember = dsCmb.Tables(0).Columns(1).ToString
        dsCmb.Dispose()
    End Sub

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        For Each frm As Form In Me.MdiChildren
            frm.Close()
        Next
        pnlHome.Visible = True
    End Sub

    Private Sub ItemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ItemToolStripMenuItem.Click
        FrmItemMaster.MdiParent = Me
        FrmItemMaster.Show()
        FrmItemMaster.Activate()
    End Sub

    Private Sub UserMasterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserMasterToolStripMenuItem.Click
        FrmUserMaster.MdiParent = Me
        FrmUserMaster.Show()
        FrmUserMaster.Activate()
    End Sub

    Private Sub LedgerMasterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LedgerMasterToolStripMenuItem.Click
        FrmLedgerMaster.MdiParent = Me
        FrmLedgerMaster.Show()
        FrmLedgerMaster.Activate()
    End Sub

    Private Sub BusinessProfileMasterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BusinessProfileMasterToolStripMenuItem.Click
        FrmBusinessInfoMaster.MdiParent = Me
        FrmBusinessInfoMaster.Show()
        FrmBusinessInfoMaster.Activate()
    End Sub

    Private Sub PurchaseOrderEntryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseOrderEntryToolStripMenuItem.Click
        FrmPurchaseOrder.MdiParent = Me
        FrmPurchaseOrder.Show()
        FrmPurchaseOrder.Activate()
    End Sub

    Private Sub SalesEntryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesOrderToolStripMenuItem.Click
        FrmSalesOrder.MdiParent = Me
        FrmSalesOrder.Show()
        FrmSalesOrder.Activate()
    End Sub

    Private Sub MappingEntryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles MappingEntryToolStripMenuItem1.Click
        FrmPurchaseOrderMapping.MdiParent = Me
        FrmPurchaseOrderMapping.Show()
        FrmPurchaseOrderMapping.Activate()
    End Sub



    Private Sub SalesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesToolStripMenuItem.Click
        FrmSalesOrder.MdiParent = Me
        FrmSalesOrder.Show()
        FrmSalesOrder.Activate()
    End Sub

    Private Sub PurchesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchesToolStripMenuItem.Click
        FrmPurchaseOrder.MdiParent = Me
        FrmPurchaseOrder.Show()
        FrmPurchaseOrder.Activate()
    End Sub

    Private Sub IteamMasterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IteamMasterToolStripMenuItem.Click
        FrmItemMaster.MdiParent = Me
        FrmItemMaster.Show()
        FrmItemMaster.Activate()
    End Sub

    Private Sub LedgerMasterToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles LedgerMasterToolStripMenuItem1.Click
        FrmLedgerMaster.MdiParent = Me
        FrmLedgerMaster.Show()
        FrmLedgerMaster.Activate()
    End Sub

    Private Sub cmbLanguage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLanguage.SelectedIndexChanged
        M_Language = cmbLanguage.Text
    End Sub

    Public Sub loadFinYrMaster()
        M_dsFinYr.Clear()
        obj.LoadData("Select FinYrId,YrText,FinYrFrom,FinYrto from tbl_FinancialYearMaster ORDER BY FinYrFrom DESC ", M_dsFinYr)
    End Sub

    Private Sub cmbFinYr_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbFinYr.Enter, cmbCName.Enter
        _cmbFinYrIndx = cmbFinYr.SelectedIndex
        _CmbCNameIndx = cmbCName.SelectedIndex
        sender.DroppedDown = True
    End Sub

    Private Sub SalesReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportToolStripMenuItem.Click
        FrmSalesReport.MdiParent = Me
        FrmSalesReport.Show()
        FrmSalesReport.Activate()
    End Sub

    Private Sub PurchaseReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseReportToolStripMenuItem.Click
        FrmPurchesReport.MdiParent = Me
        FrmPurchesReport.Show()
        FrmPurchesReport.Activate()
    End Sub

    Private Sub SalesInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesInvoiceToolStripMenuItem.Click
        FrmSODeliveryChallan.MdiParent = Me
        FrmSODeliveryChallan.Show()
        FrmSODeliveryChallan.Activate()
    End Sub

    Private Sub PurchesDeliveryChallanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseDeliveryChallanToolStripMenuItem.Click
        FrmPODeliveryChallan.MdiParent = Me
        FrmPODeliveryChallan.Show()
        FrmPODeliveryChallan.Activate()
    End Sub

    Private Sub MappingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MappingToolStripMenuItem.Click
        FrmMapping.MdiParent = Me
        FrmMapping.Show()
        FrmMapping.Activate()
    End Sub

    Private Sub SalesDeliveryChallanReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesDeliveryChallanReportToolStripMenuItem.Click
        FrmSalesDeliveryReport.MdiParent = Me
        FrmSalesDeliveryReport.Show()
        FrmSalesDeliveryReport.Activate()

    End Sub

    Private Sub PurchesToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PurchesToolStripMenuItem1.Click
        FrmPurchesDeliveryReport.MdiParent = Me
        FrmPurchesDeliveryReport.Show()
        FrmPurchesDeliveryReport.Activate()
    End Sub

    Private Sub cmbFinYr_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbFinYr.SelectedIndexChanged, cmbCName.SelectedIndexChanged
        Try
            If Me.MdiChildren.Length = 0 Then
                M_YrStart = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrFrom")
                M_YrEnd = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrto")
                M_YrStartWH = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrFrom_WH")
                M_YrEndWH = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrTo_WH")
                M_loadGloabalParameters(cmbCName.SelectedIndex)
                M_LoadSettings()


            Else
                Dim dr As DialogResult
                dr = MsgBox("Sure To Close forms ?", MsgBoxStyle.YesNo)
                If dr = Windows.Forms.DialogResult.Yes Then
                    For Each aform As Form In Me.MdiChildren
                        aform.Close()
                    Next

                    M_YrStart = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrFrom")
                    M_YrEnd = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrTo")
                    M_YrStartWH = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrFrom_WH")
                    M_YrEndWH = M_dsFinYr.Tables(0).Rows(cmbFinYr.SelectedIndex)("FinYrTo_WH")
                    M_loadGloabalParameters(cmbCName.SelectedIndex)
                    M_LoadSettings()
                Else
                    cmbFinYr.SelectedIndex = _cmbFinYrIndx
                    cmbCName.SelectedIndex = _CmbCNameIndx
                    MsgBox("Please close opened forms !!", MsgBoxStyle.Information)
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub StockTransactionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StockTransactionToolStripMenuItem.Click
        FrmStockTransactions.MdiParent = Me
        FrmStockTransactions.Show()
        FrmStockTransactions.Activate()
    End Sub

    Private Sub MappingEntryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MappingEntryToolStripMenuItem.Click

    End Sub

    Private Sub MappingDetailToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MappingDetailToolStripMenuItem.Click

    End Sub

#Region "Utility Menu Item Click Events"

    Private Sub UserRightsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UserRightsToolStripMenuItem.Click
        FrmUserRightsMaster.MdiParent = Me
        FrmUserRightsMaster.Show()
        FrmUserRightsMaster.Activate()
    End Sub


#End Region

End Class