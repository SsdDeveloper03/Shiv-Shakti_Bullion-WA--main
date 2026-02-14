Imports System.Drawing.Printing
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
Imports ShivShaktiBullion.Bullion.DB




Public Class FrmPurchesDeliveryReport
#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String
#End Region

#Region "Method"
    Private Sub gridFill()

        ds.Clear()

        sql_query = "
SELECT *
FROM View_PODeliveryChallanMaster
WHERE Cast(ChDate As Date) BETWEEN '" & Format(dtpF_From.Value.Date, "yyyy-MM-dd") & "'
                  AND '" & Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'
ORDER BY ChId DESC"

        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        '================= HIDE UNWANTED =================
        gvData.Columns("ChId").Visible = False
        gvData.Columns("LedgerId").Visible = False
        gvData.Columns("CId").Visible = False

        gvData.Columns("CreatedBy").Visible = False
        gvData.Columns("CreatedDtm").Visible = False
        gvData.Columns("CreatedSysName").Visible = False
        gvData.Columns("CreatedIP").Visible = False

        gvData.Columns("ModifiedBy").Visible = False
        gvData.Columns("ModifiedDtm").Visible = False
        gvData.Columns("ModifiedSysName").Visible = False
        gvData.Columns("ModifiedIP").Visible = False

        '================= CAPTIONS =================
        gvData.Columns("ChNo").Caption = "Ch No"
        gvData.Columns("ChDate").Caption = "Challan Date"
        gvData.Columns("LedgerName").Caption = "Party Name"
        gvData.Columns("MobileNo").Caption = "Mobile No"
        gvData.Columns("TotalQty").Caption = "Total Qty"
        gvData.Columns("TotalAmount").Caption = "Total Amount"

        '================= SUMMARY (FOOTER) =================
        gvData.OptionsView.ShowFooter = True

        gvData.Columns("ChNumber").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ChNumber").SummaryItem.DisplayFormat = "Records: {0}"

        gvData.Columns("TotalQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("TotalQty").DisplayFormat.FormatString = "N3"

        gvData.Columns("TotalQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("TotalQty").SummaryItem.DisplayFormat = " {0:n3}"

        gvData.Columns("TotalAmount").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("TotalAmount").DisplayFormat.FormatString = "N3"

        gvData.Columns("TotalAmount").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("TotalAmount").SummaryItem.DisplayFormat = " {0:n3}"

        '================= RESTORE LAYOUT =================
        RestoreLayout(gvData, "FrmPurchesDeliveryReport")

        gvData.ClearGrouping()
        gvData.GroupSummary.Clear()
        gvData.SortInfo.Clear()
        gvData.GroupCount = 0

        '================ REPORT TYPE GROUPING =================
        Select Case cmbRptType.EditValue

            Case "Delivery Challan Master (Customer Wise)"
                gvData.Columns("LedgerName").Visible = True
                gvData.Columns("LedgerName").Group()
                gvData.Columns("TotalAmount").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("TotalAmount").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalAmount", gvData.Columns("TotalAmount"), " {0:n3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "ChNo", gvData.Columns("ChNo"), "Count : {0}")

                gvData.Columns("TotalQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("TotalQty").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalQty", gvData.Columns("TotalQty"), " {0:n3}")


                gvData.ExpandAllGroups()

            Case "Delivery Challan Master(Date Wise)"
                gvData.Columns("ChDate").Group()
                gvData.Columns("TotalAmount").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("TotalAmount").DisplayFormat.FormatString = "N3"

                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalAmount", gvData.Columns("TotalAmount"), " {0:n3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "ChNo", gvData.Columns("ChNo"), "Count : {0}")
                gvData.Columns("TotalQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("TotalQty").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalQty", gvData.Columns("TotalQty"), " {0:n3}")

                gvData.ExpandAllGroups()

            Case Else
                gvData.ClearGrouping()

        End Select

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

#End Region
    Private Sub LoadTime()
        ComboFillVendor(lkpVendorName, "SELECT LedgerId, LedgerName FROM tbl_LedgerMaster WHERE G_Id = 6 ORDER BY LedgerName")
        gridFill()
    End Sub

    Private Sub FrmPurchesDeliveryReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        Dim dt As New DataTable
        dt.Columns.Add("RptType")

        dt.Rows.Add("Delivery Challan Detail")
        dt.Rows.Add("Delivery Challan Master (Customer Wise)")
        dt.Rows.Add("Delivery Challan Master(Date Wise)")

        cmbRptType.Properties.DataSource = dt
        cmbRptType.Properties.DisplayMember = "RptType"
        cmbRptType.Properties.ValueMember = "RptType"

        LoadTime()
    End Sub



    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        ClearSearch()
        gridFill()
    End Sub
    Private Sub RefreshClickTime()

        gridFill()
    End Sub

    Private Sub ClearSearch()
        lkpVendorName.EditValue = Nothing
        ApplyFilters()
    End Sub
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        MultiFileExportToExcel()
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

                compositeLink.Links.Add(link1)

                Dim options = New XlsxExportOptions()
                options.ExportMode = XlsxExportMode.SingleFilePageByPage

                compositeLink.CreatePageForEachLink()
                compositeLink.ExportToXlsx(saveDialog.FileName, options)
            End If
        End Using
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPtint.Click

        Try
            PreviewPrintableComponent_Pakiza(gcData, gcData.LookAndFeel)
        Catch ex As Exception
            MessageBox.Show("Print Error : " & ex.Message, "Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub PreviewPrintableComponent_Pakiza(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)

        Dim pgHArea As New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {"Pakiza", ""})

        Dim link As New PrintableComponentLink() With {
            .PrintingSystemBase = New PrintingSystem(),
            .Component = component,
            .Landscape = True,
            .PaperKind = PaperKind.A4,
            .Margins = New Margins(0.5, 0.5, 0.5, 0.5),
            .PageHeaderFooter = New PageHeaderFooter(pgHArea, Nothing)
        }

        link.ShowRibbonPreview(lookAndFeel)

    End Sub
    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmPurchesDeliveryReport", Me)
    End Sub

    Private Sub RenameFieldToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)

    End Sub

    Private Sub ExportToExcleToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcleToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub

    Private Sub ApplyFilters()
        Dim f As String = ""

        If lkpVendorName.EditValue IsNot Nothing AndAlso Val(lkpVendorName.EditValue) <> 0 Then
            f = "[LedgerId] = " & Val(lkpVendorName.EditValue)
        End If

        gvData.ActiveFilterString = f
    End Sub
    Private Sub lkpVendorName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpVendorName.EditValueChanged
        ApplyFilters()
    End Sub
End Class