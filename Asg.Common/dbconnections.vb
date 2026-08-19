Public Class dbconnections
    Dim objLogs As New Utils.Logs
    Function getconnectionstring(Optional ByVal _dbname As String = "0", Optional ByVal _serversts As String = "0") As String
        Dim _connectionstring As String = ""
        Dim _ip As String = "0"
        Dim _username As String = ""
        Dim _pwd As String = ""
        Try
            If Trim(_dbname) <> "0" And Trim(_serversts) <> "0" Then
                If _serversts = "1" Then
                    _ip = "172.16.30.59"
                    _username = "ashconn"
                    _pwd = "w@Cm$Udj_mm@x#lPZ"
                ElseIf _serversts = "2" Then
                    _ip = "172.16.12.121"
                    _username = "mkt"
                    _pwd = "marketing2016"
                ElseIf _serversts = "3" Then
                    _ip = "172.16.30.24"
                ElseIf _serversts = "4" Then
                    _ip = "172.30.18.77"
                    _username = "dealers"
                    _pwd = "Dealers@2021$"
                ElseIf _serversts = "5" Then
                    _ip = "172.30.18.77"
                    _username = "dealers"
                    _pwd = "Dealers@2021$"
                ElseIf _serversts = "6" Then
                    _ip = "(local)"
                    _username = "sa"
                    _pwd = "Asg@1312004"
                ElseIf _serversts = "7" Then
                    _ip = "172.30.18.77"
                    _username = "knetconn"
                    _pwd = "Ash@2020#l1"
                End If
                _connectionstring = "Data Source=" & _ip & ";Initial Catalog=" & _dbname & ";Persist Security Info=false;User ID=" & _username & ";Password=" & _pwd & ""
            Else
                objLogs.WriteResponse(_connectionstring & "-" & "asg.common-dbconnections-connectionstring")
            End If
        Catch ex As Exception
            objLogs.ReportError(ex, _connectionstring)
        End Try
        Return _connectionstring
    End Function
End Class
