Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Grid
Imports ShivShaktiBullion.Bullion.DB
Imports Stimulsoft.Report

Public Class FrmSODeliveryChallan

#Region "Comments"
    'Name:ShivShaktiBulion
    'Created By:smit
    'Form:FrmSalesInvoice
    'Date:13/01/2026
#End Region

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim dsCmb As New Data.DataSet
    Dim obj As New DBManager
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim oldvalue As Decimal
    Dim dtChallanDetail As New Data.DataTable
#End Region

#Region "Method"
    Public Sub ComboFill(ByVal sql As String)
        Dim dsCmb As New Data.DataSet
        dsCmb.Clear()
        sql_query = sql
        obj.LoadData(sql_query, dsCmb)
        cmbChType.DataSource = dsCmb.Tables(0).DefaultView
        cmbChType.ValueMember = dsCmb.Tables(0).Columns(0).ToString
        cmbChType.DisplayMember = dsCmb.Tables(0).Columns(1).ToString
        dsCmb.Dispose()
    End Sub

    Public Sub ComboFill_Ledger()
        Dim dsLedger As New DataSet()
        sql_query = "Select LedgerId, LedgerCode, LedgerName, MobileNo, Address1, Address2, City, State, Pincode, GSTNo From tbl_LedgerMaster Where G_Id In (11) And CId = " & M_CId & " Order By LedgerName"

        obj.LoadData(sql_query, dsLedger)
        cmbLedger.Properties.DataSource = dsLedger.Tables(0)
        cmbLedger.Properties.ValueMember = "LedgerId"
        cmbLedger.Properties.DisplayMember = "LedgerName"
        cmbLedger.Properties.PopulateViewColumns()
        cmbLedger.Properties.View.Columns("LedgerId").Visible = False
        cmbLedger.Properties.View.Columns("LedgerCode").Visible = False
        cmbLedger.Properties.View.Columns("Address1").Visible = False
        cmbLedger.Properties.View.Columns("Address2").Visible = False
        cmbLedger.Properties.View.Columns("LedgerName").Caption = "Customer Name"
        cmbLedger.Properties.View.Columns("LedgerName").Width = 250
        cmbLedger.Properties.View.Columns("MobileNo").Width = 150
        cmbLedger.Properties.View.OptionsView.ColumnAutoWidth = True
        AddHandler cmbLedger.Properties.View.CustomRowFilter, AddressOf Ledger_CustomRowFilter
        cmbLedger.Properties.View.BestFitColumns()
    End Sub
    Private Sub Ledger_CustomRowFilter(sender As Object, e As DevExpress.XtraGrid.Views.Base.RowFilterEventArgs)
        Dim view = TryCast(sender, DevExpress.XtraGrid.Views.Grid.GridView)
        If view Is Nothing Then Exit Sub

        'User typed text (Find Panel)
        Dim findText As String = Convert.ToString(view.FindFilterText)
        If String.IsNullOrWhiteSpace(findText) Then Exit Sub

        'Space remove + lower
        Dim key As String = findText.Replace(" ", "").ToLower()

        'Row LedgerName
        Dim nameObj = view.GetListSourceRowCellValue(e.ListSourceRow, "LedgerName")
        Dim nameVal As String = If(nameObj Is Nothing, "", nameObj.ToString()).Replace(" ", "").ToLower()

        'Match check
        If Not nameVal.Contains(key) Then
            e.Visible = False
            e.Handled = True
        End If
    End Sub

    Public Sub fillItem()
        Dim tmpds As New Data.DataSet
        sql_query = "Select TItemId, TItemCode As ItemCode, TItemName As ItemName from tbl_TItemMaster Order by TItemCode ASC"
        obj.LoadData(sql_query, tmpds)

        RepItemId.DataSource = tmpds.Tables(0)
        RepItemId.ValueMember = "TItemId"
        RepItemId.DisplayMember = "ItemName"
        RepItemId.PopulateViewColumns()
        RepItemId.View.Columns("ItemName").Width = 300
    End Sub

    Public Sub GetDataTable_ChallanDetail()

        dtChallanDetail = New DataTable()

        dtChallanDetail.Columns.Add("SRNo", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("ChDetailId", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("ChId", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("SOId", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("SONo", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("ItemId", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("Qty", GetType(Double)).DefaultValue = 0
        dtChallanDetail.Columns.Add("Rate", GetType(Double)).DefaultValue = 0
        dtChallanDetail.Columns.Add("Amt", GetType(Double)).DefaultValue = 0
        dtChallanDetail.Columns.Add("Remark", GetType(String)).DefaultValue = ""
        dtChallanDetail.Columns.Add("CreatedBy", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("CreatedDtm", GetType(DateTime)).DefaultValue = DBNull.Value
        dtChallanDetail.Columns.Add("CreatedSysName", GetType(String)).DefaultValue = ""
        dtChallanDetail.Columns.Add("CreatedIP", GetType(String)).DefaultValue = ""
        dtChallanDetail.Columns.Add("ModifiedBy", GetType(Integer)).DefaultValue = 0
        dtChallanDetail.Columns.Add("ModifiedDtm", GetType(DateTime)).DefaultValue = DBNull.Value
        dtChallanDetail.Columns.Add("ModifiedSysName", GetType(String)).DefaultValue = ""
        dtChallanDetail.Columns.Add("ModifiedIP", GetType(String)).DefaultValue = ""

        'dtChallanDetail.Rows.Add()
        gcChallanDetail.DataSource = dtChallanDetail
        gvChallanDetail.BestFitColumns()
        gvChallanDetail.OptionsView.ColumnAutoWidth = False

        gvChallanDetail.Columns("ChDetailId").Visible = False
        gvChallanDetail.Columns("ChId").Visible = False

        RestoreLayout(gvChallanDetail, "FrmDeliveryChallan_Detail")
    End Sub


    Public Sub loadtime()
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        ComboFill("Select MiscId , MiscName From Tbl_MiscMaster Where CId = " & M_CId & " And MiscType In ('CHALLAN TYPE') Order By MiscName")
        ComboFill_Ledger()
        'GetDataTable_ChallanDetail()
        fillItem()

        gridfill()
        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        gcData.Enabled = True
        gbMainDetail.Enabled = False
    End Sub

    Public Sub addClickTime()
        edit_ins = 1

        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        gbMainDetail.Enabled = True

        GetDataTable_ChallanDetail()

        cmbChType.SelectedItem = 0
        GetChNo()
        txtChNo.Focus()
        ' cmbChType.Focus()
        'cmbChType.DroppedDown = True
    End Sub

    Public Sub editClickTime()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        edit_ins = 0
    End Sub

    Public Sub clearFields_NewState()
        gcChallanDetail.DataSource = Nothing
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        btnAdd.Focus()

        cmbChType.Text = ""
        txtChNo.Clear()
        txtChNumber.Clear()
        cmbLedger.EditValue = 0
        txtAddress.Clear()
        txtCreditdays.Clear()
        txtRemark.Clear()
    End Sub

    Public Sub saveClickTime()
        gridfill()
        clearFields_NewState()
    End Sub

    Public Sub deleteClickTime()
        gridfill()
        clearFields_NewState()
    End Sub

    Public Sub del()
        'Delete ChallanDetail and Update SOPendingQty
        For i As Integer = 0 To gvChallanDetail.RowCount - 1
            DeleteDetail(i)
        Next

        'Delete master
        sql_query = "Delete From Tbl_DeliveryChallanMaster Where ChId = " & Val(lblChId.Text)
        obj.QueryExecute(sql_query)

    End Sub

    Public Sub cancelClickTime()
        clearFields_NewState()
    End Sub

    Public Sub exitClickTime()
        If edit_ins = -1 Then
            Me.Close()
        Else
            Dim dr As DialogResult
            dr = MsgBox("Sure To Exit Without Saving Data ?", MsgBoxStyle.YesNo)
            If dr = Windows.Forms.DialogResult.Yes Then
                Me.Close()
            End If
        End If
    End Sub

    Public Sub gridfill()
        ds.Clear()
        Dim _filter As String
        If Trim(txtF_LedgerName.Text) <> "" Then
            _filter = " And (ChNo = " & Val(txtF_LedgerName.Text) & " OR LedgerName Like '%" & Trim(txtF_LedgerName.Text).Replace(" ", "%").Replace("'", "''") & "%')"

        End If

        If Trim(txtF_SONo.Text) <> "" Then
            _filter &= " And ChId In (Select ChId From View_DeliveryChallanDetail Where SONo Like '%" & Trim(txtF_SONo.Text) & "%')"
        End If


        sql_query = "Select * From View_DeliveryChallanMaster Where ChDate Between '" & Format(dtpF_From.Value, M_DTMforQuery) & "' And '" & Format(dtpF_To.Value, M_DTMforQuery) & "'" _
                   & " And CId = " & M_CId & _filter
        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
        gvData.BestFitMaxRowCount = -1

        gvData.Columns("TotalQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("TotalQty").DisplayFormat.FormatString = "N3"

        gvData.Columns("TotalQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("TotalQty").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("TotalAmount").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("TotalAmount").DisplayFormat.FormatString = "N3"

        gvData.Columns("TotalAmount").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("TotalAmount").SummaryItem.DisplayFormat = "{0:N3}"



        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "FrmDeliveryChallan")
    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblChId.Text = gvData.GetFocusedRowCellValue("ChId")
        cmbChType.Text = gvData.GetFocusedRowCellValue("ChType")
        txtChNo.Text = gvData.GetFocusedRowCellValue("ChNo")
        txtChNumber.Text = gvData.GetFocusedRowCellValue("ChNumber")
        dtpChDate.Value = gvData.GetFocusedRowCellValue("ChDate")
        cmbLedger.EditValue = gvData.GetFocusedRowCellValue("LedgerId")
        dtpDocDate.Value = gvData.GetFocusedRowCellValue("DocDate")
        txtCreditdays.Text = gvData.GetFocusedRowCellValue("CDays")
        dtpDueDate.Text = gvData.GetFocusedRowCellValue("DueDate")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark")

        fillChallanDetail()
    End Sub

    Public Sub fillChallanDetail()
        Dim dsdetail As New Data.DataSet
        sql_query = "Select * From View_DeliveryChallanDetail Where ChId = " & Val(lblChId.Text)
        obj.LoadData(sql_query, dsdetail)

        GetDataTable_ChallanDetail()

        For i As Integer = 0 To dsdetail.Tables(0).Rows.Count - 1
            dtChallanDetail.Rows.Add()
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("SRNo") = i + 1
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ChDetailId") = dsdetail.Tables(0).Rows(i)("ChDetailId")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ChId") = dsdetail.Tables(0).Rows(i)("ChId")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("SOId") = dsdetail.Tables(0).Rows(i)("SOId")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("SONo") = dsdetail.Tables(0).Rows(i)("SONo")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ItemId") = dsdetail.Tables(0).Rows(i)("TItemId")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("Qty") = dsdetail.Tables(0).Rows(i)("Qty")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("Rate") = dsdetail.Tables(0).Rows(i)("Rate")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("Amt") = dsdetail.Tables(0).Rows(i)("Amt")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("Remark") = dsdetail.Tables(0).Rows(i)("Remark")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("CreatedBy") = dsdetail.Tables(0).Rows(i)("CreatedBy")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("CreatedDtm") = dsdetail.Tables(0).Rows(i)("CreatedDtm")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("CreatedSysName") = dsdetail.Tables(0).Rows(i)("CreatedSysName")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("CreatedIP") = dsdetail.Tables(0).Rows(i)("CreatedIP")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ModifiedBy") = dsdetail.Tables(0).Rows(i)("ModifiedBy")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ModifiedDtm") = dsdetail.Tables(0).Rows(i)("ModifiedDtm")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ModifiedSysName") = dsdetail.Tables(0).Rows(i)("ModifiedSysName")
            dtChallanDetail.Rows(dtChallanDetail.Rows.Count - 1)("ModifiedIP") = dsdetail.Tables(0).Rows(i)("ModifiedIP")
        Next
        gcChallanDetail.DataSource = dtChallanDetail.DefaultView

        gvChallanDetail.BestFitColumns()
        gvChallanDetail.OptionsView.ColumnAutoWidth = False

        'gvChallanDetail.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        'gvChallanDetail.Columns("LedgerName").SummaryItem.DisplayFormat = "Total{0}"

        RestoreLayout(gvChallanDetail, "FrmDeliveryChallan_Detail")
    End Sub

    Public Sub Insert()
        obj.Prepare("SP_Insert_DeliveryChallanMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsChNo", Dtype.int, Val(txtChNo.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsChNumber", Dtype.nvarchar, Trim(txtChNumber.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsChType", Dtype.varchar, Trim(cmbChType.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsChDate", Dtype.DateTime, Format(dtpChDate.Value, M_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDocDate", Dtype.DateTime, Format(dtpDocDate.Value, M_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCDays", Dtype.int, Val(txtCreditdays.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDueDate", Dtype.DateTime, Format(dtpDueDate.Value, M_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsLedgerId", Dtype.int, Val(cmbLedger.EditValue), ParaDirection.Input, True)
        Dim tot As Decimal = CDec(Val(gvChallanDetail.Columns("Amt").SummaryText))
        'tot = Math.Round(tot, 0, MidpointRounding.AwayFromZero)

        obj.AddCmdParameter("@InsTotalAmount", Dtype.float, Format(Math.Round(tot, 0, MidpointRounding.AwayFromZero), "0"), ParaDirection.Input, True)
        ' obj.AddCmdParameter("@InsTotalAmount", Dtype.float, Val(gvChallanDetail.Columns("Amt").SummaryText), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark", Dtype.nvarchar, Trim(txtRemark.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCId", Dtype.int, M_CId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedSysName", Dtype.varchar, M_GetPCName, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedIP", Dtype.varchar, M_GetPCIPAddress, ParaDirection.Input, True)
        Dim _ChId As Integer = obj.ExecuteCommand_GET()

        'Insert Details
        For i As Integer = 0 To gvChallanDetail.RowCount - 1
            Insert_ChallanDetail(i, _ChId)
        Next

    End Sub

    Public Sub Insert_ChallanDetail(ByVal tmpRow As Integer, ByVal tmpchId As Integer)
        obj.Prepare("SP_Insert_DeliveryChallanDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsChId", Dtype.int, tmpchId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSOId", Dtype.int, Val(gvChallanDetail.GetRowCellValue(tmpRow, "SOId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsItemId", Dtype.int, Val(gvChallanDetail.GetRowCellValue(tmpRow, "ItemId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsQty", Dtype.float, Val(gvChallanDetail.GetRowCellValue(tmpRow, "Qty")), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRate", Dtype.float, Val(gvChallanDetail.GetRowCellValue(tmpRow, "Rate")), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsAmt", Dtype.float, Val(gvChallanDetail.GetRowCellValue(tmpRow, "Amt")), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark", Dtype.nvarchar, Trim(gvChallanDetail.GetRowCellValue(tmpRow, "Remark")), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedSysName", Dtype.varchar, M_GetPCName, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedIP", Dtype.varchar, M_GetPCIPAddress, ParaDirection.Input, True)
        obj.ExecuteCommand()

        'Update PendingQty in SOMaster
        sql_query = "Select IsNull(Sum(Qty),0) From Tbl_DeliveryChallanDetail Where SOId = " & Val(gvChallanDetail.GetRowCellValue(tmpRow, "SOId"))
        Dim TotaldeliQty As Decimal = obj.ScalarExecute(sql_query)

        sql_query = "Update tbl_SalesOrder SET SOPendingQty = SOQty - " & TotaldeliQty & " Where SOId = " & Val(gvChallanDetail.GetRowCellValue(tmpRow, "SOId"))
        obj.QueryExecute(sql_query)

    End Sub

    Public Sub edit()
        obj.Prepare("SP_Update_DeliveryChallanMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpChId", Dtype.int, Val(lblChId.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpChNo", Dtype.int, Val(txtChNo.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpChNumber", Dtype.nvarchar, Trim(txtChNumber.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpChType", Dtype.varchar, Trim(cmbChType.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpChDate", Dtype.DateTime, Format(dtpChDate.Value, M_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDocDate", Dtype.DateTime, Format(dtpDocDate.Value, M_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpCDays", Dtype.int, Val(txtCreditdays.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDueDate", Dtype.DateTime, Format(dtpDueDate.Value, M_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpLedgerId", Dtype.int, Val(cmbLedger.EditValue), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpTotalAmount", Dtype.float, Val(gvChallanDetail.Columns("Amt").SummaryText), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpRemark", Dtype.nvarchar, Trim(txtRemark.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpCId", Dtype.int, M_CId, ParaDirection.Input, True)
        obj.AddCmdParameter("@UpModifiedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
        obj.AddCmdParameter("@UpModifiedSysName", Dtype.varchar, M_GetPCName, ParaDirection.Input, True)
        obj.AddCmdParameter("@UpModifiedIP", Dtype.varchar, M_GetPCIPAddress, ParaDirection.Input, True)
        obj.ExecuteCommand_GET()

        For i As Integer = 0 To gvChallanDetail.RowCount - 1
            If gvChallanDetail.GetRowCellValue(i, "ChDetailId") > 0 Then
                edit_ChallanDetail(i)
            Else
                Insert_ChallanDetail(i, Val(lblChId.Text))
            End If
        Next
    End Sub

    Public Sub edit_ChallanDetail(ByVal tmpRow As Integer)
        obj.Prepare("SP_Update_DeliveryChallanDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpChDetailId", Dtype.int, Val(gvChallanDetail.GetRowCellValue(tmpRow, "ChDetailId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSOId", Dtype.int, Val(gvChallanDetail.GetRowCellValue(tmpRow, "SOId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpItemId", Dtype.int, Val(gvChallanDetail.GetRowCellValue(tmpRow, "ItemId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpQty", Dtype.float, Val(gvChallanDetail.GetRowCellValue(tmpRow, "Qty")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpRate", Dtype.float, Val(gvChallanDetail.GetRowCellValue(tmpRow, "Rate")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpAmt", Dtype.float, Val(gvChallanDetail.GetRowCellValue(tmpRow, "Amt")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpRemark", Dtype.nvarchar, Trim(gvChallanDetail.GetRowCellValue(tmpRow, "Remark")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpModifiedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
        obj.AddCmdParameter("@UpModifiedSysName", Dtype.varchar, M_GetPCName, ParaDirection.Input, True)
        obj.AddCmdParameter("@UpModifiedIP", Dtype.varchar, M_GetPCIPAddress, ParaDirection.Input, True)
        obj.ExecuteCommand_GET()

        'Fetch DeliveryQty in SOMaster
        sql_query = "Select IsNull(Sum(Qty),0) From Tbl_DeliveryChallanDetail Where SOId = " & Val(gvChallanDetail.GetRowCellValue(tmpRow, "SOId"))
        Dim TotaldeliQty As Decimal = obj.ScalarExecute(sql_query)

        sql_query = "Update tbl_SalesOrder SET SOPendingQty = SOQty - " & TotaldeliQty & " Where SOId = " & Val(gvChallanDetail.GetRowCellValue(tmpRow, "SOId"))
        obj.ScalarExecute(sql_query)
    End Sub

    Public Sub GetChNo()
        sql_query = "Select IsNull(Max(ChNo),0) + 1 From Tbl_DeliveryChallanMaster Where ChDate Between '" & Format(dtpF_From.Value, M_DTMforQuery) & "' And '" & Format(dtpF_To.Value, M_DTMforQuery) & "'" _
                   & " And CId = " & M_CId & " And ChType = '" & Trim(cmbChType.Text) & "'"
        txtChNo.Text = obj.ScalarExecute(sql_query)
        txtChNumber.Text = txtChNo.Text
    End Sub
#End Region

#Region "Event"

    Private Sub ExperttoExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExperttoExcelToolStripMenuItem.Click
        dx_ExportToExcel(gvData)
    End Sub

    Private Sub RenameFieldToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem.Click
        dx_RenameColumn(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmDeliveryChallan", Me)
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        dx_ExportToExcel(gvChallanDetail)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        dx_RenameColumn(gvChallanDetail)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvChallanDetail, "FrmDeliveryChallan_Detail", Me)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToAdd("SO DELIVERY CHALLAN") = False Then
            MsgBox("Unable To Add Record", MsgBoxStyle.Information)
            Exit Sub
        End If
        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("SO DELIVERY CHALLAN") = False Then
            MsgBox("Unable To Edit Record", MsgBoxStyle.Information)
            Exit Sub
        End If
        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbChType.SelectedIndex = -1 Then
            MsgBox("Please Select Challan Type", MsgBoxStyle.Information)
            cmbChType.Focus()
            Exit Sub
        End If

        If txtChNo.Text = "" Then
            MsgBox("Please Specify ChallanNo", MsgBoxStyle.Information)
            txtChNo.Focus()
            Exit Sub
        End If

        If cmbLedger.EditValue = 0 Then
            MsgBox("Please Select Customer Name", MsgBoxStyle.Information)
            cmbLedger.Focus()
            cmbLedger.ShowPopup()
            Exit Sub
        End If

        If gvChallanDetail.RowCount = 0 Then
            MsgBox("Please Select SO", MsgBoxStyle.Information)
            cmbLedger.Focus()
            cmbLedger.ShowPopup()
            Exit Sub
        End If

        'If txtCreditdays.Text = "" Then
        '    MsgBox("Please Specify CreditDays", MsgBoxStyle.Information)
        '    txtCreditdays.Focus()
        '    Exit Sub
        'End If



        If IsChallanAlreadyExists() Then
            MsgBox("Challan is already exist!", MsgBoxStyle.Information)
            txtChNo.Focus()
            Exit Sub
        End If





        If edit_ins = 1 Then
            Insert()
        Else
            edit()
        End If

        saveClickTime()
    End Sub
    Private Function IsChallanAlreadyExists() As Boolean
        Dim q As String = "Select Count(*) From Tbl_DeliveryChallanMaster " &
                      "Where CId = " & M_CId & " " &
                      "And ChNo = " & Val(txtChNo.Text)

        'Edit mode માં પોતાનો record ignore કરવો
        If Val(lblChId.Text) > 0 Then
            q &= " And ChId <> " & Val(lblChId.Text)
        End If

        Dim cnt As Integer = Val(obj.ScalarExecute(q))
        Return (cnt > 0)
    End Function

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub FrmDeliveryChallan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()
    End Sub

    Private Sub cmbChType_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmbChType.Validating
        If edit_ins = 1 Then
            GetChNo()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("SO DELIVERY CHALLAN") = False Then
            MsgBox("Unable To Delete Record", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete Entry ?", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            deleteClickTime()
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        cancelClickTime()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        exitClickTime()
    End Sub

    Private Sub cmbLedger_EditValueChanged(sender As Object, e As EventArgs) Handles cmbLedger.EditValueChanged

        If Val(cmbLedger.EditValue) <> 0 Then
            Dim lkpLedger As SearchLookUpEdit = TryCast(sender, SearchLookUpEdit)
            txtAddress.Text = lkpLedger.Properties.View.GetFocusedRowCellValue("Address1") & ", " & lkpLedger.Properties.View.GetFocusedRowCellValue("Address2") & ", " & lkpLedger.Properties.View.GetFocusedRowCellValue("City") & ", " & vbCrLf & "Mobile No: " & lkpLedger.Properties.View.GetFocusedRowCellValue("MobileNo")
            'SendKeys.Send("{Tab}")
            If Val(lblChId.Text) = 0 Then
                FrmSOSelection.ShowDialog()
            End If
        End If
    End Sub

    Private Sub cmbChType_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemark.KeyPress, txtCreditdays.KeyPress, txtChNumber.KeyPress, txtChNo.KeyPress, txtAddress.KeyPress, dtpDueDate.KeyPress, dtpDocDate.KeyPress, dtpChDate.KeyPress, cmbLedger.KeyPress, cmbChType.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbLedger_Enter(sender As Object, e As EventArgs) Handles cmbLedger.Enter
        cmbLedger.ShowPopup()
    End Sub

    Private Sub gvChallanDetail_ShownEditor(sender As Object, e As EventArgs) Handles gvChallanDetail.ShownEditor
        Dim view As GridView = TryCast(sender, GridView)
        view.GridControl.BeginInvoke(New MethodInvoker(Sub()
                                                           Dim edit As DevExpress.XtraEditors.PopupBaseEdit = TryCast(view.ActiveEditor, DevExpress.XtraEditors.PopupBaseEdit)
                                                           If edit Is Nothing Then
                                                               Return
                                                           End If
                                                           edit.ShowPopup()
                                                       End Sub))
    End Sub

    Private Sub dtpDocDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDocDate.ValueChanged, txtCreditdays.TextChanged
        dtpDueDate.Value = dtpDocDate.Value.AddDays(Val(txtCreditdays.Text))
    End Sub

    Private Sub btnSelectSO_Click(sender As Object, e As EventArgs) Handles btnSelectSO.Click
        If cmbLedger.EditValue = 0 Then
            MsgBox("Please Select Customer Name", MsgBoxStyle.Information)
            cmbLedger.Focus()
            cmbLedger.ShowPopup()
            Exit Sub
        End If
        FrmSOSelection.ShowDialog()
    End Sub

    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        Filldata()

        btnCancel.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False
    End Sub

    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        Filldata()

        'If checkRightsToEdit("INVOICE ENTRY") = False Then
        '    MsgBox("Unable To Edit Record", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        editClickTime()
    End Sub


    Private Sub gvChallanDetail_CellValueChanging(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvChallanDetail.CellValueChanging
        If e.Column.FieldName = "Qty" Then
            Dim view = CType(sender, DevExpress.XtraGrid.Views.Grid.GridView)
            Dim dr = view.GetDataRow(e.RowHandle)

            If dr IsNot Nothing Then
                oldvalue = Val(dr("Qty"))   ' OLD value
            End If
        End If
    End Sub

    Private Sub gvChallanDetail_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvChallanDetail.CellValueChanged
        Dim dr As DataRow = gvChallanDetail.GetFocusedDataRow

        Select Case gvChallanDetail.FocusedColumn.FieldName
            Case "Rate"
                dr("Amt") = Val(dr("Qty") * dr("Rate"))
                gvChallanDetail.UpdateSummary()
                Exit Select
            Case "Qty"
                Dim _Filter As String
                If Val(dr("ChDetailId")) > 0 Then
                    _Filter = " And ChDetailId <> " & Val(dr("ChDetailId"))
                End If
                'Fetch Total SOQty
                Dim TotalSOQty, TotaldeliQty As Decimal
                sql_query = "Select IsNull(SOQty,0) From Tbl_SalesOrder Where SOId = " & Val(dr("SOId"))
                TotalSOQty = obj.ScalarExecute(sql_query)

                'Fetch Used Another Qty
                sql_query = "Select IsNull(Sum(Qty),0) From Tbl_DeliveryChallanDetail Where SOId = " & Val(dr("SOId")) & _Filter
                TotaldeliQty = obj.ScalarExecute(sql_query)

                If TotalSOQty < Val(TotaldeliQty + dr("Qty")) Then
                    MsgBox("Available Total SOQty = " & TotalSOQty - TotaldeliQty, MsgBoxStyle.Information)
                    dr("Qty") = oldvalue 'Val(TotalSOQty - TotaldeliQty)
                End If
                dr("Amt") = Val(dr("Qty") * dr("Rate"))
                gvChallanDetail.UpdateSummary()
                Exit Select
        End Select

    End Sub

    Private Sub gvChallanDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles gvChallanDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If Val(gvChallanDetail.GetFocusedRowCellValue("ChDetailId")) > 0 Then
                Dim dr As DialogResult
                dr = MsgBox("Sure To Delete ChallanDetail" & vbCrLf & "SONO = " & gvChallanDetail.GetFocusedRowCellValue("SONo"), MsgBoxStyle.YesNo)
                If dr = DialogResult.Yes Then
                    DeleteDetail(gvChallanDetail.FocusedRowHandle)
                End If
            End If
        End If
    End Sub

    Public Sub DeleteDetail(ByVal tmprow As Integer)
        sql_query = "Delete From Tbl_DeliveryChallanDetail Where ChDetailId = " & Val(gvChallanDetail.GetRowCellValue(tmprow, "ChDetailId"))
        obj.QueryExecute(sql_query)

        'fetch TotalDeliQty
        sql_query = "Select IsNull(Sum(Qty),0) From Tbl_DeliveryChallanDetail Where SOId = " & Val(gvChallanDetail.GetRowCellValue(tmprow, "SOId"))
        Dim TotaldeliQty As Decimal = obj.ScalarExecute(sql_query)

        'Update SOPendingQty
        sql_query = "Update tbl_SalesOrder SET SOPendingQty = SOQty - " & TotaldeliQty & " Where SOId = " & Val(gvChallanDetail.GetRowCellValue(tmprow, "SOId"))
        obj.ScalarExecute(sql_query)
        gvChallanDetail.DeleteRow(tmprow)
    End Sub

    Private Sub ViewDeliveryChallanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewDeliveryChallanToolStripMenuItem.Click
        If gvData.SelectedRowsCount = 1 Then
            If gvData.GetFocusedRowCellValue("ChId") = Val(lblChId.Text) Then
                prepareSalesDetail(Val(lblChId.Text), False, True, "SODeliveryChallan_ShivShakti.mrt")
            Else
                MsgBox("Please Select  Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Public Sub prepareSalesDetail(ByVal _ChId As Integer, ByVal print As Boolean, ByVal rightClickCall As Boolean, ByVal tmpInvoiceCopyName As String)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "\Report\" & tmpInvoiceCopyName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = M_Stumul_ConnectionString
        Next

        stiRptV.Item("CName") = M_CName
        stiRptV.Item("CId") = " CId = " & M_CId
        stiRptV.Item("Filter") = " ChId = " & _ChId

        stiRptV.Item("AmtInWords") = AmtInWord(Val(gvData.GetFocusedRowCellValue("TotalAmount")))


        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()

        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", print)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDIMain
        If print = True Then
            stiRptV.Print(True)
        Else
            frmRpt.Show()
        End If
    End Sub

    Private Sub PrintDeliveryChallanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintDeliveryChallanToolStripMenuItem.Click
        If gvData.SelectedRowsCount = 1 Then
            If gvData.GetFocusedRowCellValue("ChId") = Val(lblChId.Text) Then
                prepareSalesDetail(Val(lblChId.Text), True, True, "SODeliveryChallan_ShivShakti.mrt")
            Else
                MsgBox("Please Select  Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub










#End Region


End Class