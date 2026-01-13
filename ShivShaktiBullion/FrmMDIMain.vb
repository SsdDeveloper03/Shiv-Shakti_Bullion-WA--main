Imports ShivShaktiBullion.Bullion.DB
Public Class FrmMDIMain
    Dim sql_query As String
    Dim obj As New DBManager
    Dim _cmbFinYrIndx, _CmbCNameIndx As Integer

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

    Private Sub SalesEntryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesEntryToolStripMenuItem.Click
        FrmSalesOrder.MdiParent = Me
        FrmSalesOrder.Show()
        FrmSalesOrder.Activate()
    End Sub

    Private Sub MappingEntryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles MappingEntryToolStripMenuItem1.Click
        FrmPurchaseOrderMapping.MdiParent = Me
        FrmPurchaseOrderMapping.Show()
        FrmPurchaseOrderMapping.Activate()
    End Sub

    Private Sub FrmMDIMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        M_loadCompanyMaster()
        M_loadGloabalParameters(0)
        loadFinYrMaster()
        loadLedgerMaster()
        comboFill(cmbCName, "Select CId,CName from tbl_CompanyMaster")
        comboFill(cmbFinYr, "Select FinYrId,YrText,FinYrFrom,FinYrto from tbl_FinancialYearMaster ORDER BY FinYrFrom DESC")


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

End Class