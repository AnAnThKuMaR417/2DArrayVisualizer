Imports System.Windows.Forms
Imports Microsoft.VisualStudio.DebuggerVisualizers

Public Class Form1
    Private _arr As Object()()
    Private _rows As Integer
    Private _cols As Integer
    Private _objectProvider As IVisualizerObjectProvider3
    Public Sub New(provider As IVisualizerObjectProvider3)
        InitializeComponent()
        _objectProvider = provider
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim menu As New ContextMenuStrip()
        menu.Items.Add("Copy", Nothing, AddressOf CopySelectedCells)
        dgv.ContextMenuStrip = menu

        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgv.AutoResizeRowHeadersWidth(DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders)

    End Sub
    Public Sub LoadArray(arr As Object()(), rows As Integer, cols As Integer)
        Me.Text = $"Jagged Array Visualizer - {arr.GetType()}"
        dgv.SuspendLayout()

        dgv.Columns.Clear()
        dgv.Rows.Clear()
        For j = 0 To cols - 1
            dgv.Columns.Add($"C{j}", $"[{j}]")
            dgv.Columns(j).SortMode = DataGridViewColumnSortMode.Automatic
        Next
        dgv.Rows.Add(rows)
        For i = 0 To rows - 1
            dgv.Rows(i).HeaderCell.Value = $"[{i}]"
            If arr(i) Is Nothing Then Continue For
            For j = 0 To cols - 1
                Dim val = arr(i)(j)
                dgv.Rows(i).Cells(j).Value = If(val, DBNull.Value)
            Next
        Next
        dgv.ResumeLayout()
    End Sub

    Private Sub CopySelectedCells(sender As Object, e As EventArgs)

        If dgv.GetCellCount(DataGridViewElementStates.Selected) = 0 Then Return

        Clipboard.SetDataObject(dgv.GetClipboardContent())

    End Sub

    Private Sub RefreshToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RefreshToolStripMenuItem.Click
        Dim arr As Object()() = Nothing
        Dim rows As Integer
        Dim cols As Integer
        Array2DVisualizer.Visualizer.getArrayDetails(_objectProvider, arr, rows, cols)
        LoadArray(arr, rows, cols)
    End Sub
End Class
