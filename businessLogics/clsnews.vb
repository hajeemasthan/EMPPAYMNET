Imports System.Data.SqlClient
Imports System.Data
Imports Asg.Common
Public Class clsnews
    Dim objdbcomd As New dbfunctionscommand
    Dim objLogs As New Utils.Logs

    Function readnews(Optional ByVal _actioncode As String = "",
                        Optional ByVal _lang As String = "",
                        Optional ByVal _divisionid As String = "",
                        Optional ByVal _newsid As String = "",
                        Optional ByVal _activestatus As String = "",
                        Optional ByVal _newscount As String = "",
                        Optional ByVal _year As String = "",
                        Optional ByVal _searchxml As String = "",
                        Optional ByVal _dbname As String = "",
                        Optional ByVal _server As String = "",
                        Optional ByVal _cmdcomments As String = "") As DataTable




        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spreadnews")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@divisionid", IIf(_divisionid = "", DBNull.Value, _divisionid))
            cmd.Parameters.AddWithValue("@newsid", IIf(_newsid = "", DBNull.Value, _newsid))
            cmd.Parameters.AddWithValue("@activestatus", IIf(_activestatus = "", DBNull.Value, _activestatus))
            cmd.Parameters.AddWithValue("@newscount", IIf(_newscount = "", DBNull.Value, _newscount))
            cmd.Parameters.AddWithValue("@year", IIf(_year = "", DBNull.Value, _year))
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
