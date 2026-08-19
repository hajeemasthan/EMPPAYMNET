Namespace Entities
    Public Class DataSets
        Public Shared Function AlphabeticSort(ByVal sortfield As String, ByVal dtTable As DataTable, ByVal sortOrder As Integer) As DataTable
            Dim dsSorted As New DataSet
            Dim columnKey As String = sortfield
            Dim sortDirection As String = ""
            Dim sortFormat As String = "{0} {1}"
            Select Case sortOrder
                Case 0
                    sortDirection = "ASC"
                Case 1
                    sortDirection = "DESC"
                Case Else
                    sortDirection = "ASC"
            End Select
            dtTable.DefaultView.Sort = String.Format(sortFormat, columnKey, sortDirection)
            Return dtTable.DefaultView.Table
        End Function

        Public Shared Function getDataTableOfAlfabets() As DataTable
            Dim dt As New DataTable("dtAlfabets")
            dt.Columns.Add("ID")
            dt.Columns.Add("Alfabet")
            dt.Rows.Add()
            dt.Rows(dt.Rows.Count - 1)("ID") = "-1"
            dt.Rows(dt.Rows.Count - 1)("Alfabet") = "*"
            For cr As Integer = 0 To 25
                dt.Rows.Add()
                dt.Rows(dt.Rows.Count - 1)("ID") = cr + 65
                dt.Rows(dt.Rows.Count - 1)("Alfabet") = Convert.ToChar(cr + 65)
            Next
            Return dt
        End Function

    End Class




End Namespace
