Imports Asg.Common
Imports System.Data.SqlClient

Public Class clstestimonials
    Dim objdbcomd As New dbfunctionscommand
    Dim objLogs As New Utils.Logs

    Function gettestimonials(Optional ByVal _actioncode As String = "",
                             Optional ByVal _lang As String = "",
                             Optional ByVal _langcode As Integer = Nothing,
                             Optional ByVal _testimonialid As Integer = Nothing,
                             Optional ByVal _activestatus As Integer = Nothing,
                             Optional ByVal _searchxml As String = "",
                             Optional ByVal _dbname As String = "",
                             Optional ByVal _server As String = "",
                             Optional ByVal _cmdcomments As String = "1") As DataTable

        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spTestimonial")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@LangCode", IIf(_langcode = Nothing, DBNull.Value, _langcode))
            cmd.Parameters.AddWithValue("@TestimonialId", IIf(_testimonialid = Nothing, DBNull.Value, _testimonialid))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))
            cmd.Parameters.AddWithValue("@SearchXML", IIf(_searchxml = "", DBNull.Value, _searchxml))
            dt = objdbcomd.gettable(cmd, _dbname, _server)

            ' If SearchXML <> "" Then
            '   objLogs.WriteResponse("spTestimonial" & ActionCode & "," & Lang & "," & LangCode & "," & TestimonialId & "," & ActiveStatus & "," & SearchXML)
            ' End If

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function

End Class
