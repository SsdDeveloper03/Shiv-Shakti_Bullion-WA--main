Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmLrChallan

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String

#End Region


#Region "Method"
    Public Sub gridfill_SalesDetails()
        ds.Clear()

        sql_query = "
SELECT *
FROM View_SOMaster
WHERE SODate BETWEEN '" & Format(M_YrStart, "yyyy-MM-dd") & "'
                  AND '" & Format(M_YrEnd, "yyyy-MM-dd") & "'
ORDER BY SOId DESC"
        'sql_query = "SELECT * FROM tbl_SalesOrder WHERE SODate BETWEEN '" &
        '    Format(dtpF_From.Value.Date, "yyyy-MM-dd") &
        '    "' AND '" &
        '    Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'"

        'SODate Between " & Format(dtpF_From.Value, "MM/dd/yyyy") & " And " & Format(dtpF_To.Value, "MM/dd/yyyy") & "
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("SOId").Visible = False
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

        gvData.Columns("SONo").Caption = "SO No"
        gvData.Columns("SONumber").Caption = "SO Number"
        gvData.Columns("SODate").Caption = "SO Date"
        gvData.Columns("LedgerName").Caption = "Customer Name"
        gvData.Columns("ItemName").Caption = "Item Name"
        gvData.Columns("SOQty").Caption = "Qty"
        gvData.Columns("SORate").Caption = "Rate"
        gvData.Columns("SOTotal").Caption = "Total"

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Records: {0}"

        gvData.Columns("SOId").SortOrder = DevExpress.Data.ColumnSortOrder.Descending
        RestoreLayout(gvData, "frmSalesOrder")
    End Sub

    Public Sub formate_Grid()
        gvData.GroupSummary.Clear()

    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click

    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

    End Sub

#End Region

End Class