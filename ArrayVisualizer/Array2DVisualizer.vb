Imports System.Windows.Forms
Imports Microsoft.VisualStudio.DebuggerVisualizers
<Assembly: DebuggerVisualizer(
    GetType(Array2DVisualizer.Visualizer),
    GetType(VisualizerObjectSource),
    Target:=GetType(System.Array),
    Description:="2D Array Visualizer")>
Namespace Array2DVisualizer

    Public Class Visualizer
        Inherits DialogDebuggerVisualizer
        Public Sub New()
            MyBase.New(FormatterPolicy.Json)
        End Sub
        Protected Overrides Sub Show(windowService As IDialogVisualizerService, objectProvider As IVisualizerObjectProvider)
            Try
                Dim _objectProvider = DirectCast(objectProvider, IVisualizerObjectProvider3)

                Dim arr As Object()() = Nothing
                Dim rows As Integer
                Dim cols As Integer
                getArrayDetails(_objectProvider, arr, rows, cols)
                Dim Visualizer_form As New Form1(_objectProvider)
                Visualizer_form.LoadArray(arr, rows, cols)
                windowService.ShowDialog(Visualizer_form)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        End Sub
        Public Shared Sub getArrayDetails(_objectProvider As IVisualizerObjectProvider3, ByRef arr As Object()(), ByRef rows As Integer, ByRef cols As Integer)
            Dim jsonWrapper = _objectProvider.GetDeserializableObject()
            arr = jsonWrapper.ToObject(Of Object()())()
            If arr Is Nothing Then
                MessageBox.Show("Unable to deserialize array.")
                Return
            End If
            If arr Is Nothing OrElse arr.Length = 0 Then Return
            rows = arr.Length
            cols =
                    arr.Where(Function(r) r IsNot Nothing).
                        Select(Function(r) r.Length).
                            DefaultIfEmpty(0).
                                Max()
        End Sub
    End Class

End Namespace
