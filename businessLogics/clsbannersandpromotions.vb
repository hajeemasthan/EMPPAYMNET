Imports Asg.Common
Imports System.Data.SqlClient

Public Class clsbannersandpromotions

    Dim objdbcomd As New dbfunctionscommand
    Dim objLogs As New Utils.Logs

    Function getbanners(Optional ByVal _actioncode As String = "",
                        Optional ByVal _lang As String = "",
                        Optional ByVal _langcode As Integer = Nothing,
                        Optional ByVal _bmsid As Integer = Nothing,
                        Optional ByVal _catid As Integer = Nothing,
                        Optional ByVal _typeid As Integer = Nothing,
                        Optional ByVal _divisionid As Integer = Nothing,
                        Optional ByVal _referenceid As Integer = Nothing,
                        Optional ByVal _countrytype As Integer = Nothing,
                        Optional ByVal _activestatus As Integer = Nothing,
                        Optional ByVal _orderid As Integer = Nothing,
                        Optional ByVal _searchxml As String = "",
                        Optional ByVal _dbname As String = "",
                        Optional ByVal _server As String = "",
                        Optional ByVal _cmdcomments As String = "") As DataTable

        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spReadBanners")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@LangCode", IIf(_langcode = Nothing, DBNull.Value, _langcode))
            cmd.Parameters.AddWithValue("@BMSID", IIf(_bmsid = Nothing, DBNull.Value, _bmsid))
            cmd.Parameters.AddWithValue("@CatId", IIf(_catid = Nothing, DBNull.Value, _catid))
            cmd.Parameters.AddWithValue("@TypeId", IIf(_typeid = Nothing, DBNull.Value, _typeid))
            cmd.Parameters.AddWithValue("@DivisionId", IIf(_divisionid = Nothing, DBNull.Value, _divisionid))
            cmd.Parameters.AddWithValue("@ReferenceId", IIf(_referenceid = Nothing, DBNull.Value, _referenceid))
            cmd.Parameters.AddWithValue("@Countrytype", IIf(_countrytype = Nothing, DBNull.Value, _countrytype))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))
            cmd.Parameters.AddWithValue("@OrderId", IIf(_orderid = Nothing, DBNull.Value, _orderid))
            cmd.Parameters.AddWithValue("@SearchXML", IIf(_searchxml = "", DBNull.Value, _searchxml))

            dt = objdbcomd.gettable(cmd, _dbname, _server)

            ' If SearchXML <> "" Then
            '  objLogs.WriteResponse("spReadBanners" & ActionCode & "," & Lang & "," & LangCode & "," & BMSID & "," & CatId & "," & TypeId & "," & DivisionId & "," & ReferenceId & "," & Countrytype & "," & ActiveStatus & "," & OrderId & "," & SearchXML)
            ' End If

        Catch ex As Exception

            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function

End Class
