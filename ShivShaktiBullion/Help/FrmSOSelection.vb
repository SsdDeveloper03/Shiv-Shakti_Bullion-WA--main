Imports System.IO
Imports System.Drawing.Imaging
Imports ShivShaktiBullion.Bullion.DB
Imports DevExpress.XtraGrid.Columns

Public Class FrmSOSelection

#Region "Comments"
    'Name:TailoringERP
    'Created By:Bhavesh
    'Form:FrmHelpVehicleSelection
    'Date:09/07/2016
#End Region

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim obj As New DBManager
    Dim sql_query As String
#End Region

#Region "Method"

    Public Sub gridfill()
        ds.Reset()
        ds.Clear()

        Dim strSelectedSOId As String = ""
        If FrmSODeliveryChallan.gvChallanDetail.RowCount > 0 Then
            For i As Integer = 0 To FrmSODeliveryChallan.gvChallanDetail.RowCount - 1
                If strSelectedSOId = "" Then
                    strSelectedSOId = Val(FrmSODeliveryChallan.gvChallanDetail.GetRowCellValue(i, "SOId"))
                Else
                    strSelectedSOId += "," & Val(FrmSODeliveryChallan.gvChallanDetail.GetRowCellValue(i, "SOId"))
                End If
            Next
        End If

        If strSelectedSOId <> "" Then
            strSelectedSOId = " And SOId Not In (" & strSelectedSOId & ")"
        End If

        sql_query = "select cast(0 As Bit) As YN, *,0.00 As IssueQty,'' As IssueRemark from View_SOMaster where SOPendingQty > 0 " _
            & "And LedgerId = " & Val(FrmSODeliveryChallan.cmbLedger.EditValue) & " And CId = " & M_CId & strSelectedSOId
        obj.LoadData(sql_query, ds)
        gcSOData.DataSource = ds.Tables(0)

        If ds.Tables(0).Rows.Count <= 0 Then
            MsgBox("No Data Found", MsgBoxStyle.Information)
            Me.Close()
            Exit Sub
        End If

        gvSOData.OptionsView.ColumnAutoWidth = False
        gvSOData.BestFitMaxRowCount = -1
        gvSOData.BestFitColumns()

        RestoreLayout(gvSOData, "SalesOrder_Selection")

        For Each col As GridColumn In gvSOData.Columns
            Select Case col.Name
                Case "colYN", "colIssueQty", "colIssueRemark"
                    col.OptionsColumn.AllowEdit = True
                    col.OptionsColumn.TabStop = False
                    col.OptionsColumn.ReadOnly = False
                    Exit Select
                Case Else
                    col.OptionsColumn.AllowEdit = False
                    col.OptionsColumn.TabStop = False
                    col.OptionsColumn.ReadOnly = True
                    Exit Select
            End Select
        Next

        gvSOData.Columns("IssueQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvSOData.Columns("SOPendingQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvSOData.Columns("SOQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvSOData.Columns("IssueQty").OptionsColumn.TabStop = True
        gvSOData.Columns("IssueQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvSOData.Columns("IssueQty").DisplayFormat.FormatString = "N3"
        gvSOData.Columns("SOPendingQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvSOData.Columns("SOPendingQty").DisplayFormat.FormatString = "N3"
        gvSOData.OptionsView.ShowFooter = True
        gvSOData.Columns("SOPendingQty").Summary.Clear()
        gvSOData.Columns("SOPendingQty").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "SOPendingQty", "{0:n3}")
        gvSOData.Columns("IssueQty").Summary.Clear()
        gvSOData.Columns("IssueQty").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IssueQty", "{0:n3}")
        gvSOData.UpdateSummary()


        'gvSOData.Columns("IssueQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        'gvSOData.Columns("SOPendingQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        'gvSOData.Columns("SOQty").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        'gvSOData.Columns("IssueQty").OptionsColumn.TabStop = True

        'gvSOData.Focus()
        'gvSOData.FocusedRowHandle = -1
        'gvSOData.FocusedColumn = gvSOData.Columns("IssueQty")
    End Sub

    Public Sub Formatgrid()
        gvSOData.Columns("SOId").Visible = False
        gvSOData.Columns("PONumber").Visible = False
        gvSOData.Columns("TotalAmt").Visible = False
        gvSOData.Columns("ItemType").Visible = False
        gvSOData.Columns("LedgerId").Visible = False
        gvSOData.Columns("SalesRate").Visible = False

        gvSOData.Columns("TItemCode").Caption = "Item Code"
        gvSOData.Columns("BarCode").Caption = "Barcode"
        gvSOData.Columns("TItemName").Caption = "Item Name"
        gvSOData.Columns("ItemSize").Caption = "Size"
        gvSOData.Columns("Qty").Caption = "Qty"
        ' gvSoData.Columns("ReceivedQty").Caption = "Received Qty"
        gvSOData.Columns("PurchaseRate").Caption = "Rate"
        gvSOData.Columns("ItemTotal").Caption = "Total Amt"
        gvSOData.Columns("PONo").Caption = "PO No."
        gvSOData.Columns("PODate").Caption = "PO Date"
        gvSOData.Columns("LedgerName").Caption = "Vendor Name"

        For i As Integer = 1 To gvSOData.Columns.Count - 1
            gvSOData.Columns(i).OptionsColumn.AllowEdit = False
            gvSOData.Columns(i).OptionsColumn.AllowFocus = False
        Next
    End Sub

    Public Sub setValue()
        Dim dtTmpGrid As New DataTable()
        dtTmpGrid = gcSOData.DataSource

        If dtTmpGrid.Select("YN = 'True'").Count <= 0 Then
            MsgBox("Please Select At least One Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim dtTmpDeliveryGrid As DataTable
        Dim dv As DataView = CType(FrmSODeliveryChallan.gvChallanDetail.DataSource, DataView)
        dtTmpDeliveryGrid = dv.ToTable()


        For Each dr As DataRow In dtTmpGrid.Select("YN = 'True'", "")
            dtTmpDeliveryGrid.Rows.Add()
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("SRNo") = dtTmpDeliveryGrid.Rows.Count
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("SOId") = Val(dr("SOId"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("SONo") = Val(dr("SONo"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("ItemId") = Val(dr("TItemId"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Qty") = Val(dr("IssueQty"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Rate") = Val(dr("SORate"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Amt") = Val(dr("IssueQty")) * Val(dr("SORate"))
            dtTmpDeliveryGrid.Rows(dtTmpDeliveryGrid.Rows.Count - 1)("Remark") = Trim(dr("IssueRemark"))
        Next
        FrmSODeliveryChallan.gcChallanDetail.DataSource = dtTmpDeliveryGrid.DefaultView
        Me.Close()
    End Sub


    Private Sub FillItemFilter()
        Dim dsItem As New DataSet
        sql_query = "SELECT TItemId, TItemCode, TItemName FROM tbl_TItemMaster ORDER BY TItemName"
        obj.LoadData(sql_query, dsItem)

        lkpF_ItemName.Properties.DataSource = dsItem.Tables(0)
        lkpF_ItemName.Properties.ValueMember = "TItemId"
        lkpF_ItemName.Properties.DisplayMember = "TItemName"
        lkpF_ItemName.Properties.Columns.Clear()
        lkpF_ItemName.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TItemId", "Id", 0))
        lkpF_ItemName.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TItemCode", "Item Code", 120))
        lkpF_ItemName.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TItemName", "Item Name", 250))
        lkpF_ItemName.Properties.Columns("TItemId").Visible = False
        lkpF_ItemName.Properties.PopupWidth = 450
    End Sub

#End Region

#Region "Events"

    Private Sub FrmSOSelection_FormClosing(sender As System.Object, e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Me.Dispose()
    End Sub

    Private Sub FrmSOSelection_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load




        FillItemFilter()
        gridfill()
        lkpF_ItemName.Focus()
        lkpF_ItemName.ShowPopup()
        'lkpF_ItemName.ShowPopup()

    End Sub

    Private Sub txtSONo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBillNo.TextChanged     'txtF_ItemCode.TextChanged
        gvSOData.Columns("SONo").FilterInfo = New ColumnFilterInfo("[SONo] = " & Val(txtBillNo.Text))
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        gvSOData.CloseEditor()
        gvSOData.PostEditor()
        gvSOData.UpdateCurrentRow()

        setValue()
        lkpF_ItemName.EditValue = Nothing
        lkpF_ItemName.Text = ""
        gvSOData.ActiveFilter.Clear()
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        gvSOData.ActiveFilter.Clear()
        Me.Close()
    End Sub
    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvSOData, "SalesOrder_Selection", Me)
    End Sub


    Private Sub gvSoData_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvSOData.CellValueChanged
        Dim dr As DataRow = gvSOData.GetFocusedDataRow

        Select Case gvSOData.FocusedColumn.FieldName
            Case "YN"
                If isApplyingFIFO = False Then
                    If dr("YN") = True Then
                        dr("IssueQty") = dr("SOPendingQty")
                    Else
                        dr("IssueQty") = 0
                    End If
                End If

            Case "IssueQty"
                If Val(dr("IssueQty")) > Math.Ceiling(dr("SOPendingQty")) Then
                    MsgBox("IssueQty Can't be greater then SOPendingQty", MsgBoxStyle.Information)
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

    Private Sub ChkAll_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ChkAll.Validating
        If ChkAll.Checked = True Then
            For i As Integer = 0 To gvSOData.RowCount - 1
                gvSOData.SetRowCellValue(i, "YN", 1)
                gvSOData.SetRowCellValue(i, "IssueQty", gvSOData.GetRowCellValue(i, "SOPendingQty"))
            Next
        Else
            For i As Integer = 0 To gvSOData.RowCount - 1
                gvSOData.SetRowCellValue(i, "YN", 0)
                gvSOData.SetRowCellValue(i, "IssueQty", 0)
            Next
        End If
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        dx_ExportToExcel(gvSOData)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        dx_RenameColumn(gvSOData)
    End Sub

    Private Sub txtF_ItemName_TextChanged(sender As Object, e As EventArgs)
        gvSOData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] Like '%" & Val(txtBillNo.Text) & "'")
    End Sub


    Private isApplyingFIFO As Boolean = False

    Private Sub ApplyFIFOIssueQty(totalQty As Decimal)
        If totalQty <= 0 Then Exit Sub

        Dim remaining As Decimal = totalQty

        'Total pending (only VISIBLE rows after filter)
        Dim totalPending As Decimal = 0D
        For vi As Integer = 0 To gvSOData.RowCount - 1
            Dim rh As Integer = gvSOData.GetVisibleRowHandle(vi)
            If rh < 0 Then Continue For

            totalPending += Convert.ToDecimal(Val(gvSOData.GetRowCellValue(rh, "SOPendingQty")))
        Next

        If remaining > totalPending Then
            MsgBox("Total Issue Qty is greater than total pending qty!", MsgBoxStyle.Information)
            Exit Sub
        End If

        isApplyingFIFO = True
        gvSOData.BeginUpdate()

        Try
            'FIFO: Oldest SO first (sorting still works with filter)
            gvSOData.ClearSorting()

            If gvSOData.Columns.ColumnByFieldName("SODate") IsNot Nothing Then
                gvSOData.Columns("SODate").SortOrder = DevExpress.Data.ColumnSortOrder.Ascending


            End If
            gvSOData.Columns("SOId").SortOrder = DevExpress.Data.ColumnSortOrder.Ascending

            'Clear old values (ONLY visible rows)
            For vi As Integer = 0 To gvSOData.RowCount - 1
                Dim rh As Integer = gvSOData.GetVisibleRowHandle(vi)
                If rh < 0 Then Continue For

                gvSOData.SetRowCellValue(rh, "IssueQty", 0D)
                gvSOData.SetRowCellValue(rh, "YN", False)
            Next

            'Distribute FIFO (ONLY visible rows)
            For vi As Integer = 0 To gvSOData.RowCount - 1
                If remaining <= 0 Then Exit For

                Dim rh As Integer = gvSOData.GetVisibleRowHandle(vi)
                If rh < 0 Then Continue For

                Dim pending As Decimal = Convert.ToDecimal(Val(gvSOData.GetRowCellValue(rh, "SOPendingQty")))
                If pending <= 0 Then Continue For

                Dim issue As Decimal = Math.Min(pending, remaining)

                gvSOData.SetRowCellValue(rh, "IssueQty", issue)
                gvSOData.SetRowCellValue(rh, "YN", (issue > 0D))

                remaining -= issue
            Next

        Finally
            gvSOData.EndUpdate()
            isApplyingFIFO = False
        End Try
    End Sub

    Private Sub btnApplyFIFO_Click(sender As Object, e As EventArgs) Handles btnApplyFIFO.Click
        ApplyFIFOIssueQty(Convert.ToDecimal(Val(txtTotalIssueQty.Text)))
        gvSOData.RefreshData()
        txtTotalIssueQty.Clear()
    End Sub




    Private Sub lkpItemFilter_EditValueChanged(sender As Object, e As EventArgs) Handles lkpF_ItemName.EditValueChanged
        If lkpF_ItemName.EditValue Is Nothing OrElse Val(lkpF_ItemName.EditValue) = 0 Then
            gvSOData.ActiveFilter.Clear()   'remove filter
            Exit Sub
        End If

        Dim itemId As Integer = Val(lkpF_ItemName.EditValue)

        'Filter PO grid by selected item
        gvSOData.ActiveFilterString = "[TItemId] = " & itemId
    End Sub
    Private Sub lkpF_ItemName_Leave(sender As Object, e As EventArgs) Handles lkpF_ItemName.Leave
        sender.backcolor = Color.White
    End Sub

    Private Sub lkpF_ItemName_GotFocus(sender As Object, e As EventArgs) Handles lkpF_ItemName.GotFocus
        sender.backcolor = Color.LightGreen
    End Sub
    Private Sub txtTotalIssueQty_Leave(sender As Object, e As EventArgs) Handles txtTotalIssueQty.Leave
        sender.backcolor = Color.White
    End Sub

    Private Sub txtTotalIssueQty_GotFocus(sender As Object, e As EventArgs) Handles txtTotalIssueQty.GotFocus
        sender.backcolor = Color.LightGreen
    End Sub





#End Region


End Class