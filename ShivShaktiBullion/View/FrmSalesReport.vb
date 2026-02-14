Imports System.Drawing.Printing
Imports DevExpress.LookAndFeel
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmSalesReport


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
FROM View_SOMaster
WHERE cast(SODate as date) BETWEEN '" & Format(dtpF_From.Value.Date, "yyyy-MM-dd") & "'
                  AND '" & Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'
ORDER BY SOId DESC"


        'sql_query = "
        'SELECT *
        'FROM View_SOMaster
        'WHERE SODate BETWEEN '" & Format(M_YrStart, "yyyy-MM-dd") & "'
        '                  AND '" & Format(M_YrEnd, "yyyy-MM-dd") & "'
        'ORDER BY SOId DESC"
        'sql_query = "SELECT * FROM tbl_SalesOrder WHERE SODate BETWEEN '" &
        '    Format(dtpF_From.Value.Date, "yyyy-MM-dd") &
        '    "' AND '" &
        '    Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'"

        'SODate Between " & Format(dtpF_From.Value, "MM/dd/yyyy") & " And " & Format(dtpF_To.Value, "MM/dd/yyyy") & "
        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0)

        'gvData.OptionsView.ColumnAutoWidth = False
        'gvData.BestFitColumns()

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitMaxRowCount = -1
        gvData.BestFitColumns()

        gvData.Columns("SOId").Visible = False
        gvData.Columns("LedgerId").Visible = False
        gvData.Columns("SONumber").Visible = False
        gvData.Columns("TItemId").Visible = False
        gvData.Columns("SOPendingQty").Visible = False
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
        gvData.Columns("Remark").Visible = False


        gvData.Columns("SONo").Caption = "SO No"

        gvData.Columns("SODate").Caption = "SO Date"
        gvData.Columns("LedgerName").Caption = "Customer Name"
        gvData.Columns("ItemName").Caption = "Item Name"
        gvData.Columns("SOQty").Caption = "Qty"
        gvData.Columns("SORate").Caption = "Rate"
        gvData.Columns("SOTotal").Caption = "Total"

        gvData.Columns("SOPendingQty").Visible = True
        gvData.Columns("SOPendingQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOPendingQty").DisplayFormat.FormatString = "N3"
        gvData.Columns("SOPendingQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("SOPendingQty").SummaryItem.DisplayFormat = " {0:N3}"

        gvData.Columns("SOQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOQty").DisplayFormat.FormatString = "N3"
        gvData.Columns("SOQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("SOQty").SummaryItem.DisplayFormat = " {0:N3}"


        gvData.Columns("SOTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOTotal").DisplayFormat.FormatString = "N3"
        gvData.Columns("SOTotal").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("SOTotal").SummaryItem.DisplayFormat = " {0:N3}"

        gvData.Columns("SORate").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SORate").DisplayFormat.FormatString = "N3"

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Records: {0}"



        gvData.Columns("SODate").SortOrder = DevExpress.Data.ColumnSortOrder.Descending



        RestoreLayout(gvData, "FrmSalesReport")
        gvData.ClearGrouping()
        gvData.GroupSummary.Clear()
        gvData.SortInfo.Clear()
        gvData.GroupCount = 0

        '================ REPORT TYPE GROUPING =================
        Select Case cmbRptType.EditValue

            Case "Sales Detail (Customer Wise) Report"
                ' Customer wise
                gvData.Columns("LedgerName").Group()
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOTotal", gvData.Columns("SOTotal"), " {0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOQty", gvData.Columns("SOQty"), " {0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOPendingQty", gvData.Columns("SOPendingQty"), "{0:N3}")


                gvData.Columns("SOPendingQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
                gvData.Columns("SOPendingQty").SummaryItem.DisplayFormat = " {0:N3}"
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "SONumber", gvData.Columns("SONumber"), "Count : {0}")
                gvData.ExpandAllGroups()
            Case "Sales Detail (Item Wise) Report"
                ' Item wise

                gvData.Columns("ItemName").Group()
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOTotal", gvData.Columns("SOTotal"), " {0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOQty", gvData.Columns("SOQty"), " {0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "SONumber", gvData.Columns("SONumber"), "Count : {0}")
                gvData.ExpandAllGroups()


            Case "Sales Detail (Date  Wise) Report"
                ' Date wise

                gvData.Columns("SODate").Group()
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOTotal", gvData.Columns("SOTotal"), " {0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOQty", gvData.Columns("SOQty"), " {0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Sum, "SOPendingQty", gvData.Columns("SOPendingQty"), "{0:N3}")
                gvData.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, "SONumber", gvData.Columns("SONumber"), "Count : {0}")
                gvData.ExpandAllGroups()

            Case "SO Pending Qty"

                gvData.Columns("SOPendingQty").Visible = True
                gvData.Columns("SOPendingQty").Caption = "Pending Qty"

                gvData.Columns("SOPendingQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("SOPendingQty").DisplayFormat.FormatString = "N3"

                gvData.OptionsView.ShowFooter = True
                gvData.Columns("SOPendingQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
                gvData.Columns("SOPendingQty").SummaryItem.DisplayFormat = " {0:N3}"


                gvData.ActiveFilterString &= IIf(gvData.ActiveFilterString <> "", " AND ", "") & "[SOPendingQty] > 0"
                ApplyFilters()

            Case Else
                ' Detail (default) → Normal grid
                gvData.ClearGrouping()

        End Select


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

    'Private Sub lkpItemName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpItemName.EditValueChanged
    '    If lkpItemName.EditValue Is Nothing Then
    '        gvData.ActiveFilter.Clear()
    '        Return
    '    End If

    '    Dim itemId As Integer = Convert.ToInt32(lkpItemName.EditValue)

    '    gvData.ActiveFilterString = "[TItemId] = " & itemId
    'End Sub
    'Private Sub lkpCustomerName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpCustomerName.EditValueChanged
    '    If lkpCustomerName.EditValue Is Nothing _
    '        OrElse Val(lkpCustomerName.EditValue) = 0 Then

    '        Exit Sub
    '    End If



    '    Dim LedgerId As Integer = Convert.ToInt32(lkpCustomerName.EditValue)

    '    gvData.ActiveFilterString = "[LedgerId] = " & LedgerId

    'End Sub

    Private Sub ApplyFilters()
        Dim f As String = ""

        If lkpItemName.EditValue IsNot Nothing AndAlso Val(lkpItemName.EditValue) <> 0 Then
            f = "[TItemId] = " & Val(lkpItemName.EditValue)
        End If

        If lkpCustomerName.EditValue IsNot Nothing AndAlso Val(lkpCustomerName.EditValue) <> 0 Then
            If f <> "" Then f &= " AND "
            f &= "[LedgerId] = " & Val(lkpCustomerName.EditValue)
        End If

        If cmbRptType.EditValue IsNot Nothing AndAlso cmbRptType.EditValue.ToString().Trim() = "SO Pending Qty" Then
            If f <> "" Then f &= " AND "
            f &= "[SOPendingQty] > 0"
        End If

        gvData.ActiveFilterString = f
    End Sub

    Private Sub lkpItemName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpItemName.EditValueChanged
        ApplyFilters()
    End Sub

    Private Sub lkpCustomerName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpCustomerName.EditValueChanged
        ApplyFilters()
    End Sub

    Private Sub frmSalesReport_load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        Dim dt As New DataTable
        dt.Columns.Add("RptType")

        dt.Rows.Add("Sales Detail")
        dt.Rows.Add("Sales Detail (Customer Wise) Report")
        dt.Rows.Add("Sales Detail (Item Wise) Report")
        dt.Rows.Add("Sales Detail (Date  Wise) Report")
        dt.Rows.Add("SO Pending Qty")


        cmbRptType.Properties.DataSource = dt
        cmbRptType.Properties.DisplayMember = "RptType"
        cmbRptType.Properties.ValueMember = "RptType"

        'cmbRptType.Properties.NullText = "Select Report Type"

        ' cmbRptType.EditValue = "Sales Detail"   ' default load

        LoadTime()
    End Sub

    Private Sub LoadTime()
        ComboFillItem(lkpItemName, "SELECT TItemId, TItemName FROM tbl_TItemMaster ORDER BY TItemName")
        ComboFillCustomer(lkpCustomerName, "SELECT LedgerId, LedgerName FROM tbl_LedgerMaster WHERE G_Id = 11 ORDER BY LedgerName")
        'gridfill()
    End Sub


    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshClickTime()
    End Sub

    Private Sub RefreshClickTime()
        ClearSearch()
        gridfill()
    End Sub
    Private Sub ClearSearch()
        lkpItemName.EditValue = Nothing
        lkpcustomerName.EditValue = Nothing
        ApplyFilters()
    End Sub

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(gcData, e.Location)
        End If
    End Sub
    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub

    Private Sub RenameFieldToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)

    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmSalesReport", Me)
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
    Private Sub dtpF_From_ValueChanged(sender As Object, e As EventArgs) Handles dtpF_From.ValueChanged
        gridFill()
    End Sub

    Private Sub dtpF_To_ValueChanged(sender As Object, e As EventArgs) Handles dtpF_To.ValueChanged
        gridFill()
    End Sub








    'Private Sub cmbRptType_EditValueChanged(sender As Object, e As EventArgs) Handles cmbRptType.EditValueChanged
    '    If cmbRptType.EditValue IsNot Nothing Then
    '        gridFill()
    '    End If
    'End Sub






#End Region



End Class