Imports ShivShaktiBullion.Bullion.DB
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Views.Grid
Imports System.Data
Imports System.IO
Imports System.Windows.Forms

Public Class FrmStockTransactions

#Region "🔹 Declaration"

    Private obj As DBManager
    Private sql_query As String
    Private edit_insert As Integer = -1   '1 = Insert, 0 = Update
    Private dsStock As New DataSet

    ' --- Grid Layout & Context Menu ---
    Private cmsGrid As ContextMenuStrip

#End Region

#Region "🔹 Form Load"

    Private Sub FrmStockTransactions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If obj Is Nothing Then obj = New DBManager()

        LoadItem()
        LoadTranType()
        GridFillStock(True)

        lblTranId.Visible = False
        SetFormState(False)

        ' --- GRID LAYOUT SUPPORT ---
        RestoreGridLayout()
        InitializeGridContextMenu()

        ' --- Attach SelectedIndexChanged handler ---
        AddHandler cmbTranType.SelectedIndexChanged, AddressOf cmbTranType_SelectedIndexChanged
    End Sub

    Private Sub FrmStockTransactions_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        SaveGridLayout()
    End Sub

#End Region

#Region "🔹 Load Data"

    Private Sub LoadItem()
        Dim ds As New DataSet
        sql_query = "SELECT TItemId, TItemName FROM tbl_TItemMaster WHERE IsActive = 1"
        obj.LoadData(sql_query, ds)

        cmbItem.DataSource = ds.Tables(0)
        cmbItem.DisplayMember = "TItemName"
        cmbItem.ValueMember = "TItemId"
        cmbItem.SelectedIndex = -1
    End Sub

    Private Sub LoadTranType()
        Dim ds As New DataSet
        sql_query = "SELECT MiscId, MiscName, Data1 FROM tbl_MiscMaster WHERE MiscType='Stock Transaction Type' AND IsActive=1"
        obj.LoadData(sql_query, ds)

        cmbTranType.DataSource = ds.Tables(0)
        cmbTranType.DisplayMember = "MiscName"
        cmbTranType.ValueMember = "MiscId"
        cmbTranType.SelectedIndex = -1
    End Sub

    Private Sub LoadStock()
        dsStock.Clear()
        sql_query =
        "SELECT 
            S.TranId,
            S.TranSr,
            S.ItemId,
            S.TranType,
            I.TItemName AS ItemName,
            M.MiscName AS TranTypeName,
            S.Effect,
            S.Qty,
            S.Remark
        FROM tbl_StockTransactions S
        LEFT JOIN tbl_TItemMaster I ON S.ItemId = I.TItemId
        LEFT JOIN tbl_MiscMaster M ON S.TranType = M.MiscId
        ORDER BY S.TranId DESC"
        obj.LoadData(sql_query, dsStock)

        If dsStock.Tables.Count > 0 Then
            Dim dt As DataTable = dsStock.Tables(0)
            dt.Columns.Add("OpeningStock", GetType(Double))
            dt.Columns.Add("ClosingStock", GetType(Double))

            Dim stockTracker As New Dictionary(Of Integer, Double) ' ItemId -> Current Stock

            For Each row As DataRow In dt.Rows
                Dim itemId As Integer = Convert.ToInt32(row("ItemId"))
                Dim qty As Double = Convert.ToDouble(row("Qty"))
                Dim effect As String = row("Effect").ToString().ToLower() ' "add" or "subtract"

                Dim opening As Double = 0
                If stockTracker.ContainsKey(itemId) Then opening = stockTracker(itemId)
                row("OpeningStock") = opening

                Dim closing As Double = opening
                If effect = "add" Then
                    closing += qty
                ElseIf effect = "subtract" Then
                    closing -= qty
                End If
                row("ClosingStock") = closing

                stockTracker(itemId) = closing
            Next
        End If
    End Sub

#End Region

#Region "🔹 Grid Fill & Layout"

    Public Sub GridFillStock(Optional reload As Boolean = True)
        Try
            If reload Then LoadStock()

            If dsStock.Tables.Count = 0 OrElse dsStock.Tables(0).Rows.Count = 0 Then
                gcData.DataSource = Nothing
                Exit Sub
            End If

            Dim dt As DataTable = dsStock.Tables(0)
            gcData.DataSource = dt.DefaultView

            ' --- GRID VIEW OPTIONS ---
            gvData.OptionsView.ColumnAutoWidth = False
            gvData.RowHeight = 25
            gvData.BestFitColumns()
            gvData.OptionsView.ShowAutoFilterRow = True
            gvData.OptionsMenu.EnableColumnMenu = True
            gvData.OptionsCustomization.AllowColumnMoving = True
            gvData.OptionsCustomization.AllowColumnResizing = True
            gvData.OptionsCustomization.AllowFilter = True
            gvData.OptionsCustomization.AllowQuickHideColumns = True


            ' --- RESTORE LAYOUT ---
            RestoreGridLayout()

            ' --- HIDE ID COLUMNS ---
            If gvData.Columns.ColumnByFieldName("TranId") IsNot Nothing Then gvData.Columns("TranId").Visible = False
            If gvData.Columns.ColumnByFieldName("ItemId") IsNot Nothing Then gvData.Columns("ItemId").Visible = False
            If gvData.Columns.ColumnByFieldName("TranType") IsNot Nothing Then gvData.Columns("TranType").Visible = False

            ' --- SET COLUMN CAPTIONS ---
            If gvData.Columns.ColumnByFieldName("TranSr") IsNot Nothing Then gvData.Columns("TranSr").Caption = "Transaction No"
            If gvData.Columns.ColumnByFieldName("ItemName") IsNot Nothing Then gvData.Columns("ItemName").Caption = "Item"
            If gvData.Columns.ColumnByFieldName("TranTypeName") IsNot Nothing Then gvData.Columns("TranTypeName").Caption = "Transaction Type"
            If gvData.Columns.ColumnByFieldName("Effect") IsNot Nothing Then gvData.Columns("Effect").Caption = "Effect"
            'If gvData.Columns.ColumnByFieldName("Qty") IsNot Nothing Then gvData.Columns("Qty").Caption = "Quantity"
            If gvData.Columns.ColumnByFieldName("Qty") IsNot Nothing Then
                gvData.Columns("Qty").Caption = "Quantity"
                gvData.Columns("Qty").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                gvData.Columns("Qty").DisplayFormat.FormatString = "n3"
            End If

            If gvData.Columns.ColumnByFieldName("Remark") IsNot Nothing Then gvData.Columns("Remark").Caption = "Remark"


            ' --- SUMMARY ROW ---
            If gvData.Columns.ColumnByFieldName("TranSr") IsNot Nothing Then
                gvData.Columns("TranSr").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
                gvData.Columns("TranSr").SummaryItem.DisplayFormat = "Records : {0}"
            End If

        Catch ex As Exception
            MsgBox("GridFillStock Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

#End Region

#Region "🔹 Grid Layout Methods"

    Private Sub SaveGridLayout()
        Try
            Dim path As String = Application.StartupPath & "\Layouts"
            If Not IO.Directory.Exists(path) Then IO.Directory.CreateDirectory(path)
            gvData.SaveLayoutToXml(path & "\FrmStockTransactions.xml")
        Catch ex As Exception
            MsgBox("Error saving grid layout: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub RestoreGridLayout()
        Try
            Dim path As String = Application.StartupPath & "\Layouts\FrmStockTransactions.xml"
            If IO.File.Exists(path) Then gvData.RestoreLayoutFromXml(path)
        Catch ex As Exception
            ' Ignore if layout file doesn't exist
        End Try
    End Sub

    Private Sub InitializeGridContextMenu()
        cmsGrid = New ContextMenuStrip()
        Dim miSave As New ToolStripMenuItem("Save Layout")
        Dim miRestore As New ToolStripMenuItem("Restore Layout")
        Dim miColumns As New ToolStripMenuItem("Show/Hide Columns")

        AddHandler miSave.Click, AddressOf SaveGridLayout
        AddHandler miRestore.Click, AddressOf RestoreGridLayout
        AddHandler miColumns.Click, Sub() gvData.ShowCustomization()

        cmsGrid.Items.AddRange(New ToolStripItem() {miSave, miRestore, miColumns})
        gcData.ContextMenuStrip = cmsGrid
    End Sub

#End Region

#Region "🔹 Validation"

    Private Function ValidateData() As Boolean
        If txtTranSr.Text.Trim = "" Then
            MsgBox("Enter Transaction Sr No")
            txtTranSr.Focus()
            Return False
        End If

        If cmbItem.SelectedIndex < 0 Then
            MsgBox("Select Item")
            cmbItem.Focus()
            Return False
        End If

        If cmbTranType.SelectedIndex < 0 Then
            MsgBox("Select Transaction Type")
            cmbTranType.Focus()
            Return False
        End If

        If txtQty.Text.Trim = "" OrElse Val(txtQty.Text) <= 0 Then
            MsgBox("Enter Valid Quantity")
            txtQty.Focus()
            Return False
        End If

        Return True
    End Function

#End Region

#Region "🔹 CRUD Methods"

    Private Sub InsertStock()
        obj.Prepare("SP_StockTransaction_Insert", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsTranSr", Dtype.int, Val(txtTranSr.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsItemId", Dtype.int, cmbItem.SelectedValue, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsTranType", Dtype.int, cmbTranType.SelectedValue, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsQty", Dtype.Doubl, Val(txtQty.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark", Dtype.varchar, txtRemark.Text, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCId", Dtype.int, M_CId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedSysName", Dtype.varchar, Environment.MachineName, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreatedIP", Dtype.varchar, M_GetPCIPAddress(), ParaDirection.Input, True)
        obj.ExecuteCommand()
        MsgBox("Stock Transaction Inserted Successfully", MsgBoxStyle.Information)
    End Sub

    Private Sub UpdateStock()
        obj.Prepare("SP_StockTransaction_Update", SpType.StoredProcedure)
        obj.AddCmdParameter("@TranId", Dtype.int, Val(lblTranId.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@TranSr", Dtype.int, Val(txtTranSr.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemId", Dtype.int, cmbItem.SelectedValue, ParaDirection.Input, True)
        obj.AddCmdParameter("@TranType", Dtype.int, cmbTranType.SelectedValue, ParaDirection.Input, True)
        obj.AddCmdParameter("@Qty", Dtype.Doubl, Val(txtQty.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark", Dtype.varchar, txtRemark.Text, ParaDirection.Input, True)
        obj.AddCmdParameter("@ModifiedBy", Dtype.int, loggedUserId, ParaDirection.Input, True)
        obj.AddCmdParameter("@ModifiedSysName", Dtype.varchar, Environment.MachineName, ParaDirection.Input, True)
        obj.AddCmdParameter("@ModifiedIP", Dtype.varchar, M_GetPCIPAddress(), ParaDirection.Input, True)
        obj.ExecuteCommand()
        MsgBox("Stock Transaction Updated Successfully", MsgBoxStyle.Information)
    End Sub

    Private Sub DeleteStock()
        sql_query = "DELETE FROM tbl_StockTransactions WHERE TranId=" & Val(lblTranId.Text)
        obj.QueryExecute(sql_query)
        MsgBox("Record Deleted Successfully", MsgBoxStyle.Information)
    End Sub

#End Region

#Region "🔹 UI Methods"

    Private Sub ClearFields()
        txtTranSr.Clear()
        txtQty.Clear()
        txtRemark.Clear()
        txtEffect.Clear()
        cmbItem.SelectedIndex = -1
        cmbTranType.SelectedIndex = -1
        lblTranId.Text = ""
    End Sub

    Private Sub SetFormState(isEditing As Boolean)
        grpTransactionDetails.Enabled = isEditing
        gcData.Enabled = Not isEditing
        btn_Add.Enabled = Not isEditing
        btn_save.Enabled = isEditing
        btn_Edit.Enabled = Not isEditing
        btn_Delete.Enabled = Not isEditing
    End Sub

#End Region

#Region "🔹 Grid Events"

    Private Sub gvData_FocusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvData.FocusedRowChanged
        If gvData.FocusedRowHandle < 0 OrElse edit_insert <> -1 Then Exit Sub
        lblTranId.Text = gvData.GetFocusedRowCellValue("TranId").ToString()
        txtTranSr.Text = gvData.GetFocusedRowCellValue("TranSr").ToString()
        cmbItem.SelectedValue = gvData.GetFocusedRowCellValue("ItemId")
        cmbTranType.SelectedValue = gvData.GetFocusedRowCellValue("TranType")
        txtEffect.Text = gvData.GetFocusedRowCellValue("Effect").ToString()
        txtQty.Text = gvData.GetFocusedRowCellValue("Qty").ToString()
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark").ToString()
    End Sub

#End Region

#Region "🔹 Auto Effect"

    Private Sub cmbTranType_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            If cmbTranType.SelectedIndex >= 0 Then
                Dim drv As DataRowView = CType(cmbTranType.SelectedItem, DataRowView)
                txtEffect.Text = drv("Data1").ToString()   ' Auto-populate Effect
            Else
                txtEffect.Clear()
            End If
        Catch ex As Exception
            ' Optional: log error
        End Try
    End Sub

#End Region

#Region "🔹 KeyPress Events"

    Private Sub txtTranSr_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTranSr.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(8) Then e.Handled = True
    End Sub

    Private Sub txtQty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." AndAlso e.KeyChar <> ChrW(8) Then e.Handled = True
        If e.KeyChar = "." AndAlso txtQty.Text.Contains(".") Then e.Handled = True
    End Sub

    Private Sub Control_KeyDown(sender As Object, e As KeyEventArgs) _
        Handles txtTranSr.KeyDown, cmbItem.KeyDown, cmbTranType.KeyDown, txtQty.KeyDown, txtRemark.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

#End Region

#Region "🔹 Button Events"

    Private Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click
        edit_insert = 1
        ClearFields()
        SetFormState(True)
        txtTranSr.Focus()
    End Sub

    Private Sub btn_Edit_Click(sender As Object, e As EventArgs) Handles btn_Edit.Click
        If lblTranId.Text = "" Then Exit Sub
        edit_insert = 0
        SetFormState(True)
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If Not ValidateData() Then Exit Sub
        If edit_insert = 1 Then InsertStock() Else UpdateStock()
        edit_insert = -1
        GridFillStock(True)
        ClearFields()
        SetFormState(False)
    End Sub

    Private Sub btn_Delete_Click(sender As Object, e As EventArgs) Handles btn_Delete.Click
        If lblTranId.Text = "" Then Exit Sub
        If MsgBox("Are you sure?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            DeleteStock()
            GridFillStock(True)
            ClearFields()
            SetFormState(False)
        End If
    End Sub

    Private Sub btn_Cancel_Click(sender As Object, e As EventArgs) Handles btn_Cancel.Click
        edit_insert = -1
        ClearFields()
        SetFormState(False)
    End Sub

    Private Sub btn_Close_Click(sender As Object, e As EventArgs) Handles btn_Close.Click
        Me.Close()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyGridFilter(txtSearch.Text.Trim())
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        If e.KeyChar = ChrW(Keys.Escape) Then
            txtSearch.Text = ""
            ApplyGridFilter("")
        End If
    End Sub

    Private Sub btn_Refresh_Click(sender As Object, e As EventArgs) Handles btn_Refresh.Click
        edit_insert = -1                 ' Reset Add/Edit mode
        ClearFields()                    ' Clear all textboxes and combos
        SetFormState(False)              ' Set form back to normal state
        GridFillStock(True)              ' Reload the grid from database
    End Sub



#End Region

#Region "🔹 Grid Search / Filter"
    Private Sub ApplyGridFilter(searchText As String)
        Try
            If String.IsNullOrEmpty(searchText) Then
                gvData.ActiveFilter.Clear()
            Else
                ' Filter across multiple columns
                Dim filter As String = String.Format(
                "[TranSr] LIKE '%{0}%' OR [ItemName] LIKE '%{0}%' OR [TranTypeName] LIKE '%{0}%' OR [Effect] LIKE '%{0}%' OR [Remark] LIKE '%{0}%'",
                searchText.Replace("'", "''")
            )
                gvData.ActiveFilterString = filter
            End If
        Catch ex As Exception
            MsgBox("Filter error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


#End Region

End Class
