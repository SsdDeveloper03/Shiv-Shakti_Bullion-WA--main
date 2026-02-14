Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmSalesOrder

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
    'Public WithEvents btnMap As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
#End Region

#Region "Function"
    Private Function GetSODateValue() As Object
        If dtpSODate.Checked Then
            Return dtpSODate.Value
        Else
            Return Date.Now
        End If
    End Function

    Private Function GetNextSONo() As Integer
        sql_query = "SELECT ISNULL(MAX(SONo), 0) + 1 AS NextSONo FROM tbl_SalesOrder"
        Dim result As Object = obj.ScalarExecute(sql_query)
        Return Convert.ToInt32(result)
    End Function

    Private Function IsSONoExists(soNo As Integer, soId As Integer) As Boolean
        sql_query = "SELECT COUNT(*) FROM tbl_SalesOrder " & "WHERE SONo = " & soNo & " AND SOId <> " & soId
        Dim cnt As Integer = Convert.ToInt32(obj.ScalarExecute(sql_query))
        Return cnt > 0
    End Function

    Private Function IsSONumberExists(soNumber As String, soId As Integer) As Boolean
        sql_query = "SELECT COUNT(*) FROM tbl_SalesOrder " & "WHERE SONumber = '" & soNumber.Replace("'", "''") & "'" & " AND SOId <> " & soId
        Dim cnt As Integer = Convert.ToInt32(obj.ScalarExecute(sql_query))
        Return cnt > 0
    End Function

    Private Function ValidateData() As Boolean
        If txtSONo.Text.Trim() = "" Then
            MsgBox("Sales Order No. is required.", MsgBoxStyle.Information)
            txtSONo.Focus()
            Return False
        End If

        'If txtSONumber.Text.Trim() = "" Then
        '    MsgBox("Sales Number is required.", MsgBoxStyle.Information)
        '    txtSONumber.Focus()
        '    Return False
        'End If

        Dim currentSOId As Integer = Val(lblSOId.Text)

        If IsSONoExists(Val(txtSONo.Text.Trim()), currentSOId) Then
            MsgBox("Sales Order No already exists.", MsgBoxStyle.Information)
            txtSONo.Focus()
            Return False
        End If

        'If IsSONumberExists(txtSONumber.Text.Trim(), currentSOId) Then
        '    MsgBox("Sales Order Number already exists.", MsgBoxStyle.Information)
        '    txtSONumber.Focus()
        '    Return False
        'End If

        If lkpCustomerName.EditValue Is Nothing Then
            MsgBox("Please select a Customer.", MsgBoxStyle.Information)
            lkpCustomerName.Focus()
            Return False
        End If

        If lkpItemName.EditValue Is Nothing Then
            MsgBox("Please select a Item.", MsgBoxStyle.Information)
            lkpItemName.Focus()
            Return False
        End If

        If txtSOQty.Text.Trim() = "" OrElse Not IsNumeric(txtSOQty.Text.Trim()) Then
            MsgBox("Please Enter Sales Qty.", MsgBoxStyle.Information)
            txtSOQty.Focus()
            Return False
        End If

        If txtSORate.Text.Trim() = "" OrElse Not IsNumeric(txtSORate.Text.Trim()) Then
            MsgBox("Sales Rate must be numeric.", MsgBoxStyle.Information)
            txtSORate.Focus()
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
        txtTotalRate.Text = (Val(txtSOQty.Text) * Val(txtSORate.Text)).ToString("N3")

    End Sub

#End Region

#Region "Method"
    Public Sub gridfill()
        ds.Clear()

        sql_query = "
SELECT * FROM View_SOMaster WHERE cast(SODate As Date) BETWEEN '" & Format(dtpF_From.Value.Date, "yyyy-MM-dd") & "' AND '" & Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "' ORDER BY SOId DESC"
        'sql_query = "SELECT * FROM tbl_SalesOrder WHERE SODate BETWEEN '" &
        '    Format(dtpF_From.Value.Date, "yyyy-MM-dd") &
        '    "' AND '" &
        '    Format(dtpF_To.Value.Date, "yyyy-MM-dd") & "'"

        'SODate Between " & Format(dtpF_From.Value, "MM/dd/yyyy") & " And " & Format(dtpF_To.Value, "MM/dd/yyyy") & "
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitMaxRowCount = -1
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


        gvData.Columns("SOTotal").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOTotal").DisplayFormat.FormatString = "N3"
        gvData.Columns("SOTotal").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("SOTotal").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("SOQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOQty").DisplayFormat.FormatString = "N3"
        gvData.Columns("SOQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("SOQty").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("SORate").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SORate").DisplayFormat.FormatString = "N3"

        gvData.Columns("SOPendingQty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        gvData.Columns("SOPendingQty").DisplayFormat.FormatString = "N3"
        gvData.Columns("SOPendingQty").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("SOPendingQty").SummaryItem.DisplayFormat = "{0:N3}"

        gvData.Columns("SONo").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("SONo").SummaryItem.DisplayFormat = "{0}"

        gvData.Columns("SOId").SortOrder = DevExpress.Data.ColumnSortOrder.Descending
        RestoreLayout(gvData, "frmSalesOrder")
    End Sub

    Public Sub ComboFillCustomer(ByVal sql As String)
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

    Private Sub ComboFillItem(ByVal lkpItemName As DevExpress.XtraEditors.LookUpEdit, ByVal sql As String)
        Dim dsItem As New DataSet
        obj.LoadData(sql, dsItem)
        lkpItemName.Properties.DataSource = dsItem.Tables(0)
        lkpItemName.Properties.ValueMember = "TItemId"
        lkpItemName.Properties.DisplayMember = "TItemName"
        lkpItemName.Properties.PopulateColumns()
        lkpItemName.Properties.Columns("TItemId").Visible = False
        lkpItemName.Properties.Columns("TItemName").Caption = "Item Name"

        'Load Search DropDown

    End Sub

    Public Sub SetFinancialYearInPickers()
        dtpF_From.Value = CDate(M_YrStart)
        dtpF_To.Value = CDate(M_YrEnd)
    End Sub

    Private Sub ClearSearch()
        txtS_ItemName.Clear()
        txtS_LedgerName.Clear()
    End Sub

    Public Sub ApplyLanguage()
        Select Case UCase(M_Language)
            Case "ENGLISH"

                lblSONo.Text = "SO No"
                lblSONumber.Text = "SO Number"
                lblSODate.Text = "SO Date"
                lblCustomer.Text = "Customer"
                lblAddress.Text = "Address"
                lblTItemId.Text = "Item"
                lblSOQty.Text = "Quantity"
                lblSORate.Text = "Rate"
                lblTotal.Text = "Total"
                lblRemark.Text = "Remark"

                Exit Select
            Case "GUJARATI"
                lblSONo.Text = "એસ.ઓ. નં"
                lblSONumber.Text = "ઓર્ડર નંબર"
                lblSODate.Text = "ઓર્ડર તારીખ"
                lblCustomer.Text = "ગ્રાહક"
                lblAddress.Text = "સરનામું"
                lblTItemId.Text = "વસ્તુનું નામ"
                lblSOQty.Text = "જથ્થો"
                lblSORate.Text = "દર"
                lblTotal.Text = "કુલ રકમ"
                lblRemark.Text = "નોંધ"

                Exit Select
            Case "HINDI"
                lblSONo.Text = "एस.ओ. नं"
                lblSONumber.Text = "ऑर्डर नंबर"
                lblSODate.Text = "ऑर्डर तारीख"

                lblCustomer.Text = "ग्राहक"
                lblAddress.Text = "पता"
                lblTItemId.Text = "सामान का नाम"
                lblSOQty.Text = "मात्रा"
                lblSORate.Text = "दर"
                lblTotal.Text = "कुल राशि"
                lblRemark.Text = "टिप्पणी"
                Exit Select
        End Select

    End Sub

    Private Sub FillData(rowHandle As Integer)

        If rowHandle < 0 Then Exit Sub

        lblSOId.Text = gvData.GetRowCellValue(rowHandle, "SOId").ToString()
        txtSONo.Text = gvData.GetRowCellValue(rowHandle, "SONo").ToString()
        txtSONumber.Text = gvData.GetRowCellValue(rowHandle, "SONumber").ToString()

        lkpCustomerName.EditValue = gvData.GetRowCellValue(rowHandle, "LedgerId")
        lkpItemName.EditValue = gvData.GetRowCellValue(rowHandle, "TItemId")

        txtSOQty.Text = gvData.GetRowCellValue(rowHandle, "SOQty").ToString()
        txtSORate.Text = gvData.GetRowCellValue(rowHandle, "SORate").ToString()
        txtTotalRate.Text = gvData.GetRowCellValue(rowHandle, "SOTotal").ToString()

        txtRemark.Text = gvData.GetRowCellValue(rowHandle, "Remark").ToString()

        Dim soDateObj = gvData.GetRowCellValue(rowHandle, "SODate")
        If soDateObj IsNot DBNull.Value Then
            dtpSODate.Value = CDate(soDateObj)
            dtpSODate.Checked = True
        Else
            dtpSODate.Checked = False
        End If
    End Sub

    Private Sub ClearFieldsNewState()
        edit_ins = -1

        gbSales.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        lblSOId.Text = ""
        txtSONo.Clear()
        txtSONumber.Clear()
        txtSOQty.Clear()
        txtSORate.Clear()
        txtTotalRate.Clear()
        dtpSODate.Value = Today()

        txtRemark.Clear()
        dtpSODate.Checked = False
        lkpCustomerName.EditValue = Nothing
        lkpItemName.EditValue = Nothing
    End Sub

    Private Sub insert()
        Try
            obj.Prepare("SP_SalesOrder_Insert", SpType.StoredProcedure)
            obj.AddCmdParameter("@SONo", Dtype.varchar, txtSONo.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SONumber", Dtype.varchar, txtSONumber.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SODate", Dtype.DateTime, GetSODateValue(), ParaDirection.Input, True)
            obj.AddCmdParameter("@LedgerId", Dtype.int, Val(lkpCustomerName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@TItemId", Dtype.int, Val(lkpItemName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@SOQty", Dtype.float, Val(txtSOQty.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@SOPendingQty", Dtype.float, Val(txtSOQty.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@SORate", Dtype.float, txtSORate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SOTotal", Dtype.float, txtTotalRate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@Remark", Dtype.nvarchar, txtRemark.Text.Trim(), ParaDirection.Input, True)
            'obj.AddCmdParameter("@CId", Dtype.int, GetValidCId(GetIdVendorValue()), ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedDtm", Dtype.DateTime, Date.Now, ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedSysName", Dtype.nvarchar, Environment.MachineName, ParaDirection.Input, True)
            obj.AddCmdParameter("@CreatedIP", Dtype.nvarchar, GetLocalIPAddress(), ParaDirection.Input, True)
            obj.ExecuteCommand()

            MsgBox("Sales Order saved successfully.", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("Error saving data: " & ex.Message, MsgBoxStyle.Critical)
            obj.LogError(ex.Message, ex.StackTrace)
        End Try
    End Sub

    Private Sub edit()
        Try
            If lblSOId.Text.Trim() = "" Then
                MsgBox("Invalid record selected.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            obj.Prepare("SP_SalesOrder_Update", SpType.StoredProcedure)
            obj.AddCmdParameter("@SOId", Dtype.int, Val(lblSOId.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@SONo", Dtype.varchar, txtSONo.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SONumber", Dtype.varchar, txtSONumber.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SODate", Dtype.DateTime, GetSODateValue(), ParaDirection.Input, True)
            obj.AddCmdParameter("@LedgerId", Dtype.int, Val(lkpCustomerName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@TItemId", Dtype.int, Val(lkpItemName.EditValue), ParaDirection.Input, True)
            obj.AddCmdParameter("@SOQty", Dtype.float, txtSOQty.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SOPendingQty", Dtype.float, Val(txtSOQty.Text), ParaDirection.Input, True)
            obj.AddCmdParameter("@SORate", Dtype.float, txtSORate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@SOTotal", Dtype.float, txtTotalRate.Text.Trim(), ParaDirection.Input, True)
            obj.AddCmdParameter("@Remark", Dtype.nvarchar, txtRemark.Text.Trim(), ParaDirection.Input, True)
            'obj.AddCmdParameter("@CId", Dtype.int, GetValidCId(GetIdVendorValue()), ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedDtm", Dtype.DateTime, Date.Now, ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedSysName", Dtype.nvarchar, Environment.MachineName, ParaDirection.Input, True)
            obj.AddCmdParameter("@ModifiedIP", Dtype.nvarchar, GetLocalIPAddress(), ParaDirection.Input, True)
            obj.ExecuteCommand()
            MsgBox("Sales Order update successfully.", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("Error saving data: " & ex.Message, MsgBoxStyle.Critical)
            obj.LogError(ex.Message, ex.StackTrace)
        End Try
    End Sub

    Private Function IsChallanCreatedForSO(soId As Integer) As Boolean
        Dim dsChk As New DataSet
        Dim q As String


        q = "SELECT TOP 1 1 AS ExistsFlag FROM View_DeliveryChallanDetail WHERE SOId = " & soId

        obj.LoadData(q, dsChk)

        Return (dsChk.Tables.Count > 0 AndAlso dsChk.Tables(0).Rows.Count > 0)
    End Function

    Private Sub DeleteData()
        If lblSOId.Text.Trim() = "" Then
            MsgBox("Please select a record to delete.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        Dim soId As Integer = Val(lblSOId.Text)
        If IsChallanCreatedForSO(SOID) Then
            MsgBox("Sales Delivery chllan is already exist .", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this Sales Order?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = DialogResult.No Then
            Exit Sub
        End If

        Try
            obj.Prepare("SP_SalesOrder_delete", SpType.StoredProcedure)
            obj.AddCmdParameter("@SOId", Dtype.int, Val(lblSOId.Text), ParaDirection.Input, True)
            obj.ExecuteCommand()
            MsgBox("Sales Order deleted successfully.", MsgBoxStyle.Information)
            ClearFieldsNewState()

        Catch ex As Exception
            MsgBox("Error deleting record: " & ex.Message, MsgBoxStyle.Critical)
            obj.LogError(ex.Message, ex.StackTrace)
        End Try
        RefreshClickTime()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean

        Dim mainKey As Keys = keyData And Keys.KeyCode
        Dim modifier As Keys = keyData And Keys.Modifiers

        Select Case mainKey
            Case Keys.F2
                btnAdd.PerformClick()

            Case Keys.F4
                btnSave.PerformClick()

            Case Keys.F5
                btnRefresh.PerformClick()

            Case Keys.F6
                btnEdit.PerformClick()

            Case Keys.F7
                btnDelete.PerformClick()

            Case Keys.F8
                btnCancel.PerformClick()

            Case Keys.F9
                btnExit.PerformClick()

        End Select

        Select Case modifier

            Case Keys.Alt

                Select Case mainKey

                    Case Keys.A
                       ' txtAttendanceCardNo.Focus()

                    Case Keys.E
                        'txtEmpCode.Focus()

                    Case Keys.M
                        'dtpMonYear.Focus()

                    Case Keys.N
                        'txtEmpName.Focus()

                    Case Keys.F
                        'dtpPunchFrom.Focus()

                    Case Keys.R
                        'dtpFromDate.Focus()

                    Case Keys.D
                        'cmbDataSource.Focus()
                End Select
                Return True
        End Select

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
#End Region

#Region "Event"

    Private Sub AddClickTime()
        gbSales.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        edit_ins = 1
        txtSONo.Focus()
        txtSONo.Text = GetNextSONo()
    End Sub

    Private Sub EditClickTime()
        gbSales.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        edit_ins = 0
        txtSONo.Focus()
    End Sub

    Private Sub CancleClickTime()
        gbSales.Enabled = False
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
        gridfill()
    End Sub

    Private Sub DeleteClickTime()
        gridfill()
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
        gridfill()
    End Sub

    Private Sub txtSONo_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSONo.KeyPress, dtpSODate.KeyPress, txtSONumber.KeyPress, lkpItemName.KeyPress, txtRemark.KeyPress, lkpCustomerName.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub LoadTime()
        ComboFillItem(lkpItemName, "SELECT TItemId, TItemName FROM tbl_TItemMaster ORDER BY TItemName")
        ComboFillCustomer("SELECT LedgerId, LedgerName, Address1, Address2, City, PhoneNo FROM tbl_LedgerMaster WHERE G_Id = 11 ORDER BY LedgerName")
        lkpCustomerName.Properties.Columns("LedgerName").Width = 350
        gridfill()
        'AddButtonColumn()

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False

        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        gcData.Enabled = True
        gbSales.Enabled = False
    End Sub

    Private Sub FrmSalesOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        ApplyLanguage()
        LoadTime()
        LoadSaleQtyDetail()

    End Sub

    'Private Sub AddButtonColumn()
    '    btnMap = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
    '    btnMap.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
    '    btnMap.Buttons.Clear()

    '    Dim btn As New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph)

    '    btn.Caption = "Map"
    '    btnMap.Buttons.Add(btn)

    '    gcData.RepositoryItems.Add(btnMap)

    '    Dim col As New DevExpress.XtraGrid.Columns.GridColumn()
    '    col.Name = "Action"
    '    col.FieldName = "Action"
    '    col.Caption = "Action"
    '    col.Visible = True
    '    col.VisibleIndex = gvData.Columns.Count
    '    col.ColumnEdit = btnMap
    '    col.Width = 80

    '    gvData.Columns.Add(col)
    'End Sub

    'Private Sub btnMap_ButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles btnMap.ButtonClick
    '    gvData.CloseEditor()
    '    gvData.UpdateCurrentRow()

    '    If gvData.FocusedRowHandle < 0 Then Exit Sub

    '    Dim soId As Integer = Convert.ToInt32(gvData.GetFocusedRowCellValue("SOId"))
    '    Dim itemId As Integer = Convert.ToInt32(gvData.GetFocusedRowCellValue("TItemId"))
    '    Dim qty As Decimal = Convert.ToDecimal(gvData.GetFocusedRowCellValue("SOQty"))

    '    Dim mdi As FrmMDIMain = TryCast(Me.MdiParent, FrmMDIMain)
    '    If mdi Is Nothing Then
    '        MsgBox("Sales Order form is not opened as MDI child")
    '        Exit Sub
    '    End If

    '    For Each f As Form In mdi.MdiChildren
    '        If TypeOf f Is FrmHelpMapping Then
    '            f.Activate()
    '            Exit Sub
    '        End If
    '    Next
    'End Sub

    Private Sub LoadSaleQtyDetail()
        Dim dsLocal As New DataSet()

        sql_query = "SELECT TItemId, ItemName, SUM(SOQty) AS TotalSaleQty " & "FROM View_SOMaster " & "GROUP BY TItemId, ItemName " & "ORDER BY ItemName"
        obj.LoadData(sql_query, dsLocal)

        If dsLocal.Tables.Count > 0 Then
            gcSalesQtyDetail.DataSource = dsLocal.Tables(0)
            gvSalesQtyDetail.Columns("TItemId").Visible = False
        End If
    End Sub

    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        If gvData.FocusedRowHandle < 0 Then Exit Sub
        FillData(gvData.FocusedRowHandle)
        EditClickTime()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToAdd("SALES ORDER") = False Then
            MsgBox("Unable To Add New Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        AddClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("SALES ORDER") = False Then
            MsgBox("Unable To Edit Record", MsgBoxStyle.Information)
            Exit Sub
        End If
        If lblSOId.Text.Trim() = "" Then
            MsgBox("Please select a record to modify.", MsgBoxStyle.Information)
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
        gridfill()
        SaveClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("SALES ORDER") = False Then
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

    Private Sub txtS_ItemName_TextChanged(sender As Object, e As EventArgs) Handles txtS_ItemName.TextChanged
        gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtS_ItemName.Text & "%'")
    End Sub

    Private Sub txtS_LedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtS_LedgerName.TextChanged
        gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtS_LedgerName.Text & "%'")
    End Sub

    Private Sub txtSORate_TextChanged(sender As Object, e As EventArgs) Handles txtSORate.TextChanged
        CalculateTotal()
    End Sub

    Private Sub txtSOQty_TextChanged(sender As Object, e As EventArgs) Handles txtSOQty.TextChanged
        CalculateTotal()
    End Sub

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip2.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub lkpCustomerName_Enter(sender As Object, e As EventArgs) Handles lkpCustomerName.Enter
        lkpCustomerName.ShowPopup()
    End Sub

    Private Sub lkpItemName_Enter(sender As Object, e As EventArgs) Handles lkpItemName.Enter
        lkpItemName.ShowPopup()
    End Sub

    Private Sub lkpCustomerName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpCustomerName.EditValueChanged
        If lkpCustomerName.EditValue Is Nothing _
            OrElse Val(lkpCustomerName.EditValue) = 0 Then

            txtAddress.Clear()
            Exit Sub
        End If

        Dim dsLedger As New DataSet

        sql_query = "SELECT Address1, Address2, City, PhoneNo " & "FROM tbl_LedgerMaster " & "WHERE LedgerId = " & Val(lkpCustomerName.EditValue)
        obj.LoadData(sql_query, dsLedger)
        txtAddress.Text = lkpCustomerName.GetColumnValue("Address1") & ", " & lkpCustomerName.GetColumnValue("Address2") & ", " & lkpCustomerName.GetColumnValue("City") & ", " & vbCrLf & "Mobile No: " & lkpCustomerName.GetColumnValue("PhoneNo")
    End Sub

    Private Sub ExportToExcelToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem1.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub

    Private Sub RenameFieldToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles RenameFieldToolStripMenuItem1.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem1.Click
        SaveLayout(gvData, "FrmSalesOrder", Me)
    End Sub

    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click

        If gvData.FocusedRowHandle < 0 Then Exit Sub

        FillData(gvData.FocusedRowHandle)

        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnAdd.Enabled = False

        'If gvData.FocusedColumn.FieldName = "Action" Then

        '    Dim unmappedQty As Double = Convert.ToDouble(gvData.GetFocusedRowCellValue("UnmappedQty"))

        '    If unmappedQty <= 0 Then
        '        MsgBox("Already mapped all quantity.", MsgBoxStyle.Information)
        '        Exit Sub
        '    End If

        '    Dim frm As New FrmHelpMapping()

        '    frm.SOId = Convert.ToInt32(gvData.GetFocusedRowCellValue("SOId"))
        '    frm.TItemId = Convert.ToInt32(gvData.GetFocusedRowCellValue("TItemId"))
        '    frm.SOQty = Convert.ToDouble(gvData.GetFocusedRowCellValue("SOQty"))
        '    frm.SORate = Convert.ToDouble(gvData.GetFocusedRowCellValue("SORate"))
        '    frm.UnmappedQty = unmappedQty

        '    AddHandler frm.FormClosed, Sub()
        '                                   gridfill()
        '                               End Sub
        '    frm.StartPosition = FormStartPosition.CenterParent
        '    frm.ShowDialog(Me)
        '    RefreshClickTime()
        'Else
        'EditClickTime()
        'End If
    End Sub

    'Private Sub dtpF_From_ValueChanged(sender As Object, e As EventArgs) Handles dtpF_From.ValueChanged
    '    SetFinancialYearInPickers()
    'End Sub

    'Private Sub dtpF_To_ValueChanged(sender As Object, e As EventArgs) Handles dtpF_To.ValueChanged
    '    SetFinancialYearInPickers()
    'End Sub

    Private Sub lkpCustomerName_DoubleClick(sender As Object, e As EventArgs) Handles lkpCustomerName.DoubleClick
        M_callingForm_LedgerHelp = "frmsalesorder"
        Dim frm As New FrmLedgerMaster()
        frm.ShowDialog()
    End Sub

    Private Sub txtSOQty_KeyPress_1(sender As Object, e As KeyPressEventArgs) Handles txtSORate.KeyPress, txtSOQty.KeyPress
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

#End Region

End Class