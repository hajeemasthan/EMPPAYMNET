Imports System.Data.SqlClient
Imports Asg.Common
Public Class ClsEmployeeDetails
    Dim objdbcomd As New dbfunctionscommand
    Dim objLogs As New Utils.Logs
    Function Employeedetails(Optional ByVal _actioncode As String = "",
                              Optional ByVal _comments As String = "",
                              Optional ByVal _searchXML As String = "",
                              Optional ByVal _dbname As String = "",
                              Optional ByVal _server As String = "",
                              Optional ByVal _cmdcomments As String = "") As DataTable

        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spPayrollempyoeeDML")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@actionCode ", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@comments", IIf(_comments = "", DBNull.Value, _comments))
            cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

            dt = objdbcomd.gettable(cmd, _dbname, _server)

            'If _actioncode = "19" Then
            '    objLogs.WriteResponse("[dbo].[spPayrollempyoeeDML]" & _actioncode & "," & _comments & "," & _searchXML)
            'End If

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function
End Class