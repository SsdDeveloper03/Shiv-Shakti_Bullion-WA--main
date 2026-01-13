Imports System.Drawing.Printing
Imports DevExpress.LookAndFeel
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
Imports ShivShaktiBullion.Bullion.DB

Public Class FrmPurchesReport

#Region "Declare"
    Dim obj As New DBManager
    Dim ds As New DataSet
    Dim sql_query As String

#End Region


    Private Sub gridFill()
        ds.Clear()

        sql_query = "
SELECT *
FROM View_POMaster
WHERE PODate BETWEEN '" & Format(M_YrStart, "yyyy-MM-dd") & "'
                  AND '" & Format(M_YrEnd, "yyyy-MM-dd") & "'
ORDER BY POId DESC"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)

        gvData.OptionsView.ColumnAutoWidth = False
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

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Record: {0}"

        gvData.Columns("POId").SortOrder = DevExpress.Data.ColumnSortOrder.Descending
        RestoreLayout(gvData, "frmPurchaseOrder")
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

    Private Sub ComboFillVendor(ByVal lkpVendorName As DevExpress.XtraEditors.LookUpEdit, ByVal sql_query As String)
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


    Private Sub lkpItemName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpItemName.EditValueChanged
        If lkpItemName.EditValue Is Nothing Then
            gvData.ActiveFilter.Clear()
            Return
        End If

        Dim itemId As Integer = Convert.ToInt32(lkpItemName.EditValue)

        gvData.ActiveFilterString = "[TItemId] = " & itemId
    End Sub

    Private Sub lkpVendorName_EditValueChanged(sender As Object, e As EventArgs) Handles lkpVendorName.EditValueChanged
        If lkpVendorName.EditValue Is Nothing Then
            gvData.ActiveFilterString = ""
            Return
        End If

        Dim LedgerId As Integer = Convert.ToInt32(lkpVendorName.EditValue)

        gvData.ActiveFilterString = "[LedgerId] = " & LedgerId
    End Sub


    Private Sub ForPurchesReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd

        LoadTime()
    End Sub

    Private Sub LoadTime()
        ComboFillItem(lkpItemName, "SELECT TItemId, TItemName FROM tbl_TItemMaster ORDER BY TItemName")
        ComboFillVendor(lkpVendorName, "SELECT LedgerId, LedgerName FROM tbl_LedgerMaster WHERE G_Id = 6 ORDER BY LedgerName")
        gridFill()
    End Sub



    Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
        RefreshClickTime()
    End Sub

    Private Sub RefreshClickTime()
        ClearSearch()
        gridFill()
    End Sub
    Private Sub ClearSearch()
        lkpItemName.EditValue = Nothing
        lkpVendorName.EditValue = Nothing
        gvData.ActiveFilter.Clear()
    End Sub

    Private Sub gcData_MouseDown(sender As Object, e As MouseEventArgs) Handles gcData.MouseDown
        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(gcData, e.Location)
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click

        SaveLayout(gvData, "FrmSalesReport", Me)

    End Sub

    Private Sub RenameFiledToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameFiledToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = InputBox("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog

        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXlsx(sfd.FileName & ".xlsx")
        End If
    End Sub



    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        MultiFileExportToExcel()
    End Sub

    Public Sub MultiFileExportToExcel()
        Using saveDialog = New SaveFileDialog()
            saveDialog.Filter = "Excel (.xlsx)|*.xlsx"
            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim printingSystem = New PrintingSystemBase()
                Dim compositeLink = New CompositeLinkBase()
                compositeLink.PrintingSystemBase = printingSystem

                Dim link1 = New PrintableComponentLinkBase()
                link1.Component = gcData
                'Dim link2 = New PrintableComponentLinkBase()
                'link2.Component = grdRData

                compositeLink.Links.Add(link1)
                'compositeLink.Links.Add(link2)

                Dim options = New XlsxExportOptions()
                options.ExportMode = XlsxExportMode.SingleFilePageByPage

                compositeLink.CreatePageForEachLink()
                compositeLink.ExportToXlsx(saveDialog.FileName, options)
            End If
        End Using
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            PreviewPrintableComponent_Pakiza(gcData, gcData.LookAndFeel)
        Catch ex As Exception
            MessageBox.Show("Print Error : " & ex.Message, "Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PreviewPrintableComponent_Pakiza(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {"Pakiza", ""})
        ' Create a link that will print a control.  
        Dim link As New PrintableComponentLink() With {
            .PrintingSystemBase = New PrintingSystem(),
            .Component = component,
            .Landscape = True,
            .PaperKind = PaperKind.A4,
            .Margins = New Margins(0.5, 0.5, 0.5, 0.5),
            .PageHeaderFooter = New PageHeaderFooter(pgHArea, Nothing)
        }
        ' Show the report. 
        link.ShowRibbonPreview(lookAndFeel)
    End Sub
End Class