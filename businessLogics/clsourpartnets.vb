Imports System.Data
Imports Asg.Common
Imports System.Data.SqlClient

Public Class clsourpartnets
    Dim objdbcomd As New dbfunctionscommand
    Dim objLogs As New Utils.Logs

    Function getourpartners(Optional _actioncode As String = "",
                            Optional _lang As String = "",
                            Optional _langtype As Integer = Nothing,
                            Optional _pid As Integer = Nothing,
                            Optional _pcatid As Integer = Nothing,
                            Optional _applicationid As Integer = Nothing,
                            Optional _socialmediaid As Integer = Nothing,
                            Optional _limitedoffertype As String = "",
                            Optional _activestatus As Integer = Nothing,
                            Optional _searchxml As String = "",
                            Optional _dbname As String = "",
                            Optional _server As String = "",
                            Optional _cmdcomments As String = "1") As DataTable

        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spReadOurPartners")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@Langtype", IIf(_langtype = Nothing, DBNull.Value, _langtype))
            cmd.Parameters.AddWithValue("@pid", IIf(_pid = Nothing, DBNull.Value, _pid))
            cmd.Parameters.AddWithValue("@pcatid", IIf(_pcatid = Nothing, DBNull.Value, _pcatid))
            cmd.Parameters.AddWithValue("@ApplicationID", IIf(_applicationid = Nothing, DBNull.Value, _applicationid))
            cmd.Parameters.AddWithValue("@SocialMediaId", IIf(_socialmediaid = Nothing, DBNull.Value, _socialmediaid))
            cmd.Parameters.AddWithValue("@limitedoffertype", IIf(_limitedoffertype = Nothing, DBNull.Value, _limitedoffertype))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))
            cmd.Parameters.AddWithValue("@SearchXML", IIf(_searchxml = "", DBNull.Value, _searchxml))
            dt = objdbcomd.gettable(cmd, _dbname, _server)

            'If _actioncode = "8" Then
            '    objLogs.WriteResponse("spReadOurPartners" & _actioncode & "," & _lang & "," & _langtype & "," & _applicationid & "," & _PartnerId & "," & SocialMediaId & "," & ActiveStatus & "," & SearchXML)
            'End If

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function


    Function getourpartners_new(Optional _actioncode As String = "",
                            Optional _lang As String = "",
                            Optional _langtype As Integer = Nothing,
                            Optional _pid As Integer = Nothing,
                            Optional _pcatid As Integer = Nothing,
                            Optional _applicationid As Integer = Nothing,
                            Optional _socialmediaid As Integer = Nothing,
                            Optional _limitedoffertype As String = "",
                            Optional _activestatus As Integer = Nothing,
                            Optional _catid As String = "",
                            Optional _locationid As String = "",
                            Optional _disid As String = "",
                            Optional _searchxml As String = "",
                            Optional _dbname As String = "",
                            Optional _server As String = "",
                            Optional _cmdcomments As String = "1") As DataTable

        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spReadOurPartners_New")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@Langtype", IIf(_langtype = Nothing, DBNull.Value, _langtype))
            cmd.Parameters.AddWithValue("@pid", IIf(_pid = Nothing, DBNull.Value, _pid))
            cmd.Parameters.AddWithValue("@pcatid", IIf(_pcatid = Nothing, DBNull.Value, _pcatid))
            cmd.Parameters.AddWithValue("@ApplicationID", IIf(_applicationid = Nothing, DBNull.Value, _applicationid))
            cmd.Parameters.AddWithValue("@SocialMediaId", IIf(_socialmediaid = Nothing, DBNull.Value, _socialmediaid))
            cmd.Parameters.AddWithValue("@limitedoffertype", IIf(_limitedoffertype = Nothing, DBNull.Value, _limitedoffertype))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))
            cmd.Parameters.AddWithValue("@catid", IIf(_catid = "", DBNull.Value, _catid))
            cmd.Parameters.AddWithValue("@locationid", IIf(_locationid = "", DBNull.Value, _locationid))
            cmd.Parameters.AddWithValue("@disid", IIf(_disid = "", DBNull.Value, _disid))
            cmd.Parameters.AddWithValue("@SearchXML", IIf(_searchxml = "", DBNull.Value, _searchxml))
            dt = objdbcomd.gettable(cmd, _dbname, _server)

            If _actioncode = "1" Then
                objLogs.WriteResponse("spReadOurPartners_New" & _actioncode & "," & _lang & "," & _langtype & "," & _pid & "," & _pcatid & "," & _applicationid & "," & _socialmediaid & "," & _limitedoffertype & "," & _activestatus & "," & _catid & "," & _locationid & "," & _disid & "," & _searchxml)
            End If

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function
End Class
