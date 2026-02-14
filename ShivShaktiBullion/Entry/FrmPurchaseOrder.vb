Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmPurchaseOrder
#Region "Comments"
    'Name:ShivShaktiBullion
    'Created By:manav
    'Form:FrmLedgerMaster
    'Date:29/12/2025
#End Region

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim flg, Point As Boolean
#End Region

#Region "Function"
    Private Function GetPODateValue() As Object
        If dtpPODate.Checked Then
            Return dtpPODate.Value
        Else
            Return Date.Now
        End If
    End Function

    Private Function GetNextPONo() As Integer
        sql_query = "SELECT ISNULL(MAX(PONo), 0) + 1 AS NextPONo FROM tbl_PurchaseOrder"
        Dim result As Object = obj.ScalarExecute(sql_query)
        Return Convert.ToInt32(result)
    End Function

    Private Function IsPONoExists(poNo As Integer, poId As Integer) As Boolean
        sql_query = "SELECT COUNT(*) FROM tbl_PurchaseOrder " & "WHERE PONo = " & poNo & " AND POId <> " & poId
        Dim cnt As Integer = Convert.ToInt32(obj.ScalarExecute(sql_query))
        Return cnt > 0
    End Function

    'Private Function IsPONumberExists(poNumber As String, poId As Integer) As Boolean
    '    sql_query = "SELECT COUNT(*) FROM tbl_PurchaseOrder " & "WHERE PONumber = '" & poNumber.Replace("'", "''") & "'" & " AND POId <> " & poId
    '    Dim cnt As Integer = Convert.ToInt32(obj.ScalarExecute(sql_query))
    '    Return cnt > 0
    'End Function

    Private Function ValidateData() As Boolean
        If txtPONo.Text.Trim() = "" Then
            MsgBox("Purchase Order No. is required.", MsgBoxStyle.Information)
            txtPONo.Focus()
            Return False
        End If

        'If txtPONumber.Text.Trim() = "" Then
        '    MsgBox("Purchase Number is required.", MsgBoxStyle.Information)
        '    txtPONumber.Focus()
        '    Return False
        'End If

        Dim currentPOId As Integer = Val(lblPOId.Text)

        If IsPONoExists(Val(txtPONo.Text.Trim()), currentPOId) Then
            MsgBox("Purhase Order No already exists.", MsgBoxStyle.Information)
            txtPONo.Focus()
            Return False
        End If

        'If IsPONumberExists(txtPONumber.Text.Trim(), currentPOId) Then
        '    MsgBox("Purchase Order Number already exists.", MsgBoxStyle.Information)
        '    txtPONumber.Focus()
        '    Return False
        'End If

        If lkpVendorName.EditValue Is Nothing Then
            MsgBox("Please select a Vendor.", MsgBoxStyle.Information)
            lkpVendorName.Focus()
            Return False
        End If

        If lkpItemName.EditValue Is Nothing Then
            MsgBox("Please select a Item.", MsgBoxStyle.Information)
            lkpItemName.Focus()
            Return False
        End If

        If txtPOQty.Text.Trim() = "" OrElse Not IsNumeric(txtPOQty.Text.Trim()) Then
            MsgBox("Please Enter Purchase Qty.", MsgBoxStyle.Information)
            txtPOQty.Focus()
            Return False
        End If

        If txtPORate.Text.Trim() = "" OrElse Not IsNumeric(txtPORate.Text.Trim()) Then
            MsgBox("Purchase Rate must be numeric.", MsgBoxStyle.Information)
            txtPORate.Focus()
            Return False
        End If
        Return True
    End Function

    Private Function GetLocalIPAddress() As String
        Try
            Dim host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())
            For Each ip In host.AddressList
                If ip.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
                    Return ip.ToString()
                End If
            Next
        Catch
        End Try
        Return ""
    End Function

    Private Sub CalculateTotal()
        txtTotalRate.Text = (Val(txtPORate.Text) * Val(txtPOQty.Text)).ToString("N3")

    End Sub
#End Region

#Region "Method"
    Private Sub gridFill()
        ds.Clear()

        sql_query = "
SELECT *
FROM View_POMaster
WHERE cast(PODate As Date) BETWEEN '" & Format(dtpF_From.Value.Date, "yyyy-MM-dd") & "'
                  AND '" & Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'
ORDER BY POId DESC"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitMaxRowCount = -1
        gvData.BestFitColumns()

        gvData.Columns("POId").Visible = False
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
        gvData.Columns("PONumber").Caption = "PO Number"
        gvData.Columns("PODate").Caption = "PO Date"
        gvData.Columns("LedgerName").Caption = "Party Name"
        gvData.Columns("ItemName").Caption = "Item Name"
        gvData.Columns("POQty").Caption = "Qty"
        gvData.Columns("PORate").Caption = "Rate"
        gvData.Columns("POTotal").Caption = "Total"

        gvData.Columns("POQty").ColumnEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        gvData.Columns("POQty").ColumnEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("POQty").ColumnEdit.DisplayFormat.FormatString = "N3"
        gvData.Columns("POQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("POQty").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("PORate").ColumnEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        gvData.Columns("PORate").ColumnEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("PORate").ColumnEdit.DisplayFormat.FormatString = "N3"

        gvData.Columns("POPendingQty").ColumnEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        gvData.Columns("POPendingQty").ColumnEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("POPendingQty").ColumnEdit.DisplayFormat.FormatString = "N3"
        gvData.Columns("POPendingQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("POPendingQty").SummaryItem.DisplayFormat = "{0:N3}"


        gvData.Columns("POTotal").ColumnEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        gvData.Columns("POTotal").ColumnEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("POTotal").ColumnEdit.DisplayFormat.FormatString = "N3"
        gvData.Columns("POTotal").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("POTotal").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Record: {0}"

        gvData.Columns("POId").SortOrder = DevExpress.Data.ColumnSortOrder.Descending
        RestoreLayout(gvData, "frmPurchaseOrder")
    End Sub

    Public Sub ComboFillVendor(ByVal sql_query As String)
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

    Private Sub ClearSearch()
        txtS_LedgerName.Clear()
        txtS_ItemName.Clear()
    End Sub

    Public Sub ApplyLanguage()
        Select Case UCase(M_Language)
            Case "ENGLISH"

                lblPONo.Text = "PO No"
                lblPONumber.Text = "PO Number"
                lblPODate.Text = "PO Date"
                lblVendor.Text = "Party Name"
                lblAddress.Text = "Address"
                lblTItemId.Text = "Item Name"
                lblPOQty.Text = "Quantity"
                lblPORate.Text = "Rate"
                lblTotal.Text = "Total"
                lblRemark.Text = "Remark"


                Exit Select
            Case "GUJARATI"

                lblPONo.Text = "પી.ઓ. નં"
                lblPONumber.Text = "ખરીદી ઓર્ડર નં"
                lblPODate.Text = "ખરીદી તારીખ"
                lblVendor.Text = "પાર્ટી નામ"
                lblAddress.Text = "સરનામું"
                lblTItemId.Text = "વસ્તુનું નામ"
                lblPOQty.Text = "જથ્થો"
                lblPORate.Text = "દર"
                lblTotal.Text = "કુલ રકમ"
                lblRemark.Text = "નોંધ"


                Exit Select
            Case "HINDI"

                lblPONo.Text = "पी.ओ. नं"
                lblPONumber.Text = "खरीद आदेश नं"
                lblPODate.Text = "खरीद तारीख"
                lblVendor.Text = "पार्टी नाम"
                lblAddress.Text = "पता"
                lblTItemId.Text = "सामान का नाम"
                lblPOQty.Text = "मात्रा"
                lblPORate.Text = "दर"
                lblTotal.Text = "कुल राशि"
                lblRemark.Text = "टिप्पणी"


                Exit Select
        End Select
    End Sub

    Private Sub FillData(rowHandle As Integer)
        If rowHandle < 0 Then Exit Sub

        lblPOId.Text = gvData.GetRowCellValue(rowHandle, "POId").ToString()
        txtPONo.Text = gvData.GetRowCellValue(rowHandle, "PONo").ToString()
        txtPONumber.Text = gvData.GetRowCellValue(rowHandle, "PONumber").ToString()

        lkpVendorName.EditValue = gvData.GetRowCellValue(rowHandle, "LedgerId")
        lkpItemName.EditValue = gvData.GetRowCellValue(rowHandle, "TItemId")

        txtPOQty.Text = gvData.GetRowCellValue(rowHandle, "POQty").ToString()
        txtPORate.Text = gvData.GetRowCellValue(rowHandle, "PORate").ToString()
        txtTotalRate.Text = gvData.GetRowCellValue(rowHandle, "POTotal").ToString()

        txtRemark.Text = gvData.GetRowCellValue(rowHandle, "Remark").ToString()

        Dim PODateObj = gvData.GetRowCellValue(rowHandle, "PODate")
        If PODateObj IsNot DBNull.Value Then
            dtpPODate.Value = CDate(PODateObj)
            dtpPODate.Checked = True
        Else
            dtpPODate.Checked = False
        End If
    End Sub

    Private Sub ClearFieldsNewState()
        edit_ins = -1

        gbPurchase.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        lblPOId.Text = ""
        txtPONo.Clear()
        txtPONumber.Clear()
        txtPOQty.Clear()
        txtPORate.Clear()
        txtTotalRate.Clear()
        dtpPODate.Value = Today()

        txtRemark.Clear()
        dtpPODate.Checked = False
        lkpVendorName.EditValue = Nothing
        lkpItemName.EditValue = Nothing
    End Sub

    Private Sub insert()
        Try
            obj.Prepare("SP_PurchaseOrder_Insert", SpType.StoredProcedure)
            obj.AddCmdParameter("@PONo", Dtype.varchar, txtPONo.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@PONumber", Dtype.varchar, txtPONumber.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@PODate", Dtype.DateTime, GetPODateValue(), ParaDirection.Input, True)
            obj.AddCmdParameter("@LedgerId", Dtype.int, Val(lkpVendorName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@TItemId", Dtype.int, Val(lkpItemName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@POQty", Dtype.float, Val(txtPOQty.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@POPendingQty", Dtype.float, Val(txtPOQty.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@PORate", Dtype.float, txtPORate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@POTotal", Dtype.float, txtTotalRate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@Remark", Dtype.nvarchar, txtRemark.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedDtm", Dtype.DateTime, Date.Now, ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedSysName", Dtype.nvarchar, Environment.MachineName, ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedIP", Dtype.nvarchar, GetLocalIPAddress(), ParaDirection.Input, True)
            obj.ExecuteCommand()
            MsgBox("Purchase Order saved successfully.", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("Error saving data: " & ex.Message, MsgBoxStyle.Critical)
            obj.LogError(ex.Message, ex.StackTrace)
        End Try
    End Sub
    Private Sub edit()
        Try
            If lblPOId.Text.Trim() = "" Then
                MsgBox("Invalid record selected.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            obj.Prepare("SP_PurchaseOrder_Update", SpType.StoredProcedure)
            obj.AddCmdParameter("@POId", Dtype.int, Val(lblPOId.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@PONo", Dtype.varchar, txtPONo.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@PONumber", Dtype.varchar, txtPONumber.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@PODate", Dtype.DateTime, GetPODateValue(), ParaDirection.Input, True)
            obj.AddCmdParameter("@LedgerId", Dtype.int, Val(lkpVendorName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@TItemId", Dtype.int, Val(lkpItemName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@POQty", Dtype.float, txtPOQty.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@POPendingQty", Dtype.float, Val(txtPOQty.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@PORate", Dtype.float, txtPORate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@POTotal", Dtype.float, txtTotalRate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@Remark", Dtype.nvarchar, txtRemark.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedDtm", Dtype.DateTime, Date.Now, ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedSysName", Dtype.nvarchar, Environment.MachineName, ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedIP", Dtype.nvarchar, GetLocalIPAddress(), ParaDirection.Input, True)
            obj.ExecuteCommand()
            MsgBox("Purchase Order update successfully.", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("Error saving data: " & ex.Message, MsgBoxStyle.Critical)
            obj.LogError(ex.Message, ex.StackTrace)
        End Try
    End Sub

    Private Sub DeleteData()
        If lblPOId.Text.Trim() = "" Then
            MsgBox("Please select a record to delete.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this Purchase Order?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = DialogResult.No Then
            Exit Sub
        End If

        Try
            obj.Prepare("SP_PurchaseOrder_delete", SpType.StoredProcedure)
            obj.AddCmdParameter("@POId", Dtype.int, Val(lblPOId.Text), ParaDirection.Input, True)
            obj.ExecuteCommand()
            MsgBox("Purchase Order deleted successfully.", MsgBoxStyle.Information)
            ClearFieldsNewState()

        Catch ex As Exception
            MsgBox("Error deleting record: " & ex.Message, MsgBoxStyle.Critical)
            obj.LogError(ex.Message, ex.StackTrace)
        End Try
        RefreshClickTime()
    End Sub
#End Region

#Region "Event"
    Private Sub LoadTime()
        ComboFillItem(lkpItemName, "SELECT TItemId, TItemName FROM tbl_TItemMaster ORDER BY TItemName")
        ComboFillVendor("SELECT LedgerId, LedgerName, Address1, Address2, City, PhoneNo FROM tbl_LedgerMaster WHERE G_Id = 6 ORDER BY LedgerName")
        lkpVendorName.Properties.Columns("LedgerName").Width = 350
        gridFill()

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        gcData.Enabled = True
        gbPurchase.Enabled = False
    End Sub

    Private Sub AddClickTime()
        gbPurchase.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        edit_ins = 1
        txtPONo.Focus()
        txtPONo.Text = GetNextPONo()
    End Sub

    Private Sub EditClickTime()
        gbPurchase.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        edit_ins = 0
        txtPONo.Focus()
    End Sub

    Private Sub CancleClickTime()
        gbPurchase.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnCancel.Enabled = True
        btnExit.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnRefresh.Enabled = True
        btnSave.Enabled = False

        ClearFieldsNewState()
        ClearSearch()
    End Sub

    Private Sub SaveClickTime()
        btnAdd.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnRefresh.Enabled = True
        btnSave.Enabled = True

        ClearFieldsNewState()
        gridFill()
    End Sub

    Private Sub DeleteClickTime()
        gridFill()
        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = True
        btnExit.Enabled = True
        btnSave.Enabled = False
        btnCancel.Enabled = True

        DeleteData()
    End Sub

    Private Sub RefreshClickTime()
        ClearSearch()
        gridFill()
    End Sub

    Private Sub txtPONo_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPONo.KeyPress, dtpPODate.KeyPress, txtPONumber.KeyPress, txtPOQty.KeyPress, txtPORate.KeyPress, lkpItemName.KeyPress, lkpVendorName.KeyPress, txtRemark.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub FrmPurchaseOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        ApplyLanguage()
        LoadTime()
        LoadPurchaseQtyDetail()
    End Sub
    Private Sub LoadPurchaseQtyDetail()
        Dim dsLocal As New DataSet()

        sql_query = "SELECT TItemId, ItemName, SUM(POQty) AS TotalSaleQty " & "FROM View_POMaster " & "GROUP BY TItemId, ItemName " & "ORDER BY ItemName"
        obj.LoadData(sql_query, dsLocal)

        If dsLocal.Tables.Count > 0 Then
            gcPurchaseQtyDetail.DataSource = dsLocal.Tables(0)
            gvPurchaseQtyDetail.Columns("TItemId").Visible = False
        End If
    End Sub

    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        If gvData.FocusedRowHandle < 0 Then Exit Sub
        FillData(gvData.FocusedRowHandle)
        EditClickTime()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToAdd("PURCHASE ORDER") = False Then
            MsgBox("Unable To Add New Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        AddClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("PURCHASE ORDER") = False Then
            MsgBox("Unable To Edit Record", MsgBoxStyle.Information)
            Exit Sub
        End If
        If lblPOId.Text.Trim() = "" Then
            MsgBox("Please select a record to modify.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        EditClickTime()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateData() Then Exit Sub

        If edit_ins = 1 Then
            insert()
        Else
            edit()
        End If
        ClearFieldsNewState()
        gridFill()
        SaveClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("PURCHASE ORDER") = False Then
            MsgBox("Unable To Delete Record", MsgBoxStyle.Information)
            Exit Sub
        End If
        DeleteClickTime()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        CancleClickTime()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If edit_ins = -1 Then
            Me.Close()
        Else
            If MsgBox("Sure To Exit Without Saving Data ?", MsgBoxStyle.YesNo) = DialogResult.Yes Then
                Me.Close()
            End If
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshClickTime()
    End Sub

    Private Sub txtPOQty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPOQty.KeyPress, txtPORate.KeyPress
        If e.KeyChar = Chr(13) Then
            If Trim(sender.Text) = "" Then
                sender.Text = "0"
            End If
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If
        If Not sender.Text.Contains(".") Then
            Point = False
        End If
        If e.KeyChar = Chr(46) And Point = False Then
            Point = True
            Exit Sub
        End If
        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    'Private Sub txtPORate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPORate.KeyPress
    '    If Not Char.IsControl(e.KeyChar) AndAlso
    '   Not Char.IsDigit(e.KeyChar) AndAlso
    '   e.KeyChar <> "."c Then
    '        e.Handled = True
    '    End If

    '    If e.KeyChar = "."c AndAlso txtPORate.Text.Contains(".") Then
    '        e.Handled = True
    '    End If
    'End Sub

    Private Sub txtS_ItemName_TextChanged(sender As Object, e As EventArgs) Handles txtS_ItemName.TextChanged
        gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtS_ItemName.Text & "%'")
    End Sub

    Private Sub txtS_LedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtS_LedgerName.TextChanged
        gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtS_LedgerName.Text & "%'")
    End Sub

    Private Sub txtPORate_TextChanged(sender As Object, e As EventArgs) Handles txtPORate.TextChanged
        CalculateTotal()
    End Sub

    Private Sub txtPOQty_TextChanged(sender As Object, e As EventArgs) Handles txtPOQty.TextChanged
        CalculateTotal()
    End Sub

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip2.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub lkpVendorName_Enter(sender As Object, e As EventArgs) Handles lkpVendorName.Enter
        lkpVendorName.ShowPopup()
    End Sub

    Private Sub lkpItemName_Enter(sender As Object, e As EventArgs) Handles lkpItemName.Enter
        lkpItemName.ShowPopup()
    End Sub

    Private Sub lkpVendorName_EditValueChanged(sender As Object, e As EventArgs) _
    Handles lkpVendorName.EditValueChanged

        If lkpVendorName.EditValue Is Nothing _
        OrElse Val(lkpVendorName.EditValue) = 0 Then
            txtAddress.Clear()
            Exit Sub
        End If

        Dim dsLedger As New DataSet

        sql_query = "SELECT Address1, Address2, City, PhoneNo " & "FROM tbl_LedgerMaster " & "WHERE LedgerId = " & Val(lkpVendorName.EditValue)
        obj.LoadData(sql_query, dsLedger)
        txtAddress.Text = lkpVendorName.GetColumnValue("Address1") & ", " & lkpVendorName.GetColumnValue("Address2") & ", " & lkpVendorName.GetColumnValue("City") & ", " & vbCrLf & "Mobile No: " & lkpVendorName.GetColumnValue("PhoneNo")
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub

    Private Sub RenameFieldToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmPurchaseOrder", Me)
    End Sub



    Private Sub lkpVendorName_DoubleClick(sender As Object, e As EventArgs) Handles lkpVendorName.DoubleClick
        M_callingForm_LedgerHelp = "frmPurchesOrder"
        Dim frm As New FrmLedgerMaster()
        frm.Show()
    End Sub



    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
        If gvData.FocusedRowHandle < 0 Then Exit Sub

        FillData(gvData.FocusedRowHandle)
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnAdd.Enabled = False
    End Sub

#End Region
End Class