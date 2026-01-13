'Imports DevExpress.Utils
'Imports DevExpress.XtraGrid.Columns
'Imports ShivShaktiBullion.Bullion.DB

'Public Class FrmHelpMapping

'#Region "Declare"
'    Dim obj As New DBManager
'    Dim ds As New DataSet
'    Dim sql_query As String

'    Public SOId As Integer
'    Public TItemId As Integer
'    Public SOQty As Double
'    Public SORate As Double
'    Public UnmappedQty As Double
'#End Region

'#Region "Utility Functions"
'    Private Function GetLocalIPAddress() As String
'        Try
'            Dim host = Net.Dns.GetHostEntry(Net.Dns.GetHostName())
'            For Each ip In host.AddressList
'                If ip.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
'                    Return ip.ToString()
'                End If
'            Next
'        Catch
'        End Try
'        Return ""
'    End Function

'    Private Function GetNextMappingNo() As Integer
'        sql_query = "SELECT ISNULL(MAX(MappingNo),0) + 1 FROM tbl_PurchaseSalesMapping"
'        Return Val(obj.ScalarExecute(sql_query))
'    End Function
'#End Region

'#Region "Load Purchase Orders"
'    Private Sub LoadPOForMapping()
'        Try
'            ds.Clear()

'            If TItemId <= 0 OrElse SORate <= 0 Then Exit Sub

'            sql_query =
'        "SELECT *
'         FROM View_PurchaseSalesMappings
'         WHERE TItemId = " & TItemId & "
'           AND PORate < " & SORate.ToString(Globalization.CultureInfo.InvariantCulture) & "
'           AND UnmappedQty > 0
'         ORDER BY PORate DESC"

'            obj.LoadData(sql_query, ds)

'            If ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
'                gcData.DataSource = Nothing
'                MsgBox("No Purchase Orders available for mapping", MsgBoxStyle.Information)
'                Exit Sub
'            End If

'            gcData.DataSource = ds.Tables(0)
'            gvData.PopulateColumns()
'            FormatGrid()

'        Catch ex As Exception
'            MsgBox("Load Error : " & ex.Message, MsgBoxStyle.Critical)
'        End Try
'    End Sub

'    Private Sub FormatGrid()
'        If gvData Is Nothing OrElse gvData.Columns.Count = 0 Then Exit Sub

'        gvData.Columns("MappingId").Visible = False
'        gvData.Columns("SOId").Visible = False
'        gvData.Columns("LedgerId_SO").Visible = False
'        gvData.Columns("LedgerId_PO").Visible = False
'        gvData.Columns("TItemId").Visible = False

'        gvData.Columns("PONo").Caption = "PO No"
'        gvData.Columns("PONumber").Caption = "PO Number"
'        gvData.Columns("PODate").Caption = "PO Date"
'        gvData.Columns("LedgerName").Caption = "Supplier"
'        gvData.Columns("POQty").Caption = "PO Qty"
'        gvData.Columns("MappedQty").Caption = "Mapped Qty"
'        gvData.Columns("UnmappedQty").Caption = "Available Qty"
'        gvData.Columns("PORate").Caption = "Purchase Rate"

'        gvData.OptionsView.ColumnAutoWidth = False
'        gvData.BestFitColumns()
'    End Sub

'#End Region

'#Region "Fill Selected Row"
'    Private Sub FillData(rowHandle As Integer)
'        If gvData Is Nothing Then Exit Sub
'        If rowHandle < 0 Then Exit Sub
'        If gvData.RowCount = 0 Then Exit Sub

'        txtPONo.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "PONumber"))
'        txtPartyName.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "LedgerName"))
'        txtPOQty.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "UnmappedQty"))
'        txtPORate.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "PORate"))
'        txtItemName.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "TItemName"))
'        txtSOQty.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "SOQty"))

'        txtMQty.Clear()
'        txtTotalRate.Clear()
'    End Sub

'#End Region

'#Region "Validation"
'    Private Function ValidateMapping() As Boolean

'        If gvData.FocusedRowHandle < 0 Then
'            MsgBox("Please select Purchase Order", MsgBoxStyle.Information)
'            Return False
'        End If

'        Dim mapQty As Double = Val(txtMQty.Text)

'        If mapQty <= 0 Then
'            MsgBox("Invalid Mapping Quantity", MsgBoxStyle.Information)
'            txtMQty.Focus()
'            Return False
'        End If

'        If mapQty > SOQty Then
'            MsgBox("Mapping quantity cannot be greater than Sales Order quantity.", MsgBoxStyle.Information)
'            txtMQty.Focus()
'            Return False
'        End If

'        If mapQty > UnmappedQty Then
'            MsgBox("Mapping quantity exceeds Sales Order balance.", MsgBoxStyle.Information)
'            txtMQty.Focus()
'            Return False
'        End If

'        Dim poAvailableQty As Double =
'        Val(gvData.GetFocusedRowCellValue("UnmappedQty"))

'        If mapQty > poAvailableQty Then
'            MsgBox("Mapping quantity exceeds Purchase Order balance.", MsgBoxStyle.Information)
'            txtMQty.Focus()
'            Return False
'        End If
'        Return True
'    End Function
'#End Region

'#Region "Events"
'    Private Sub FrmHelpMapping_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        dtpMDate.Value = Date.Now
'        LoadPOForMapping()
'    End Sub

'    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
'        If gvData.FocusedRowHandle < 0 Then Exit Sub
'        FillData(gvData.FocusedRowHandle)
'    End Sub

'    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
'        If gvData.FocusedRowHandle < 0 Then Exit Sub
'        FillData(gvData.FocusedRowHandle)
'        txtMQty.Focus()
'    End Sub

'    Private Sub gvData_FocusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvData.FocusedRowChanged
'        If e.FocusedRowHandle < 0 Then Exit Sub
'        FillData(e.FocusedRowHandle)
'    End Sub

'    Private Sub txtMQty_TextChanged(sender As Object, e As EventArgs) Handles txtMQty.TextChanged
'        txtTotalRate.Text = Format(Val(txtMQty.Text) * Val(txtPORate.Text), "0.00")
'    End Sub

'    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
'        LoadPOForMapping()
'    End Sub

'    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
'        If Not ValidateMapping() Then Exit Sub

'        Dim poId As Integer = Val(gvData.GetFocusedRowCellValue("POId"))
'        Dim poRate As Double = Val(gvData.GetFocusedRowCellValue("PORate"))
'        Dim mapQty As Double = Val(txtMQty.Text)
'        Dim profit As Double = (SORate - poRate) * mapQty

'        sql_query =
'        "INSERT INTO tbl_PurchaseSalesMapping
'        (MappingNo, MappingDate, POId, SOId, TItemId, MappingQty,
'         PurchaseRate, SalesRate, ProfitAmount,
'         CreatedBy, CreatedDtm, CreatedSysName, CreatedIP)
'         VALUES
'        (" & GetNextMappingNo() & ",
'         '" & Format(dtpMDate.Value, "yyyy-MM-dd") & "',
'         " & poId & ",
'         " & SOId & ",
'         " & TItemId & ",
'         " & mapQty & ",
'         " & poRate & ",
'         " & SORate & ",
'         " & profit & ",
'         " & loggedUserId & ",
'         GETDATE(),
'         '" & Environment.MachineName & "',
'         '" & GetLocalIPAddress() & "')"

'        obj.QueryExecute(sql_query)

'        sql_query =
'        "UPDATE tbl_SalesOrder
'         SET MappedQty = ISNULL(MappedQty,0) + " & mapQty & ",
'             UnmappedQty = SOQty - (ISNULL(MappedQty,0) + " & mapQty & ")
'         WHERE SOId = " & SOId

'        obj.QueryExecute(sql_query)

'        MsgBox("Mapping saved successfully", MsgBoxStyle.Information)
'        LoadPOForMapping()

'        Me.Close()
'    End Sub

'    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
'        Me.Close()
'    End Sub
'#End Region
'End Class

'Imports DevExpress.Utils
'Imports DevExpress.XtraGrid.Columns
'Imports ShivShaktiBullion.Bullion.DB
'Imports System.Globalization

'Public Class FrmHelpMapping

'#Region "Declare"
'    Dim obj As New DBManager
'    Dim ds As New DataSet
'    Dim sql_query As String

'    Public SOId As Integer
'    Public TItemId As Integer
'    Public SOQty As Double
'    Public SORate As Double
'    Public UnmappedQty As Double
'#End Region

'#Region "Utility Functions"
'    Private Function GetLocalIPAddress() As String
'        Try
'            Dim host = Net.Dns.GetHostEntry(Net.Dns.GetHostName())
'            For Each ip In host.AddressList
'                If ip.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
'                    Return ip.ToString()
'                End If
'            Next
'        Catch
'        End Try
'        Return ""
'    End Function

'    Private Function GetNextMappingNo() As Integer
'        sql_query = "SELECT ISNULL(MAX(MappingNo),0) + 1 FROM tbl_PurchaseSalesMapping"
'        Return Val(obj.ScalarExecute(sql_query))
'    End Function
'#End Region

'#Region "Load Purchase Orders"
'    'Private Sub LoadPOForMapping()
'    '    Try
'    '        ds.Clear()

'    '        sql_query =
'    '            "SELECT *
'    '             FROM View_AvailablePurchaseOrderForMapping
'    '             WHERE TItemId = " & TItemId & "
'    '               AND PORate < " & SORate & "
'    '               AvailableQty >= " & UnmappedQty & "
'    '             ORDER BY PORate DESC"

'    '        obj.LoadData(sql_query, ds)

'    '        If ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
'    '            gcData.DataSource = Nothing
'    '            MsgBox("No Purchase Orders available for mapping", MsgBoxStyle.Information)
'    '            Exit Sub
'    '        End If

'    '        gcData.DataSource = ds.Tables(0)
'    '        gvData.PopulateColumns()
'    '        FormatGrid()

'    '    Catch ex As Exception
'    '        MsgBox("Load Error : " & ex.Message, MsgBoxStyle.Critical)
'    '    End Try
'    'End Sub

'    Private Sub LoadPOForMapping()
'        Try
'            ds.Clear()

'            sql_query =
'        "SELECT *
'         FROM View_AvailablePurchaseOrderForMapping
'         WHERE TItemId = " & TItemId & "
'           AND AvailableQty > 0
'           AND PORate < " & SORate.ToString(Globalization.CultureInfo.InvariantCulture) & "
'         ORDER BY PORate DESC"

'            obj.LoadData(sql_query, ds)

'            If ds Is Nothing OrElse ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
'                gcData.DataSource = Nothing
'                MsgBox("No Purchase Orders available for mapping", MsgBoxStyle.Information)
'                Exit Sub
'            End If

'            gcData.DataSource = ds.Tables(0)
'            gvData.PopulateColumns()
'            FormatGrid()

'        Catch ex As Exception
'            MsgBox("Load Error : " & ex.Message, MsgBoxStyle.Critical)
'        End Try
'    End Sub


'    Private Sub FormatGrid()
'        If gvData Is Nothing OrElse gvData.Columns.Count = 0 Then Exit Sub

'        gvData.Columns("MappingId").Visible = False
'        gvData.Columns("SOId").Visible = False
'        gvData.Columns("LedgerId_SO").Visible = False
'        gvData.Columns("LedgerId_PO").Visible = False
'        gvData.Columns("TItemId").Visible = False

'        gvData.Columns("PONo").Caption = "PO No"
'        gvData.Columns("PONumber").Caption = "PO Number"
'        gvData.Columns("PODate").Caption = "PO Date"
'        gvData.Columns("LedgerName").Caption = "Supplier"
'        gvData.Columns("POQty").Caption = "PO Qty"
'        gvData.Columns("MappedQty").Caption = "Mapped Qty"
'        gvData.Columns("UnmappedQty").Caption = "Available Qty"
'        gvData.Columns("PORate").Caption = "Purchase Rate"

'        gvData.OptionsView.ColumnAutoWidth = False
'        gvData.BestFitColumns()
'    End Sub
'#End Region

'#Region "Fill Selected Row"
'    Private Sub FillData(rowHandle As Integer)
'        If gvData Is Nothing OrElse rowHandle < 0 OrElse gvData.RowCount = 0 Then Exit Sub

'        txtPONo.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "PONumber"))
'        txtPartyName.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "LedgerName"))
'        txtPOQty.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "UnmappedQty"))
'        txtPORate.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "PORate"))
'        txtItemName.Text = Convert.ToString(gvData.GetRowCellValue(rowHandle, "TItemName"))
'        txtSOQty.Text = SOQty.ToString("0.00")

'        txtMQty.Clear()
'        txtTotalRate.Clear()
'    End Sub
'#End Region

'#Region "Validation"
'    Private Function ValidateMapping() As Boolean

'        If gvData.FocusedRowHandle < 0 Then
'            MsgBox("Please select Purchase Order", MsgBoxStyle.Information)
'            Return False
'        End If

'        Dim mapQty As Double = Val(txtMQty.Text)
'        Dim poAvailableQty As Double = Val(gvData.GetFocusedRowCellValue("UnmappedQty"))

'        If mapQty <= 0 Then
'            MsgBox("Invalid Mapping Quantity", MsgBoxStyle.Information)
'            txtMQty.Focus()
'            Return False
'        End If

'        ' 🔐 ABSOLUTE RULE
'        If mapQty > SOQty Then
'            MsgBox("Mapping quantity cannot be greater than Sales Order quantity", MsgBoxStyle.Critical)
'            txtMQty.Focus()
'            Return False
'        End If

'        If mapQty > UnmappedQty Then
'            MsgBox("Mapping quantity cannot exceed Sales Order Unmapped quantity", MsgBoxStyle.Critical)
'            txtMQty.Focus()
'            Return False
'        End If

'        If mapQty > poAvailableQty Then
'            MsgBox("Mapping quantity cannot exceed Purchase Order available quantity", MsgBoxStyle.Critical)
'            txtMQty.Focus()
'            Return False
'        End If

'        Return True
'    End Function
'#End Region

'#Region "Events"
'    Private Sub FrmHelpMapping_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        dtpMDate.Value = Date.Now
'        LoadPOForMapping()
'    End Sub

'    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
'        If gvData.FocusedRowHandle >= 0 Then
'            FillData(gvData.FocusedRowHandle)
'        End If
'    End Sub

'    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
'        If gvData.FocusedRowHandle >= 0 Then
'            FillData(gvData.FocusedRowHandle)
'            txtMQty.Focus()
'        End If
'    End Sub

'    Private Sub gvData_FocusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvData.FocusedRowChanged
'        If e.FocusedRowHandle >= 0 Then
'            FillData(e.FocusedRowHandle)
'        End If
'    End Sub

'    Private Sub txtMQty_TextChanged(sender As Object, e As EventArgs) Handles txtMQty.TextChanged
'        txtTotalRate.Text = Format(Val(txtMQty.Text) * Val(txtPORate.Text), "0.00")
'    End Sub

'    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
'        LoadPOForMapping()
'    End Sub

'    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
'        If Not ValidateMapping() Then Exit Sub

'        Dim poId As Integer = Val(gvData.GetFocusedRowCellValue("POId"))
'        Dim poRate As Double = Val(gvData.GetFocusedRowCellValue("PORate"))
'        Dim mapQty As Double = Val(txtMQty.Text)
'        Dim profit As Double = (SORate - poRate) * mapQty

'        ' INSERT MAPPING (MULTIPLE PO SUPPORTED)
'        sql_query =
'        "INSERT INTO tbl_PurchaseSalesMapping
'        (MappingNo, MappingDate, POId, SOId, TItemId, MappingQty,
'         PurchaseRate, SalesRate, ProfitAmount,
'         CreatedBy, CreatedDtm, CreatedSysName, CreatedIP)
'         VALUES
'        (" & GetNextMappingNo() & ",
'         '" & Format(dtpMDate.Value, "yyyy-MM-dd") & "',
'         " & poId & ",
'         " & SOId & ",
'         " & TItemId & ",
'         " & mapQty & ",
'         " & poRate & ",
'         " & SORate & ",
'         " & profit & ",
'         " & loggedUserId & ",
'         GETDATE(),
'         '" & Environment.MachineName & "',
'         '" & GetLocalIPAddress() & "')"

'        obj.QueryExecute(sql_query)

'        ' UPDATE SALES ORDER
'        sql_query =
'        "UPDATE tbl_SalesOrder
'         SET MappedQty = ISNULL(MappedQty,0) + " & mapQty & ",
'             UnmappedQty = SOQty - (ISNULL(MappedQty,0) + " & mapQty & ")
'         WHERE SOId = " & SOId

'        obj.QueryExecute(sql_query)

'        MsgBox("Mapping saved successfully", MsgBoxStyle.Information)
'        LoadPOForMapping()
'        Me.Close()
'    End Sub

'    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
'        Me.Close()
'    End Sub
'#End Region
'"SELECT 
'    PO.POId, PO.PONo, PO.PONumber, PO.PODate,
'    PO.TItemId, PO.POQty, PO.PORate,
'    I.TItemName,
'    L.LedgerName,
'    PO.POQty - ISNULL(SUM(M.MappingQty),0) AS AvailableForMapping
' FROM tbl_PurchaseOrder PO
' INNER JOIN tbl_TItemMaster I ON PO.TItemId = I.TItemId
' INNER JOIN tbl_LedgerMaster L ON PO.LedgerId = L.LedgerId
' LEFT JOIN tbl_PurchaseSalesMapping M ON PO.POId = M.POId
' WHERE PO.TItemId = " & TItemId & "
'   AND PO.PORate < " & SORate.ToString(CultureInfo.InvariantCulture) & "
' GROUP BY 
'    PO.POId, PO.PONo, PO.PONumber, PO.PODate,
'    PO.TItemId, PO.POQty, PO.PORate,
'    I.TItemName, L.LedgerName
' HAVING PO.POQty - ISNULL(SUM(M.MappingQty),0) > 0
' ORDER BY PO.PORate DESC"
'End Class

Imports DevExpress.XtraGrid.Views.Grid
Imports ShivShaktiBullion.Bullion.DB
Imports System.Globalization

Public Class FrmHelpMapping

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String

    Public SOId As Integer
    Public TItemId As Integer
    Public SOQty As Double
    Public SORate As Double
    Public UnmappedQty As Double
#End Region

#Region "Utility"
    Private Function GetLocalIPAddress() As String
        Try
            For Each ip In Net.Dns.GetHostEntry(Net.Dns.GetHostName()).AddressList
                If ip.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
                    Return ip.ToString()
                End If
            Next
        Catch
        End Try
        Return ""
    End Function

    Private Function GetNextMappingNo() As Integer
        Return Val(obj.ScalarExecute(
            "SELECT ISNULL(MAX(MappingNo),0) + 1 FROM tbl_PurchaseSalesMapping"))
    End Function
#End Region

#Region "Load Purchase Orders"
    Private Sub LoadPOForMapping()
        Try
            ds.Clear()

            sql_query =
"SELECT 
    po.POId,
    po.PONo,
    po.PONumber,
    po.PODate,
    l.LedgerName,
    po.TItemId,
    i.TItemName AS ItemName,
    po.POQty,
    po.PORate,
    ISNULL(SUM(m.MappingQty),0) AS TotalMappedQty,
    (po.POQty - ISNULL(SUM(m.MappingQty),0)) AS AvailableForMapping
FROM tbl_PurchaseOrder po
LEFT JOIN tbl_LedgerMaster l ON po.LedgerId = l.LedgerId
LEFT JOIN tbl_TItemMaster i ON po.TItemId = i.TItemId
LEFT JOIN tbl_PurchaseSalesMapping m ON po.POId = m.POId
WHERE po.TItemId = " & TItemId & "
  AND po.PORate < " & SORate.ToString(CultureInfo.InvariantCulture) & "
GROUP BY
    po.POId, po.PONo, po.PONumber, po.PODate,
    l.LedgerName, po.TItemId, i.TItemName,
    po.POQty, po.PORate
HAVING (po.POQty - ISNULL(SUM(m.MappingQty),0)) > 0
ORDER BY po.PORate DESC"

            obj.LoadData(sql_query, ds)

            If ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
                gcData.DataSource = Nothing
                MsgBox("No Purchase Orders available for mapping", MsgBoxStyle.Information)
                Exit Sub
            End If

            gcData.DataSource = ds.Tables(0)
            gvData = CType(gcData.MainView, GridView)
            gvData.PopulateColumns()

            FormatGrid()
            
        Catch ex As Exception
            MsgBox("Load Error : " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub FormatGrid()
        If gvData Is Nothing OrElse gvData.Columns.Count = 0 Then Exit Sub
        gvData.Columns("POId").Visible = False
        gvData.Columns("TItemId").Visible = False

        gvData.Columns("PONo").Caption = "PO No"
        gvData.Columns("PONumber").Caption = "PO Number"
        gvData.Columns("PODate").Caption = "PO Date"
        gvData.Columns("LedgerName").Caption = "Supplier"
        gvData.Columns("ItemName").Caption = "Item"
        gvData.Columns("POQty").Caption = "PO Qty"
        gvData.Columns("TotalMappedQty").Caption = "Mapped Qty"
        gvData.Columns("AvailableForMapping").Caption = "Available Qty"
        gvData.Columns("PORate").Caption = "Purchase Rate"

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub
#End Region

#Region "Fill Data"
    Private Sub FillData(rowHandle As Integer)
        If rowHandle < 0 Then Exit Sub

        txtPONo.Text = gvData.GetRowCellValue(rowHandle, "PONumber").ToString()
        txtPartyName.Text = gvData.GetRowCellValue(rowHandle, "LedgerName").ToString()
        txtItemName.Text = gvData.GetRowCellValue(rowHandle, "ItemName").ToString()
        txtPOQty.Text = gvData.GetRowCellValue(rowHandle, "AvailableForMapping").ToString()
        txtPORate.Text = gvData.GetRowCellValue(rowHandle, "PORate").ToString()
        txtSOQty.Text = UnmappedQty.ToString("0.00")

        txtMQty.Clear()
        txtTotalRate.Clear()
    End Sub
#End Region

#Region "Validation"
    Private Function ValidateMapping() As Boolean
        If gvData.FocusedRowHandle < 0 Then
            MsgBox("Please select Purchase Order")
            Return False
        End If

        Dim mapQty As Double = Val(txtMQty.Text)
        Dim poAvailable As Double = Val(gvData.GetFocusedRowCellValue("AvailableForMapping"))

        If mapQty <= 0 Then Return False
        If mapQty > SOQty Then
            MsgBox("Qty cannot exceed Sales Order Qty")
            Return False
        End If
        If mapQty > UnmappedQty Then
            MsgBox("Qty exceeds Sales Order balance")
            Return False
        End If
        If mapQty > poAvailable Then
            MsgBox("Qty exceeds Purchase Order availability")
            Return False
        End If

        Return True
    End Function
#End Region

#Region "Events"
    Private Sub FrmHelpMapping_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpMDate.Value = Date.Now
        LoadPOForMapping()
    End Sub

    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
        FillData(gvData.FocusedRowHandle)
    End Sub

    Private Sub txtMQty_TextChanged(sender As Object, e As EventArgs) Handles txtMQty.TextChanged
        txtTotalRate.Text = Format(Val(txtMQty.Text) * Val(txtPORate.Text), "0.00")
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateMapping() Then Exit Sub

        Dim poId As Integer = Val(gvData.GetFocusedRowCellValue("POId"))
        Dim poRate As Double = Val(gvData.GetFocusedRowCellValue("PORate"))
        Dim mapQty As Double = Val(txtMQty.Text)
        Dim profit As Double = (SORate - poRate) * mapQty

        obj.QueryExecute(
        "INSERT INTO tbl_PurchaseSalesMapping
        (MappingNo, MappingDate, POId, SOId, TItemId, MappingQty,
         PurchaseRate, SalesRate, ProfitAmount,
         CreatedBy, CreatedDtm, CreatedSysName, CreatedIP)
         VALUES
        (" & GetNextMappingNo() & ",
         '" & Format(dtpMDate.Value, "yyyy-MM-dd") & "',
         " & poId & ",
         " & SOId & ",
         " & TItemId & ",
         " & mapQty & ",
         " & poRate & ",
         " & SORate & ",
         " & profit & ",
         " & loggedUserId & ",
         GETDATE(),
         '" & Environment.MachineName & "',
         '" & GetLocalIPAddress() & "')")

        obj.QueryExecute(
        "UPDATE tbl_SalesOrder
         SET
            MappedQty   = ISNULL(MappedQty,0) + " & mapQty & ",
            UnmappedQty = ISNULL(UnmappedQty,0) - " & mapQty & "
         WHERE SOId = " & SOId)

        MsgBox("Mapping saved successfully", MsgBoxStyle.Information)
        Me.Close()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub gcData_Click(sender As Object, e As EventArgs) Handles gcData.Click
        If gvData.FocusedRowHandle >= 0 Then
            FillData(gvData.FocusedRowHandle)
        End If
    End Sub

    Private Sub gvData_FocusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvData.FocusedRowChanged

        If e.FocusedRowHandle >= 0 Then
            FillData(e.FocusedRowHandle)
        End If
    End Sub
#End Region

End Class