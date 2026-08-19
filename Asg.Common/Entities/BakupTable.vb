Imports Asg.Common.Entities.StringActions
Namespace Entities
    Public Class BakupTable

        Dim objDB As New dbFunctions
        Dim objLogs As New Utils.Logs

        Dim strSelect As String = ""
        Dim strQry As String = ""
        Dim strNumricDatatype As String = ",int,bigint,numeric,float,"

        Public Sub TakeRowBackup(Optional ByVal ApplicationCode As String = "0" _
                                        , Optional ByVal Criteria As String = "" _
                                        , Optional ByVal TableName As String = "" _
                                        , Optional ByVal ColumnName As String = "" _
                                        , Optional ByVal RecordNumber As String = "" _
                                        , Optional ByVal ReferenceCode As String = "" _
                                        , Optional ByVal Source As String = "" _
                                        , Optional ByVal RemoteIP As String = "" _
                                        , Optional ByVal CreatedBy As String = "" _
                                        , Optional ByVal Param1 As String = "" _
                                        , Optional ByVal Param2 As String = "")

            Try

                Dim strRecordQry As String = ""
                Dim RecordString As String = ""
                Dim cnd As String = ""

                Criteria = ReplaceSingleQuotation(Criteria)
                Source = ReplaceSingleQuotation(Source)

                strSelect = "select column_name,lower(DATA_TYPE) AS date_type from information_schema.columns  where table_name = '" & TableName & "'"
                Dim dt As DataTable = objDB.getTable(strSelect)
                If dt.Rows.Count <> 0 Then
                    strRecordQry = " Select  top 1"
                    For i As Integer = 0 To dt.Rows.Count - 1
                        strRecordQry &= "'" & IIf(i = 0, "", "|") & "" & dt.Rows(i)("column_name") & "='+ Isnull(CAST(" & dt.Rows(i)("column_name") & " AS VARCHAR),'NULL')"
                        If i <> dt.Rows.Count - 1 Then
                            strRecordQry &= "+"
                        End If
                    Next
                    strRecordQry &= " from " & TableName
                    strRecordQry &= " Where " & ColumnName & "="
                    If IsNumericDataType(TableName, ColumnName) = True Then
                        strRecordQry &= RecordNumber
                    Else
                        strRecordQry &= "'" & RecordNumber & "'"
                    End If

                    'objLogs.WriteResponse(strRecordQry)

                    RecordString = objDB.getSingleRecord(strRecordQry)
                    RecordString = ReplaceSingleQuotation(RecordString)

                    strQry = "Insert into Refund(ApplicationCode,Criteria,TableName,ColumnName,RecordNumber,RecordString"
                    strQry &= ",ReferenceCode,Source,RemoteIP,CreatedBy,CreatedDate)"
                    strQry &= "Select " & ApplicationCode & ",N'" & Criteria & "',N'" & TableName & "','" & ColumnName & "',N'" & RecordNumber & "',N'" & RecordString & "'"
                    strQry &= ",N'" & ReferenceCode & "',N'" & Source & "','" & RemoteIP & "','" & CreatedBy & "',GetDate()"

                    objDB.processQuery(strQry)
                    'objLogs.WriteResponse(strQry)

                End If

            Catch ex As Exception
                objLogs.ReportError(ex, "Roecord Backup")
            End Try

        End Sub

        Public Function IsNumericDataType(ByVal tbl As String, ByVal Columnname As String) As Boolean
            Dim res As Boolean = False
            strSelect = " select lower(DATA_TYPE) AS date_type  from information_schema.columns  where table_name ='" & tbl & "' and COLUMN_NAME='" & Columnname & "'"
            Dim dtype As String = objDB.getSingleRecord(strSelect)
            If strNumricDatatype.Contains("," & dtype & ",") Then
                res = True
            End If
            Return res
        End Function

    End Class

End Namespace
