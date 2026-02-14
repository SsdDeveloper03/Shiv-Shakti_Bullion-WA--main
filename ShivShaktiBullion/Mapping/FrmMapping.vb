Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports ShivShaktiBullion.Bullion.DB





Public Class FrmMapping

#Region "Comments"
    'Name:ShivShaktiBullion
    'Created By:Maitre
    'Form:FrmLedgerMaster
    'Date:31/1/2026
#End Region

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim flg, Point As Boolean
    Public WithEvents btnMap As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit


#End Region

#Region "Method"
    Public Sub gridfill()
        ds.Clear()

        sql_query = "SELECT * FROM View_SOMaster " &
                "WHERE SODate BETWEEN '" & Format(M_YrStart, "yyyy-MM-dd") & "' " &
                "AND '" & Format(M_YrEnd, "yyyy-MM-dd") & "' " &
                "ORDER BY SOId DESC"

        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        'Hide Columns
        gvData.Columns("SOId").Visible = False
        gvData.Columns("LedgerId").Visible = False
        gvData.Columns("TItemId").Visible = False
        gvData.Columns("CId").Visible = False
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

        'Captions
        gvData.Columns("SONo").Caption = "SO No"
        gvData.Columns("SONumber").Caption = "SO Number"
        gvData.Columns("SODate").Caption = "SO Date"
        gvData.Columns("LedgerName").Caption = "Customer Name"
        gvData.Columns("ItemName").Caption = "Item Name"
        gvData.Columns("SOQty").Caption = "Qty"
        gvData.Columns("SORate").Caption = "Rate"
        gvData.Columns("SOTotal").Caption = "Total"

        'Format - Numeric
        gvData.Columns("SOTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOTotal").DisplayFormat.FormatString = "N3"

        gvData.Columns("SOQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOQty").DisplayFormat.FormatString = "N3"

        gvData.Columns("SORate").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SORate").DisplayFormat.FormatString = "N3"

        If gvData.Columns.ColumnByFieldName("SOPendingQty") IsNot Nothing Then
            gvData.Columns("SOPendingQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            gvData.Columns("SOPendingQty").DisplayFormat.FormatString = "N3"
        End If

        'Summary
        gvData.Columns("SONo").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("SONo").SummaryItem.DisplayFormat = "Records: {0}"

        gvData.Columns("SOId").SortOrder = DevExpress.Data.ColumnSortOrder.Descending

        'Optional: If you use layout save/restore in this form too
        'RestoreLayout(gvData, "frmSalesOrder")
    End Sub
#End Region



#Region "Event"

    Private Sub LoadTime()
        gridfill()
    End Sub


    Private Sub FrmMapping_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd
        LoadTime()
    End Sub
#End Region

End Class