Imports System.Data.SqlClient
Imports Asg.Common

Public Class clscontactus
    Dim objLogs As New Utils.Logs
    Dim objdbcomd As New dbfunctionscommand
    Function contactus(Optional ByVal _actioncode As String = "",
                        Optional ByVal _name As String = "",
                        Optional ByVal _email As String = "",
                        Optional ByVal _message As String = "",
                        Optional ByVal _remoteip As String = "",
                        Optional ByVal _browsetype As String = "",
                        Optional ByVal _userid As String = "",
                        Optional ByVal _activestatus As Integer = Nothing,
                        Optional ByVal _searchxml As String = "",
                        Optional ByVal _dbname As String = "",
                        Optional ByVal _server As String = "",
                        Optional ByVal _cmdcomments As String = ""
                      ) As DataTable



        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spContactusDML")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Name", IIf(_name = "", DBNull.Value, _name))
            cmd.Parameters.AddWithValue("@Email", IIf(_email = "", DBNull.Value, _email))
            cmd.Parameters.AddWithValue("@Message", IIf(_message = "", DBNull.Value, _message))
            cmd.Parameters.AddWithValue("@RemoteIp", IIf(_remoteip = "", DBNull.Value, _remoteip))
            cmd.Parameters.AddWithValue("@BrowseType", IIf(_browsetype = "", DBNull.Value, _browsetype))
            cmd.Parameters.AddWithValue("@UserId", IIf(_userid = "", DBNull.Value, _userid))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))
            cmd.Parameters.AddWithValue("@SearchXML", IIf(_searchxml = "", DBNull.Value, _searchxml))
            dt = objdbcomd.gettable(cmd, _dbname, _server)

            '  If ActionCode = "2" Then
            ' objLogs.WriteResponse("spContactusDML" & ActionCode & "," & Name & "," & Email & "," & Message & "," & RemoteIp & "," & BrowseType & "," & UserId & "," & ActiveStatus & "," & SearchXML)
            ' End If

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function

End Class
