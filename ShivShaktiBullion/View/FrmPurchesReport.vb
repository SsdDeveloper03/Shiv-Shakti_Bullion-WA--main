Imports System.Drawing.Printing
Imports DevExpress.LookAndFeel
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmPurchesReport

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String

#End Region


    Private Sub gridFill()
        ds.Clear()


        sql_query = "
SELECT *
FROM View_POMaster
WHERE cast(PODate As date) BETWEEN '" & Format(dtpF_From.Value.Date, "yyyy-MM-dd") & "'
                  AND '" & Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'
ORDER BY POId DESC"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitMaxRowCount = -1
        gvData.BestFitColumns()

        gvData.Columns("POId").Visible = False
        gvData.Columns("PONumber").Visible = False
        gvData.Columns("POPendingQty").Visible = False

        gvData.Columns("LedgerId").Visible = False
        gvData.Columns("TItemId").Visible = False
        gvData.Columns("CId").Visible = False
        'gvData.Columns("CName").Visible = False
        gvData.Columns("CreatedBy").Visible = False
        gvData.Columns("CreatedByName").Visible = False
        gvData.Columns("CreatedDtm").Visible = False
        gvData.Columns("CreatedSysName").Visible = False
        gvData.Columns("CreatedIP").Visible = False
        gvData.Columns("ModifiedBy").Visible = False
        gvData.Columns("ModifiedByName").Visible = False
        gvData.Columns("ModifiedDtm").Visible = False
        gvData.Columns("ModifiedSysName").Visible = False
        gvData.Columns("ModifiedIP").Visible = False

        gvData.Columns("PONo").Caption = "PO No"
        gvData.Columns("PODate").Caption = "PO Date"
        gvData.Columns("LedgerName").Caption = "Party Name"
        gvData.Columns("ItemName").Caption = "Item Name"
        gvData.Columns("POQty").Caption = "Qty"
        gvData.Columns("PORate").Caption = "Rate"
        gvData.Columns("POTotal").Caption = "Total"
        gvData.OptionsView.ShowFooter = True

        'POQty SUM (N3)
        gvData.Columns("POQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("POQty").DisplayFormat.FormatString = "N3"

        gvData.Columns("POQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("POQty").SummaryItem.DisplayFormat = "{0:N3}"

        'POTotal SUM (N2)
        gvData.Columns("POTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("POTotal").DisplayFormat.FormatString = "N3"

        gvData.Columns("POTotal").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("POTotal").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Record: {0}"

        gvData.Columns("PODate").SortOrder = DevExpress.Data.ColumnSortOrder.Descending

        RestoreLayout(gvData, "FrmPurchesReport")
        gvData.ClearGrouping()
        gvData.GroupSummary.Clear()
        gvData.SortInfo.Clear()
        gvData.GroupCount = 0
        gvData.OptionsView.ShowGroupPanel = False


        '================ REPORT TYPE GROUPING =================
        Select Case cmbRptType.EditValue
            Case "Purchase Detail Report (Party Wise)"
                ' Customer wise
                gvData.Columns("LedgerName").Group()
                gvData.Columns("POTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POTotal").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "POTotal", gvData.Columns("POTotal"), " {0:N3}")
                gvData.Columns("POQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POQty").DisplayFormat.FormatString = "N3"

                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "POQty", gvData.Columns("POQty"), "{0:N3}")

                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "PONumber", gvData.Columns("PONumber"), "Count : {0}")
                gvData.ExpandAllGroups()
            Case "Purchase Detail Report (Item Wise)"
                ' Item wise
                gvData.Columns("ItemName").Group()
                gvData.Columns("POTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POTotal").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "POTotal", gvData.Columns("POTotal"), "{0:N3}")
                gvData.Columns("POQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POQty").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "POQty", gvData.Columns("POQty"), "{0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "PONumber", gvData.Columns("PONumber"), "Count : {0}")
                gvData.ExpandAllGroups()
                Exit Select
            Case "Purchase Detail Report (Date Wise)"
                ' Date wise
                gvData.Columns("PODate").Group()
                gvData.Columns("POTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POTotal").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "POTotal", gvData.Columns("POTotal"), " {0:N3}")
                gvData.Columns("POQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POQty").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "POQty", gvData.Columns("POQty"), "{0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "PONumber", gvData.Columns("PONumber"), "Count : {0}")
                gvData.ExpandAllGroups()
                Exit Select

            Case "PO Pending Qty"

                gvData.Columns("POPendingQty").Visible = True
                gvData.Columns("POPendingQty").Caption = "Pending Qty"
                gvData.ActiveFilterString &= IIf(gvData.ActiveFilterString <> "", " AND ", "") & "[POPendingQty] > 0"

                gvData.Columns("POPendingQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("POPendingQty").DisplayFormat.FormatString = "N3"


                gvData.OptionsView.ShowFooter = True
                gvData.Columns("POPendingQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
                gvData.Columns("POPendingQty").SummaryItem.DisplayFormat = " {0:N3}"
                ApplyFilters()
                Exit Select

            Case Else
                ' Detail (default) → Normal grid
                gvData.ClearGrouping()
                Exit Select
        End Select

        'RestoreLayout(gvData, "FrmPurchesReport" & cmbRptType.Text)
    End Sub

    Private Sub ComboFillItem(ByVal lkpItemName As DevExpress.XtraEditors.LookUpEdit, ByVal sql_query As String)
        Dim dsItem As New DataSet
        obj.LoadData(sql_query, dsItem)
        lkpItemName.Properties.DataSource = dsItem.Tables(0)
        lkpItemName.Properties.ValueMember = "TItemId"
        lkpItemName.Properties.DisplayMember = "TItemName"
        lkpItemName.Properties.PopulateColumns()
        lkpItemName.Properties.Columns("TItemId").Visible = False
        lkpItemName.Properties.Columns("TItemName").Caption = "Item Name"
    End Sub

    Private Sub ComboFillVendor(ByVal lkpVendorName As DevExpress.XtraEditors.LookUpEdit, ByVal sql_query As String)
        Dim dsVendor As New DataSet
        obj.LoadData(sql_query, dsVendor)

        With lkpVendorName.Properties
            .DataSource = dsVendor.Tables(0)
            .ValueMember = "LedgerId"
            .DisplayMember = "LedgerName"
            .PopulateColumns()
            .PopupWidth = 600
            .Columns("LedgerId").Visible = False
        End With
    End Sub





    Private Sub ForPurchesReport_load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        Dim dt As New DataTable
        dt.Columns.Add("RptType")

        dt.Rows.Add("Purches Detail")
        dt.Rows.Add("Purchase Detail Report (Party Wise)")
        dt.Rows.Add("Purchase Detail Report (Item Wise)")
        dt.Rows.Add("Purchase Detail Report (Date Wise)")
        dt.Rows.Add("PO Pending Qty")

        cmbRptType.Properties.DataSource = dt
        cmbRptType.Properties.DisplayMember = "RptType"
        cmbRptType.Properties.ValueMember = "RptType"

        'cmbRptType.Properties.NullText = "Select Report Type"

        ' default load
        LoadTime()
    End Sub

    Private Sub LoadTime()
        ComboFillItem(lkpItemName, "SELECT TItemId, TItemName FROM tbl_TItemMaster ORDER BY TItemName")
        ComboFillVendor(lkpVendorName, "SELECT LedgerId, LedgerName FROM tbl_LedgerMaster WHERE G_Id = 6 ORDER BY LedgerName")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If cmbRptType.Text = "" Then
            MsgBox("Please select Report Type", MsgBoxStyle.Information)
            cmbRptType.ShowPopup()
            Exit Sub
        End If

        RefreshClickTime()
    End Sub

    Private Sub RefreshClickTime()
        'ClearSearch()
        gridFill()
    End Sub
    Private Sub ClearSearch()
        lkpItemName.EditValue = Nothing
        lkpVendorName.EditValue = Nothing
        gvData.ActiveFilter.Clear()
    End Sub

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmPurchesReport", Me)
    End Sub

    Private Sub RenameFiledToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFiledToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        dx_ExportToExcel(gvData)
    End Sub

    Public Sub MultiFileExportToExcel()
        Using saveDialog = New SaveFileDialog()
            saveDialog.Filter = "Excel (.xlsx)|*.xlsx"
            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim printingSystem = New PrintingSystemBase()
                Dim compositeLink = New CompositeLinkBase()
                compositeLink.PrintingSystemBase = printingSystem

                Dim link1 = New PrintableComponentLinkBase()
                link1.Component = gcData
                'Dim link2 = New PrintableComponentLinkBase()
                'link2.Component = grdRData

                compositeLink.Links.Add(link1)
                'compositeLink.Links.Add(link2)

                Dim options = New XlsxExportOptions()
                options.ExportMode = XlsxExportMode.SingleFilePageByPage

                compositeLink.CreatePageForEachLink()
                compositeLink.ExportToXlsx(saveDialog.FileName, options)
            End If
        End Using
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPtint.Click
        Try
            PreviewPrintableComponent(gcData, gcData.LookAndFeel)
        Catch ex As Exception
            MessageBox.Show("Print Error : " & ex.Message, "Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PreviewPrintableComponent(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {M_DbName, "ReportName: " & cmbRptType.Text})
        ' Create a link that will print a control.  
        Dim link As New PrintableComponentLink() With {
            .PrintingSystemBase = New PrintingSystem(),
            .Component = component,
            .Landscape = True,
            .PaperKind = PaperKind.A4,
            .Margins = New Margins(0.5, 0.5, 0.5, 0.5),
            .PageHeaderFooter = New PageHeaderFooter(pgHArea, Nothing)
        }
        ' Show the report. 
        link.ShowRibbonPreview(lookAndFeel)
    End Sub
    Private Sub ApplyFilters()
        Dim f As String = ""

        If lkpItemName.EditValue IsNot Nothing AndAlso Val(lkpItemName.EditValue) <> 0 Then
            f = "[TItemId] = " & Val(lkpItemName.EditValue)
        End If

        If lkpVendorName.EditValue IsNot Nothing AndAlso Val(lkpVendorName.EditValue) <> 0 Then
            If f <> "" Then f &= " AND "
            f &= "[LedgerId] = " & Val(lkpVendorName.EditValue)
        End If
        If cmbRptType.EditValue IsNot Nothing AndAlso cmbRptType.EditValue.ToString().Trim() = "PO Pending Qty" Then
            If f <> "" Then f &= " AND "
            f &= "[POPendingQty] > 0"
        End If

        gvData.ActiveFilterString = f
    End Sub
    Private Sub lkpItemName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpItemName.EditValueChanged
        ApplyFilters()
    End Sub

    Private Sub lkpVendorName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpVendorName.EditValueChanged
        ApplyFilters()
    End Sub

End Class