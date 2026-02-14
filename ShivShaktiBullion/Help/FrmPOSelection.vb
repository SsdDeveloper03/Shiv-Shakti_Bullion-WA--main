Imports System.IO
Imports System.Drawing.Imaging
Imports ShivShaktiBullion.Bullion.DB
Imports DevExpress.XtraGrid.Columns

Public Class FrmPOSelection

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim obj As New DBManager
    Dim sql_query As String

#End Region

#Region "Method"

    Public Sub gridfill()
        ds.Reset()
        ds.Clear()

        Dim strSelectedPOId As String = ""

        If FrmPODeliveryChallan.gvChallanDetail.RowCount > 0 Then
            For i As Integer = 0 To FrmPODeliveryChallan.gvChallanDetail.RowCount - 1
                If strSelectedPOId = "" Then
                    strSelectedPOId = Val(FrmPODeliveryChallan.gvChallanDetail.GetRowCellValue(i, "POId"))
                Else
                    strSelectedPOId += "," & Val(FrmPODeliveryChallan.gvChallanDetail.GetRowCellValue(i, "POId"))
                End If
            Next
        End If

        If strSelectedPOId <> "" Then
            strSelectedPOId = " And POId Not In (" & strSelectedPOId & ")"
        End If

        sql_query =
            "select cast(0 as bit) as YN, *, 0.00 as IssueQty, '' as IssueRemark " &
            "from View_POMaster " &
            "where POPendingQty > 0 " &
            "And LedgerId = " & Val(FrmPODeliveryChallan.cmbLedger.EditValue) &
            " And CId = " & M_CId & strSelectedPOId

        obj.LoadData(sql_query, ds)
        gcPOData.DataSource = ds.Tables(0)

        If ds.Tables(0).Rows.Count <= 0 Then
            MsgBox("No Data Found", MsgBoxStyle.Information)
            Me.Close()
            Exit Sub
        End If

        gvPOData.OptionsView.ColumnAutoWidth = False
        gvPOData.BestFitColumns()

        RestoreLayout(gvPOData, "PurchesOrder_Selection")

        For Each col As GridColumn In gvPOData.Columns
            Select Case col.Name
                Case "colYN", "colIssueQty", "colIssueRemark"
                    col.OptionsColumn.AllowEdit = True
                    col.OptionsColumn.ReadOnly = False
                    col.OptionsColumn.TabStop = False
                    Exit Select
                Case Else
                    col.OptionsColumn.ReadOnly = True
                    col.OptionsColumn.AllowEdit = False
                    col.OptionsColumn.TabStop = False
                    Exit Select
            End Select
        Next

        gvPOData.Columns("IssueQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvPOData.Columns("POPendingQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvPOData.Columns("POQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvPOData.Columns("IssueQty").OptionsColumn.TabStop = True
        gvPOData.OptionsView.ShowFooter = True

        
        gvPOData.Columns("POPendingQty").Summary.Clear()
        gvPOData.Columns("POPendingQty").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "POPendingQty", "{0:n2}")

        gvPOData.UpdateSummary()

        'gvPOData.Focus()
        'gvPOData.FocusedRowHandle = 0
        'gvPOData.FocusedColumn = gvPOData.Columns("IssueQty")
    End Sub

    Public Sub Formatgrid()
        gvPOData.Columns("POId").Visible = False
        gvPOData.Columns("LedgerId").Visible = False
        gvPOData.Columns("TotalAmt").Visible = False

        gvPOData.Columns("ItemCode").Caption = "Item Code"
        gvPOData.Columns("BarCode").Caption = "Barcode"
        gvPOData.Columns("ItemName").Caption = "Item Name"
        gvPOData.Columns("ItemSize").Caption = "Size"
        gvPOData.Columns("POQty").Caption = "Qty"
        gvPOData.Columns("PORate").Caption = "Rate"
        gvPOData.Columns("ItemTotal").Caption = "Total Amt"
        gvPOData.Columns("PONo").Caption = "PO No."
        gvPOData.Columns("PODate").Caption = "PO Date"
        gvPOData.Columns("LedgerName").Caption = "Vendor Name"

        For i As Integer = 1 To gvPOData.Columns.Count - 1
            gvPOData.Columns(i).OptionsColumn.AllowEdit = False
            gvPOData.Columns(i).OptionsColumn.AllowFocus = False
        Next
    End Sub



    Public Sub setValue()
        Dim dtTmpGrid As DataTable = gcPOData.DataSource

        If dtTmpGrid.Select("YN = True").Count <= 0 Then
            MsgBox("Please Select At least One Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim dv As DataView =
            CType(FrmPODeliveryChallan.gvChallanDetail.DataSource, DataView)
        Dim dtTmpDeliveryGrid As DataTable = dv.ToTable()

        For Each dr As DataRow In dtTmpGrid.Select("YN = True", "")
            dtTmpDeliveryGrid.Rows.Add()
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("SRNo") = dtTmpDeliveryGrid.Rows.Count
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("POId") = Val(dr("POId"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("PONo") = Val(dr("PONo"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("ItemId") = Val(dr("TItemId"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Qty") = Val(dr("IssueQty"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Rate") = Val(dr("PORate"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Amt") = Val(dr("IssueQty")) * Val(dr("PORate"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Remark") = Trim(dr("IssueRemark"))
        Next

        FrmPODeliveryChallan.gcChallanDetail.DataSource =
            dtTmpDeliveryGrid.DefaultView

        Me.Close()
    End Sub
    Private Sub FillItemFilter()
        Dim dsItem As New DataSet
        Dim q As String = "SELECT TItemId, TItemCode, TItemName FROM tbl_TItemMaster ORDER BY TItemName"
        obj.LoadData(q, dsItem)

        lkpF_ItemName.Properties.DataSource = dsItem.Tables(0)
        lkpF_ItemName.Properties.ValueMember = "TItemId"
        lkpF_ItemName.Properties.DisplayMember = "TItemName"


        lkpF_ItemName.Properties.Columns.Clear()


        lkpF_ItemName.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TItemId", "Id", 0))
        lkpF_ItemName.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TItemCode", "Item Code", 120))
        lkpF_ItemName.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TItemName", "Item Name", 250))


        lkpF_ItemName.Properties.Columns("TItemId").Visible = False


        lkpF_ItemName.Properties.NullText = "Select Item"
        lkpF_ItemName.Properties.PopupWidth = 450
        lkpF_ItemName.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

#End Region

#Region "Events"

    Private Sub FrmPOSelection_Load(sender As Object, e As EventArgs) Handles Me.Load

        gridfill()
        FillItemFilter()

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        gvPOData.CloseEditor()
        gvPOData.PostEditor()
        gvPOData.UpdateCurrentRow()

        setValue()
        lkpF_ItemName.EditValue = Nothing
        lkpF_ItemName.Text = ""
        gvPOData.ActiveFilter.Clear()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        gvPOData.ActiveFilter.Clear()
        Me.Close()
    End Sub

    Private Sub gvPOData_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvPOData.CellValueChanged

        Dim dr As DataRow = gvPOData.GetFocusedDataRow


        Select Case gvPOData.FocusedColumn.FieldName
            Case "YN"
                If isApplyingFIFO = False Then
                    If dr("YN") = True Then
                        dr("IssueQty") = dr("POPendingQty")
                    Else
                        dr("IssueQty") = 0
                    End If
                End If
                Exit Select
            Case "IssueQty"
                If Val(dr("IssueQty")) > Math.Ceiling(dr("POPendingQty")) Then
                    MsgBox("IssueQty Can't be greater than POPendingQty",
                           MsgBoxStyle.Information)
                    dr("IssueQty") = 0
                Else
                    If Val(dr("IssueQty")) > 0 Then
                        dr("YN") = True
                    Else
                        dr("YN") = False
                    End If
                End If
                Exit Select
        End Select
    End Sub



    Private Sub txtPONo_TextChanged(sender As Object, e As EventArgs) Handles txtPONo.TextChanged
        gvPOData.Columns("PONo").FilterInfo = New ColumnFilterInfo("[PONo] = " & Val(txtPONo.Text))
    End Sub


    Private isApplyingFIFO As Boolean = False

    Private Sub ApplyFIFOIssueQty(totalQty As Decimal)
        If totalQty <= 0 Then Exit Sub

        Dim remaining As Decimal = totalQty

        'Total pending (ONLY visible rows after filter)
        Dim totalPending As Decimal = 0D
        For vi As Integer = 0 To gvPOData.RowCount - 1
            Dim rh As Integer = gvPOData.GetVisibleRowHandle(vi)
            If rh < 0 Then Continue For

            totalPending += Convert.ToDecimal(Val(gvPOData.GetRowCellValue(rh, "POPendingQty")))
        Next

        If remaining > totalPending Then
            MsgBox("Total Issue Qty is greater than total pending qty!", MsgBoxStyle.Information)
            Exit Sub
        End If

        isApplyingFIFO = True
        gvPOData.BeginUpdate()

        Try
            'FIFO: Oldest PO first (sorting still works with filter)
            gvPOData.ClearSorting()

            If gvPOData.Columns.ColumnByFieldName("PODate") IsNot Nothing Then
                gvPOData.Columns("PODate").SortOrder = DevExpress.Data.ColumnSortOrder.Ascending
            End If

            If gvPOData.Columns.ColumnByFieldName("POId") IsNot Nothing Then
                gvPOData.Columns("POId").SortOrder = DevExpress.Data.ColumnSortOrder.Ascending
            End If

            'Clear old values (ONLY visible rows)
            For vi As Integer = 0 To gvPOData.RowCount - 1
                Dim rh As Integer = gvPOData.GetVisibleRowHandle(vi)
                If rh < 0 Then Continue For

                gvPOData.SetRowCellValue(rh, "IssueQty", 0D)
                gvPOData.SetRowCellValue(rh, "YN", False)
            Next

            'Distribute FIFO (ONLY visible rows)
            For vi As Integer = 0 To gvPOData.RowCount - 1
                If remaining <= 0 Then Exit For

                Dim rh As Integer = gvPOData.GetVisibleRowHandle(vi)
                If rh < 0 Then Continue For

                Dim pending As Decimal = Convert.ToDecimal(Val(gvPOData.GetRowCellValue(rh, "POPendingQty")))
                If pending <= 0 Then Continue For

                Dim issue As Decimal = Math.Min(pending, remaining)

                gvPOData.SetRowCellValue(rh, "IssueQty", issue)
                gvPOData.SetRowCellValue(rh, "YN", (issue > 0D))

                remaining -= issue
            Next

        Finally
            gvPOData.EndUpdate()
            isApplyingFIFO = False
        End Try
    End Sub

    Private Sub btnApplyFIFO_Click(sender As Object, e As EventArgs) Handles btnApplyFIFO.Click
        ApplyFIFOIssueQty(Val(txtTotalIssueQty.Text))
        gvPOData.RefreshData()
        txtTotalIssueQty.Clear()

    End Sub

    Private Sub lkpItemFilter_EditValueChanged(sender As Object, e As EventArgs) Handles lkpF_ItemName.EditValueChanged
        If lkpF_ItemName.EditValue Is Nothing OrElse Val(lkpF_ItemName.EditValue) = 0 Then
            gvPOData.ActiveFilter.Clear()   'remove filter
            Exit Sub
        End If

        Dim itemId As Integer = Val(lkpF_ItemName.EditValue)

        'Filter PO grid by selected item
        gvPOData.ActiveFilterString = "[TItemId] = " & itemId
    End Sub

    Private Sub txtTotalIssueQty_Leave(sender As Object, e As EventArgs) Handles txtTotalIssueQty.Leave
        sender.backcolor = Color.White
    End Sub

    Private Sub txtTotalIssueQty_GotFocus(sender As Object, e As EventArgs) Handles txtTotalIssueQty.GotFocus
        sender.backcolor = Color.LightGreen
    End Sub

    Private Sub lkpItemFilter_Leave(sender As Object, e As EventArgs) Handles lkpF_ItemName.Leave
        sender.backcolor = Color.White
    End Sub

    Private Sub lkpItemFilter_GotFocus(sender As Object, e As EventArgs) Handles lkpF_ItemName.GotFocus
        sender.backcolor = Color.LightGreen
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvPOData, "PurchesOrder_Selection", Me)
    End Sub

    Private Sub RenameFieldToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem.Click
        dx_RenameColumn(gvPOData)
    End Sub

    Private Sub ExportToExcleToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcleToolStripMenuItem.Click
        dx_ExportToExcel(gvPOData)
    End Sub


#End Region

End Class
