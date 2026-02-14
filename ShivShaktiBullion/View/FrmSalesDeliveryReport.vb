Imports System.Drawing.Printing
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
Imports ShivShaktiBullion.Bullion.DB



Public Class FrmSalesDeliveryReport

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
FROM View_DeliveryChallanMaster
WHERE Cast(ChDate As Date) BETWEEN '" & Format(dtpF_From.Value.Date, "yyyy-MM-dd") & "'
                  AND '" & Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'
ORDER BY ChId DESC"


        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        'Hide unwanted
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

        'Captions
        gvData.Columns("ChNo").Caption = "Ch No"
        gvData.Columns("ChDate").Caption = "Challan Date"
        gvData.Columns("LedgerName").Caption = "Customer Name"
        gvData.Columns("MobileNo").Caption = "Mobile No"
        gvData.Columns("TotalQty").Caption = "Total Qty"
        gvData.Columns("TotalAmount").Caption = "Total Amount"

        'Summary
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

        RestoreLayout(gvData, "FrmSalesDeliveryReport")

        gvData.ClearGrouping()
        gvData.GroupSummary.Clear()
        gvData.SortInfo.Clear()
        gvData.GroupCount = 0

        '================ REPORT TYPE GROUPING =================
        Select Case cmbRptType.EditValue

            Case "Delivery Challan Master (Customer Wise)"
                gvData.Columns("LedgerName").Visible = True '
                gvData.Columns("LedgerName").Group()
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalAmount", gvData.Columns("TotalAmount"), " {0:n0}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "ChNo", gvData.Columns("ChNo"), "Count : {0}")
                gvData.Columns("TotalQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("TotalQty").DisplayFormat.FormatString = "N3"

                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalQty", gvData.Columns("TotalQty"), " {0:n3}")

                gvData.ExpandAllGroups()
                gvData.Columns("LedgerId").Visible = False

            Case "Delivery Challan Master(Date Wise)"
                gvData.Columns("ChDate").Group()
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalAmount", gvData.Columns("TotalAmount"), "{0:n3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "ChNo", gvData.Columns("ChNo"), "Count : {0}")

                gvData.Columns("TotalQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("TotalQty").DisplayFormat.FormatString = "N3"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalQty", gvData.Columns("TotalQty"), "  {0:n3}")

                gvData.ExpandAllGroups()

                'Case "Delivery Challan Master(Pending Qty)"
                '    gvData.Columns("ChType").Group()
                '    gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalAmount", gvData.Columns("TotalAmount"), "Total : {0:n3}")
                '    gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "ChNo", gvData.Columns("ChNo"), "Count : {0}")

                '    gvData.ExpandAllGroups()

            Case Else
                gvData.ClearGrouping()

        End Select

    End Sub

    Private Sub ComboFillCustomer(ByVal lkpCustomerName As DevExpress.XtraEditors.LookUpEdit, ByVal sql As String)
        Dim dsCustomer As New DataSet
        obj.LoadData(sql, dsCustomer)

        With lkpCustomerName.Properties
            .DataSource = dsCustomer.Tables(0)
            .ValueMember = "LedgerId"
            .DisplayMember = "LedgerName"
            .PopulateColumns()
            .PopupWidth = 600
            .Columns("LedgerId").Visible = False
        End With
    End Sub

#End Region
    Private Sub LoadTime()
        ComboFillCustomer(lkpCustomerName, "SELECT LedgerId, LedgerName FROM tbl_LedgerMaster WHERE G_Id = 11 ORDER BY LedgerName")
        gridFill()
    End Sub
    Private Sub FrmSalesDeliveryReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        Dim dt As New DataTable
        dt.Columns.Add("RptType")

        dt.Rows.Add("Delivery Challan Detail")
        dt.Rows.Add("Delivery Challan Master (Customer Wise)")
        dt.Rows.Add("Delivery Challan Master(Date Wise)")
        'dt.Rows.Add("Delivery Challan Master(Pending Qty)")

        cmbRptType.Properties.DataSource = dt
        cmbRptType.Properties.DisplayMember = "RptType"
        cmbRptType.Properties.ValueMember = "RptType"

        LoadTime()

    End Sub
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        ClearSearch()
        RefreshClickTime()
    End Sub

    Private Sub RefreshClickTime()

        gridFill()
    End Sub
    Private Sub ClearSearch()
        lkpCustomerName.EditValue = Nothing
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
            PreviewPrintableComponent_Pakiza(gcData, gcData.LookAndFeel)
        Catch ex As Exception
            MessageBox.Show("Print Error : " & ex.Message, "Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub PreviewPrintableComponent_Pakiza(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {"Pakiza", ""})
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

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmSalesDeliveryReport", Me)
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

        If lkpCustomerName.EditValue IsNot Nothing AndAlso Val(lkpCustomerName.EditValue) <> 0 Then
            f = "[LedgerId] = " & Val(lkpCustomerName.EditValue)
        End If

        gvData.ActiveFilterString = f
    End Sub

    Private Sub lkpCustomerName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpCustomerName.EditValueChanged
        ApplyFilters()
    End Sub
End Class