Imports System.Data.SqlClient
Imports Asg.Common

Namespace dealermodelcodemgt
    Public Class clsdealermodelcodemgt

    End Class

    Public Class clsmodelcodemgt

        Dim objLogs As New Utils.Logs
        Dim objdbcomd As New dbfunctionscommand

        Function modelcodemgt(Optional ByVal _actioncode As String = "",
                                Optional ByVal _materialcode As String = "",
                                Optional ByVal _materialcodedesc1 As String = "",
                                Optional ByVal _materialcodedesc2 As String = "",
                                Optional ByVal _aspect As String = "",
                                Optional ByVal _tyrewidth As String = "",
                                Optional ByVal _tyrerim As String = "",
                                Optional ByVal _quandity As String = "",
                                Optional ByVal _comments As String = "",
                                Optional ByVal _searchXML As String = "",
                                Optional ByVal _dbname As String = "",
                                Optional ByVal _server As String = "",
                                Optional ByVal _cmdcomments As String = "") As DataTable

            Dim dt As DataTable = Nothing
            Try
                Dim cmd = New SqlCommand("spmodelcodemgt")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
                cmd.Parameters.AddWithValue("@materialcode", IIf(_materialcode = "", DBNull.Value, _materialcode))
                cmd.Parameters.AddWithValue("@materialcodedesc1", IIf(_materialcodedesc1 = "", DBNull.Value, _materialcodedesc1))
                cmd.Parameters.AddWithValue("@materialcodedesc2", IIf(_materialcodedesc2 = "", DBNull.Value, _materialcodedesc2))
                cmd.Parameters.AddWithValue("@aspect", IIf(_aspect = "", DBNull.Value, _aspect))
                cmd.Parameters.AddWithValue("@tyrewidth", IIf(_tyrewidth = "", DBNull.Value, _tyrewidth))
                cmd.Parameters.AddWithValue("@tyrerim", IIf(_tyrerim = "", DBNull.Value, _tyrerim))
                cmd.Parameters.AddWithValue("@quandity", IIf(_quandity = "", DBNull.Value, _quandity))
                cmd.Parameters.AddWithValue("@comments", IIf(_comments = "", DBNull.Value, _comments))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                'If _actioncode = "1" Then
                '    objLogs.WriteResponse("spReadCompanyInfo" & _actioncode & "," & _lang & "," & _id & "," & _activestatus)
                'End If

            Catch ex As Exception
                objLogs.ReportError(ex, _cmdcomments)
                Return dt
            End Try
            Return dt

        End Function

    End Class
    'reading model code from my databse yo show it in interface where dealer can add his modelcodes
    Public Class clsreadmodelcodes
        Dim objLogs As New Utils.Logs
        Dim objdbcomd As New dbfunctionscommand
        Function readmodelcodemgt(Optional ByVal _actioncode As String = "",
                                Optional ByVal _catid As String = "",
                                Optional ByVal _comments As String = "",
                                Optional ByVal _searchXML As String = "",
                                Optional ByVal _dbname As String = "",
                                Optional ByVal _server As String = "",
                                Optional ByVal _cmdcomments As String = "") As DataTable

            Dim dt As DataTable = Nothing
            Try
                Dim cmd = New SqlCommand("spmodelcode_ui")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
                cmd.Parameters.AddWithValue("@catid", IIf(_catid = "", DBNull.Value, _catid))
                cmd.Parameters.AddWithValue("@comments", IIf(_comments = "", DBNull.Value, _comments))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                'If _actioncode = "1" Then
                '    objLogs.WriteResponse("spReadCompanyInfo" & _actioncode & "," & _lang & "," & _id & "," & _activestatus)
                'End If

            Catch ex As Exception
                objLogs.ReportError(ex, _cmdcomments)
                Return dt
            End Try
            Return dt

        End Function
    End Class

    ' this class using it for adding the deatils to view cart table.
    Public Class clsviewcartdetails
        Dim objLogs As New Utils.Logs
        Dim objdbcomd As New dbfunctionscommand
        Function viewcartdetails(Optional ByVal _actioncode As String = "",
                                Optional ByVal _catid As String = "",
                                Optional ByVal _userid As String = "",
                                Optional ByVal _bpnumber As String = "",
                                Optional ByVal _modelcode As String = "",
                                Optional ByVal _modeldes As String = "",
                                Optional ByVal _qty As String = "",
                                Optional ByVal _aspect As String = "",
                                Optional ByVal _tyrewidth As String = "",
                                Optional ByVal _tyrerim As String = "",
                                Optional ByVal _comments As String = "",
                                Optional ByVal _searchXML As String = "",
                                Optional ByVal _dbname As String = "",
                                Optional ByVal _server As String = "",
                                Optional ByVal _cmdcomments As String = "") As DataTable

            Dim dt As DataTable = Nothing
            Try
                Dim cmd = New SqlCommand("spviewcardetails")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
                cmd.Parameters.AddWithValue("@catid", IIf(_catid = "", DBNull.Value, _catid))
                cmd.Parameters.AddWithValue("@userid", IIf(_userid = "", DBNull.Value, _userid))
                cmd.Parameters.AddWithValue("@bpnumber", IIf(_bpnumber = "", DBNull.Value, _bpnumber))
                cmd.Parameters.AddWithValue("@modelcode", IIf(_modelcode = "", DBNull.Value, _modelcode))
                cmd.Parameters.AddWithValue("@modeldes", IIf(_modeldes = "", DBNull.Value, _modeldes))
                cmd.Parameters.AddWithValue("@qty", IIf(_qty = "", DBNull.Value, _qty))
                cmd.Parameters.AddWithValue("@aspect", IIf(_aspect = "", DBNull.Value, _aspect))
                cmd.Parameters.AddWithValue("@tyrewidth", IIf(_tyrewidth = "", DBNull.Value, _tyrewidth))
                cmd.Parameters.AddWithValue("@tyrerim", IIf(_tyrerim = "", DBNull.Value, _tyrerim))
                cmd.Parameters.AddWithValue("@comments", IIf(_comments = "", DBNull.Value, _comments))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                'If _actioncode = "11" Then
                '    objLogs.WriteResponse("spviewcardetails" & _actioncode & "," & _userid & "," & _bpnumber & "," & _modelcode & "," & _modeldes & "," & _qty & "," & _aspect & "," & _tyrewidth & "," & _tyrerim & "," & _comments & "," & _searchXML)
                'End If

            Catch ex As Exception
                objLogs.ReportError(ex, _cmdcomments)
                Return dt
            End Try
            Return dt

        End Function

        'mainly this fucntion Is used To show the count On header 
        'where WithEvents are showing count 
        Function getcardlist(Optional ByVal _actioncode As String = "",
                                Optional ByVal _catid As String = "",
                                Optional ByVal _userid As String = "",
                                Optional ByVal _bpnumber As String = "",
                                Optional ByVal _modelcode As String = "",
                                Optional ByVal _modeldes As String = "",
                                Optional ByVal _qty As String = "",
                                Optional ByVal _comments As String = "",
                                Optional ByVal _searchXML As String = "",
                                Optional ByVal _dbname As String = "",
                                Optional ByVal _server As String = "",
                                Optional ByVal _cmdcomments As String = "") As DataTable

            Dim dt As DataTable = Nothing
            Try

                Dim cmd = New SqlCommand("spviewcardetails")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
                cmd.Parameters.AddWithValue("@catid", IIf(_catid = "", DBNull.Value, _catid))
                cmd.Parameters.AddWithValue("@userid", IIf(_userid = "", DBNull.Value, _userid))
                cmd.Parameters.AddWithValue("@bpnumber", IIf(_bpnumber = "", DBNull.Value, _bpnumber))
                cmd.Parameters.AddWithValue("@modelcode", IIf(_modelcode = "", DBNull.Value, _modelcode))
                cmd.Parameters.AddWithValue("@modeldes", IIf(_modeldes = "", DBNull.Value, _modeldes))
                cmd.Parameters.AddWithValue("@qty", IIf(_qty = "", DBNull.Value, _qty))
                cmd.Parameters.AddWithValue("@comments", IIf(_comments = "", DBNull.Value, _comments))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                If _actioncode = "2" Then
                    objLogs.WriteResponse("spviewcardetails" & _actioncode & "," & _userid & "," & _bpnumber & "," & _modelcode & "," & _modeldes & "," & _qty & "," & _comments & "," & _searchXML)
                End If

            Catch ex As Exception
                objLogs.ReportError(ex, _cmdcomments)
                Return dt
            End Try
            Return dt

        End Function
    End Class

    Public Class clssaporderdetails
        Dim objLogs As New Utils.Logs
        Dim objdbcomd As New dbfunctionscommand
        Function orderdetails(Optional ByVal _actioncode As String = "",
                                Optional ByVal _bpnumber As String = "",
                                Optional ByVal _username As String = "",
                                Optional ByVal _requestnumber As String = "",
                                Optional ByVal _createdOn As String = "",
                                Optional ByVal _spart As String = "",
                                Optional ByVal _status As String = "",
                                Optional ByVal _countOfReqQty As String = "",
                                Optional ByVal _countOfConfQty As String = "",
                                Optional ByVal _soNumber As String = "",
                                Optional ByVal _soDate As String = "",
                                Optional ByVal _param1 As String = "",
                                Optional ByVal _param2 As String = "",
                                Optional ByVal _searchXML As String = "",
                                Optional ByVal _dbname As String = "",
                                Optional ByVal _server As String = "",
                                Optional ByVal _cmdcomments As String = "") As DataTable

            Dim dt As DataTable = Nothing
            Try
                Dim cmd = New SqlCommand("spsaporderdetails")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
                cmd.Parameters.AddWithValue("@bpnumber", IIf(_bpnumber = "", DBNull.Value, _bpnumber))
                cmd.Parameters.AddWithValue("@username", IIf(_username = "", DBNull.Value, _username))
                cmd.Parameters.AddWithValue("@requestnumber", IIf(_requestnumber = "", DBNull.Value, _requestnumber))
                cmd.Parameters.AddWithValue("@createdOn", IIf(_createdOn = "", DBNull.Value, _createdOn))
                cmd.Parameters.AddWithValue("@spart", IIf(_spart = "", DBNull.Value, _spart))
                cmd.Parameters.AddWithValue("@status", IIf(_status = "", DBNull.Value, _status))
                cmd.Parameters.AddWithValue("@countOfReqQty", IIf(_countOfReqQty = "", DBNull.Value, _countOfReqQty))
                cmd.Parameters.AddWithValue("@countOfConfQty", IIf(_countOfConfQty = "", DBNull.Value, _countOfConfQty))
                cmd.Parameters.AddWithValue("@soNumber", IIf(_soNumber = "", DBNull.Value, _soNumber))
                cmd.Parameters.AddWithValue("@soDate", IIf(_soDate = "", DBNull.Value, _soDate))
                cmd.Parameters.AddWithValue("@param1", IIf(_param1 = "", DBNull.Value, _param1))
                cmd.Parameters.AddWithValue("@param2", IIf(_param2 = "", DBNull.Value, _param2))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                'If _actioncode = "4" Then
                '    objLogs.WriteResponse("spviewcardetails" & _actioncode & "," & _userid & "," & _bpnumber & "," & _modelcode & "," & _modeldes & "," & _qty & "," & _aspect & "," & _tyrewidth & "," & _tyrerim & "," & _comments & "," & _searchXML)
                'End If

            Catch ex As Exception
                objLogs.ReportError(ex, _cmdcomments)
                Return dt
            End Try
            Return dt

        End Function
    End Class

    Public Class clsdealerinfo
        Dim objLogs As New Utils.Logs
        Dim objdbcomd As New dbfunctionscommand
        Function dealerinfo(Optional ByVal _actioncode As String = "",
                               Optional ByVal _bpnumber As String = "",
                               Optional ByVal _username As String = "",
                               Optional ByVal _emailId As String = "",
                               Optional ByVal _imagename As String = "",
                               Optional ByVal _comments As String = "",
                               Optional ByVal _searchXML As String = "",
                               Optional ByVal _dbname As String = "",
                               Optional ByVal _server As String = "",
                               Optional ByVal _cmdcomments As String = "") As DataTable

            Dim dt As DataTable = Nothing
            Try
                Dim cmd = New SqlCommand("spdealerinfo")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@actioncode", IIf(_actioncode = "", DBNull.Value, _actioncode))
                cmd.Parameters.AddWithValue("@bpnumber", IIf(_bpnumber = "", DBNull.Value, _bpnumber))
                cmd.Parameters.AddWithValue("@username", IIf(_username = "", DBNull.Value, _username))
                cmd.Parameters.AddWithValue("@emailId", IIf(_emailId = "", DBNull.Value, _emailId))
                cmd.Parameters.AddWithValue("@imagename", IIf(_imagename = "", DBNull.Value, _imagename))
                cmd.Parameters.AddWithValue("@comments", IIf(_comments = "", DBNull.Value, _comments))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                If _actioncode = "1" Then
                    objLogs.WriteResponse("spdealerinfo" & _actioncode & "," & _bpnumber & "," & _username & "," & _emailId & "," & _imagename & "," & _comments & "," & _searchXML)
                End If

            Catch ex As Exception
                objLogs.ReportError(ex, _cmdcomments)
                Return dt
            End Try
            Return dt

        End Function

    End Class

End Namespace
