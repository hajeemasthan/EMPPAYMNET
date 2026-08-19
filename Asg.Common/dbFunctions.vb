Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Configuration.ConfigurationManager
Imports System.Data
Imports System.IO
Imports System.Net
Imports System.Xml
Imports Asg.Common.Utils
Imports Asg.Common.ConfigUtils
Imports System.Web
Imports System.Web.UI.WebControls


Public Class dbFunctions


    'Dim 'objLogs As New Utils.Logs

    Dim Conn1 As String = "1"

    '=====================================================================================================================
    'Data Base Details
    'Last Upadted : 
    '=====================================================================================================================

    Function getConnection(Optional ByVal ConStr As String = "") As SqlConnection

        Dim connetionString As String
        Dim cnn As SqlConnection
        connetionString = "" & ConStr & ""
        cnn = New SqlConnection(connetionString)
        Try
            cnn.Open()
        Catch ex As Exception
            'objLogs.ReportError(ex, ConStr)
        End Try
        Return cnn
    End Function

    Function Close_Connection() As Boolean
        Dim con As New SqlConnection
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
    End Function

    Function IsExist(ByVal str As String, Optional ByVal VarConIp As String = "1") As Boolean
        Try
            Dim ds As DataSet = getDS(str, VarConIp)
            If ds.Tables(0).Rows.Count = 0 Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            'objLogs.ReportError(ex, str)
        End Try

    End Function
    Function getDS(ByVal sql As String, Optional ByVal VarConIp As String = "1") As DataSet
        Dim ds As New DataSet
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim ad As New SqlDataAdapter(sql, con)
            con.Open()
            ad.Fill(ds)
            con.Close()
        Catch ex As Exception
            'objLogs.ReportError(ex, sql)
        End Try
        Return ds
    End Function

    Function getTable(ByVal sql As String, Optional ByVal VarConIp As String = "1") As DataTable
        Dim dt As New DataTable
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim ad As New SqlDataAdapter(sql, con)
            con.Open()

            ad.Fill(dt)
            con.Close()
        Catch ex As Exception
            'objLogs.ReportError(ex, sql)
        End Try
        Return dt
    End Function

    Function processQuery(ByVal sql As String, Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            con.Open()
            r = cmd.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            'objLogs.ReportError(ex, sql)
        End Try
        Return r
    End Function

    Function getSingleRecord(ByVal sql As String, Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try

            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            con.Open()
            r = cmd.ExecuteScalar()
            con.Close()

        Catch ex As Exception
            'objLogs.ReportError(ex, sql)
        End Try

        Return IIf(r Is Nothing, "", r)

    End Function

    Function Checktext(ByVal varpam As String) As String
        Try
            varpam = varpam.Replace("'", "''")
            varpam = varpam.Replace("--", " ")
            varpam = varpam.Replace("<", "&lt;")
            varpam = varpam.Replace(">", "&gt;")
            varpam = varpam.Replace("&", "&amp;")
            varpam = varpam.Replace("%", "&percnt;")
            varpam = varpam.Replace("%", "&excl;")
            varpam = varpam.Replace("@", "&commat;")
            varpam = varpam.Replace("/", "&sol;")
            varpam = varpam.Replace("\", "&bsol;")
            varpam = varpam.Replace("(", "&lpar;")
            varpam = varpam.Replace(")", "&rpar;")
            varpam = varpam.Replace("+", "&plus;")

        Catch ex As Exception
            '  ErrorReport(ex)
        End Try
        Return varpam
    End Function

    ' use this function to avoid sql injection

    Function ExecuteStoredProcDataSet(ByVal StoredProcName As String, ByVal paramColl As SqlParameter(), Optional ByVal VarConIp As String = "1") As DataSet

        Dim con As SqlConnection = getConnection(VarConIp)


        Using dbCommand As New SqlCommand(StoredProcName, con)
            dbCommand.CommandType = CommandType.StoredProcedure

            If paramColl IsNot Nothing Then
                For Each sp As SqlParameter In paramColl
                    dbCommand.Parameters.Add(sp)
                Next
            End If

            Dim da As New SqlDataAdapter(dbCommand)
            Dim ds As New DataSet()
            da.Fill(ds)

            Return ds
        End Using
    End Function

    Function ExecuteStoredprceduredatatbale(ByVal StoredProcName As String, ByVal paramColl As SqlParameter(), Optional ByVal Constr As String = "") As DataTable

        Dim spNameVal As String = ""

        Try

            Dim con As SqlConnection = getConnection(Constr)
            Using dbCommand As New SqlCommand(StoredProcName, con)
                dbCommand.CommandType = CommandType.StoredProcedure

                'If StoredProcName = "[KPMG].[spReadModelList]" Then
                '    If paramColl IsNot Nothing Then
                '        For Each sp As SqlParameter In paramColl
                '            spNameVal += sp.Value.ToString() + ","
                '        Next
                '    End If
                '    HttpContext.Current.Response.Write(StoredProcName & "-" & spNameVal)
                '    HttpContext.Current.Response.End()
                'End If

                If paramColl IsNot Nothing Then
                    For Each sp As SqlParameter In paramColl
                        dbCommand.Parameters.Add(sp)
                    Next
                End If

                Dim da As New SqlDataAdapter(dbCommand)
                Dim dt As New DataTable()
                da.Fill(dt)
                Return dt

            End Using

        Catch ex As Exception

            If paramColl IsNot Nothing Then
                For Each sp As SqlParameter In paramColl
                    spNameVal += "," + "'" + sp.Value.ToString() + "'"
                Next
            End If
            'objLogs.ReportError(ex, StoredProcName + spNameVal)
        End Try

        ' Return dt

    End Function

    Function ExecuteStoredprcedureProcessQuery(ByVal StoredProcName As String, ByVal paramColl As SqlParameter(), Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Dim spNameVal1 As String = ""
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(StoredProcName, con)
            cmd.CommandType = CommandType.StoredProcedure


            'If StoredProcName = "spRegistrationDML" Then
            '    If paramColl IsNot Nothing Then
            '        For Each sp As SqlParameter In paramColl
            '            spNameVal1 += sp.Value.ToString() + ","
            '        Next
            '    End If              
            'End If

            'HttpContext.Current.Response.Write(StoredProcName & "-" & spNameVal1)
            'HttpContext.Current.Response.End()


            If paramColl IsNot Nothing Then
                For Each sp As SqlParameter In paramColl
                    cmd.Parameters.Add(sp)
                Next
            End If
            con.Open()
            r = cmd.ExecuteNonQuery()
            con.Close()

        Catch ex As Exception
            Dim spNameVal As String = ""
            If paramColl IsNot Nothing Then
                For Each sp As SqlParameter In paramColl
                    spNameVal += sp.ParameterName + "," + sp.Value.ToString()
                Next
            End If
            'objLogs.ReportError(ex, StoredProcName + spNameVal)

        End Try
        Return r
    End Function

    Function ExecuteStoredprcedureGetSingleRecord(ByVal StoredProcName As String, ByVal paramColl As SqlParameter(), Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try

            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(StoredProcName, con)
            cmd.CommandType = CommandType.StoredProcedure

            If paramColl IsNot Nothing Then
                For Each sp As SqlParameter In paramColl
                    cmd.Parameters.Add(sp)
                Next
            End If

            con.Open()
            r = cmd.ExecuteScalar()
            con.Close()

        Catch ex As Exception
            'objLogs.ReportError(ex, StoredProcName)
        End Try

        Return IIf(r Is Nothing, "", r)

    End Function

    Function DeleteRecords(ByVal sql As String, Optional ByVal delcolumnName As String = "", Optional ByVal delcolumnvalue As Integer = Nothing, Optional ByVal EditedcolumnName As String = "", Optional ByVal Editedcolumnvalue As Integer = Nothing, Optional ByVal CompanyId As Integer = Nothing, Optional ByVal CompanyIdvalue As Integer = Nothing, Optional ByVal VarConIp As String = "1") As String

        Dim r As String = ""
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.Add(New SqlParameter("@" & delcolumnName & "", delcolumnvalue))
            cmd.Parameters.Add(New SqlParameter("@" & EditedcolumnName & "", Editedcolumnvalue))
            cmd.Parameters.Add(New SqlParameter("@" & CompanyId & "", CompanyIdvalue))
            con.Open()
            r = cmd.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            'objLogs.ReportError(ex, sql)
        End Try
        Return r

    End Function

    Function CreateSQLParameter(ByVal ParameterName As String, ByVal ParamterType As SqlDbType, ByVal Value As Object) As SqlParameter
        Return CreateSQLParameter(ParameterName, ParamterType, ParameterDirection.Input, Value)
    End Function

    Function CreateSQLParameterArray(ByVal spa As SqlParameter(), ByVal sp As SqlParameter) As SqlParameter()
        Array.Resize(spa, spa.Length + 1)
        spa(spa.Length - 1) = sp

        Return spa
    End Function

    Function CreateSQLParameter(ByVal ParameterName As String, ByVal ParamterType As SqlDbType, ByVal ParameterDirection As ParameterDirection, ByVal Value As Object) As SqlParameter
        Dim sq As New SqlParameter(ParameterName, ParamterType)
        sq.Direction = ParameterDirection

        Select Case ParamterType
            Case SqlDbType.[Decimal], SqlDbType.Money, SqlDbType.Float, SqlDbType.Real, SqlDbType.SmallMoney
                sq = SetValueDecimal(sq, Value)
                Exit Select
            Case SqlDbType.Int
                sq = SetValueInt(sq, Value)
                Exit Select
            Case SqlDbType.BigInt
                sq = SetValueBigInt(sq, Value)
                Exit Select
            Case SqlDbType.TinyInt
                sq = SetValueTinyInt(sq, Value)
                Exit Select
            Case SqlDbType.NVarChar, SqlDbType.NChar
                sq = SetValue(sq, Value)
                Exit Select
            Case SqlDbType.VarChar, SqlDbType.[Char]
                sq = SetValue(sq, Value)
                Exit Select
            Case SqlDbType.NText, SqlDbType.Text
                sq = SetValue(sq, Value)
                Exit Select
            Case SqlDbType.Xml
                sq = SetValue(sq, Value)
                Exit Select
            Case SqlDbType.Bit
                sq = SetValueBool(sq, Value)
                Exit Select
            Case SqlDbType.DateTime, SqlDbType.SmallDateTime
                sq = SetValueDateTime(sq, Value)
                Exit Select
            Case SqlDbType.SmallInt
                sq = SetValueSmallInt(sq, Value)
                Exit Select
            Case SqlDbType.UniqueIdentifier
                sq = SetValueGUID(sq, Value)
                Exit Select
        End Select
        Return sq
    End Function

    Function SetValueDecimal(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else

            sparam.Value = CType(value, String)
        End If

        Return sparam
    End Function

    Function SetValueBool(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else

            sparam.Value = CType(value, String)
        End If

        Return sparam
    End Function
    Function SetValueSmallInt(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = CType(value, String)
        End If

        Return sparam
    End Function
    Function SetValueTinyInt(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = Convert.ToByte(Convert.ToInt32(value))
        End If

        Return sparam
    End Function
    Function SetValueInt(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = CType(value, String)
        End If

        Return sparam
    End Function
    Function SetValueBigInt(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = CType(value, String)
        End If

        Return sparam
    End Function
    Function SetValueDateTime(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = DateTime.Parse(value.ToString())
        End If
        Return sparam
    End Function
    Function SetValueGUID(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = DirectCast(value, Guid)
        End If
        Return sparam
    End Function
    Function SetValue(ByVal sparam As SqlParameter, ByVal value As Object) As SqlParameter
        If value Is Nothing Then
            sparam.Value = DBNull.Value
        Else
            sparam.Value = value
        End If
        Return sparam
    End Function

    Function SaveImage(ByVal _file As FileUpload, Optional ByVal _path As String = "", Optional ByVal _Name As String = "") As String
        Dim _filename As String = ""
        Dim _Res As String = ""
        If _file.HasFile Then
            Dim _ImgName As String = _file.FileName.ToString()
            Dim _ext As String = Path.GetExtension(_ImgName)
            _filename = _ImgName.Substring(0, _ImgName.LastIndexOf("."))
            _filename = CreatedFileName(_filename, _Name)
            _Res = _filename & _ext
            _filename = HttpContext.Current.Server.MapPath(_path)
            Dim _filnalpath As String = _filename & _Res
            _file.SaveAs(_filnalpath)
        End If
        Return _Res
    End Function

    Function CreatedFileName(Optional ByVal _varFilename As String = "", Optional ByVal _vartype As String = "") As String
        Dim varfile As String = _varFilename
        Dim varfilecreateddate As String = ""
        varfilecreateddate = DateTime.Now().ToString("yyyyMMddHHmmss")
        varfilecreateddate = ""
        varfilecreateddate = DateTime.Now().ToString("yyyyMMddHHmmss")
        varfile = _vartype & "_" & varfilecreateddate
        Return varfile
    End Function

    Function ExecuteStoredprcedureDeleted(ByVal StoredProcName As String, ByVal paramColl As SqlParameter(), Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try

            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(StoredProcName, con)
            cmd.CommandType = CommandType.StoredProcedure

            If paramColl IsNot Nothing Then
                For Each sp As SqlParameter In paramColl
                    cmd.Parameters.Add(sp)
                Next
            End If

            con.Open()
            r = cmd.ExecuteScalar()
            con.Close()

        Catch ex As Exception
            'objLogs.ReportError(ex, StoredProcName)
        End Try

        Return IIf(r Is Nothing, "", r)

    End Function
End Class


