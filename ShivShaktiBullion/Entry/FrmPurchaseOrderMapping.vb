Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmPurchaseOrderMapping

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String
#End Region

#Region "Function"

#End Region

    Public Sub gridfill()
        Try
            ds.Clear()

            sql_query = "SELECT M.MappingId, M.MappingNo, M.MappingDate, M.POId, M.SOId, " &
            "M.TItemId, I.TItemName, M.MappingQty, M.PurchaseRate, " &
            "M.SalesRate, M.ProfitAmount " &
            "FROM tbl_PurchaseSalesMapping M " &
            "INNER JOIN tbl_TItemMaster I ON M.TItemId = I.TItemId " &
            "WHERE M.MappingDate BETWEEN '" & Format(M_YrStart, "yyyy-MM-dd") & "' " &
            "AND '" & Format(M_YrEnd, "yyyy-MM-dd") & "' " &
            "ORDER BY M.MappingId DESC"
            obj.LoadData(sql_query, ds)

            ' Bind to DevExpress GridControl
            gcData.DataSource = ds.Tables(0)

            gvData.OptionsView.ColumnAutoWidth = False
            gvData.BestFitColumns()


            If gvData.Columns("POId") IsNot Nothing Then gvData.Columns("POId").Visible = False
            If gvData.Columns("SOId") IsNot Nothing Then gvData.Columns("SOId").Visible = False

            If gvData.Columns("CreatedBy") IsNot Nothing Then gvData.Columns("CreatedBy").Visible = False
            If gvData.Columns("CreatedByName") IsNot Nothing Then gvData.Columns("CreatedByName").Visible = False
            If gvData.Columns("CreatedDtm") IsNot Nothing Then gvData.Columns("CreatedDtm").Visible = False
            If gvData.Columns("ModifiedBy") IsNot Nothing Then gvData.Columns("ModifiedBy").Visible = False
            If gvData.Columns("ModifiedByName") IsNot Nothing Then gvData.Columns("ModifiedByName").Visible = False
            If gvData.Columns("ModifiedDtm") IsNot Nothing Then gvData.Columns("ModifiedDtm").Visible = False


            gvData.Columns("MappingNo").Caption = "Mapping No"
            gvData.Columns("MappingDate").Caption = "Mapping Date"
            gvData.Columns("POId").Caption = "Purchase Order"
            gvData.Columns("SOId").Caption = "Sales Order"
            ' gvData.Columns("TItemName").Caption = "Name"
            gvData.Columns("TItemId").Caption = "Item ID "
            gvData.Columns("MappingQty").Caption = "Qty"
            gvData.Columns("PurchaseRate").Caption = "Purchase Rate"
            gvData.Columns("SalesRate").Caption = "Sales Rate"
            gvData.Columns("ProfitAmount").Caption = "Profit"




            gvData.Columns("MappingId").SortOrder = DevExpress.Data.ColumnSortOrder.Descending

            gvData.Columns("TItemId").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
            gvData.Columns("TItemId").SummaryItem.DisplayFormat = "Record: {0}"
            ' Optional: restore grid layout if you have saved layouts
            RestoreLayout(gvData, "frmPurchaseOrderMapping")

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Grid Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub frmpurchaseordermapping_load(sender As Object, e As EventArgs) Handles MyBase.Load

        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        LoadTime()
    End Sub

    Private Sub LoadTime()
        gridfill()
    End Sub

    Private Sub txtS_TItemID_TextChanged(sender As Object, e As EventArgs) Handles txtS_TItemName.TextChanged
        gvData.Columns("TItemName").FilterInfo = New ColumnFilterInfo("[TItemName] LIKE '%" & txtS_TItemName.Text & "%'")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshClickTime()
    End Sub


    Private Sub RefreshClickTime()
        ClearSearch()
        gridfill()
    End Sub
    Private Sub ClearSearch()
        txtS_TItemName.Clear()

    End Sub

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmPurchaseOrderMapping", Me)
    End Sub

    Private Sub RenameFieldToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)

        If gvData.FocusedRowHandle < 0 Then Exit Sub

        Dim mappingId As Integer = Val(gvData.GetFocusedRowCellValue("MappingId"))
        Dim soId As Integer = Val(gvData.GetFocusedRowCellValue("SOId"))
        Dim poId As Integer = Val(gvData.GetFocusedRowCellValue("POId"))
        Dim mapQty As Double = Val(gvData.GetFocusedRowCellValue("MappingQty"))

        sql_query =
        "UPDATE tbl_SalesOrder
     SET
        MappedQty   = ISNULL(MappedQty,0) - " & mapQty & ",
        UnmappedQty = ISNULL(UnmappedQty,0) + " & mapQty & "
     WHERE SOId = " & soId

        obj.QueryExecute(sql_query)

        sql_query =
        "DELETE FROM tbl_PurchaseSalesMapping
     WHERE MappingId = " & mappingId

        obj.QueryExecute(sql_query)

        gridfill()
        MsgBox("Mapping deleted successfully.", MsgBoxStyle.Information)

    End Sub

End Class