Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Web
Imports System.Diagnostics
Imports System.Configuration
Imports System.IO
Imports System.Web.HttpContext

Public Class logs

    Sub reportError(ByVal ex As Exception, _
                    Optional ByVal query As String = "")
        ' Try

        Dim fs As FileStream
        fs = New FileStream(Current.Server.MapPath("~\Logs\") & "err_" & Date.Today.ToString("yyyyMMdd") & ".txt", FileMode.Append)
        Dim sw As New StreamWriter(fs)
        sw.Write("*************** " & _
                        DateTime.Now.ToString("dddd, dd MMMM yyyy, hh:mm:ss tt") & _
                     " ***************" & vbCr & vbLf & _
                     "MESSAGE: " & ex.Message.ToString() & vbCr & vbLf & _
                     "SOURCE: " & ex.Source.ToString() & vbCr & vbLf & _
                     "StackTrace: " & ex.StackTrace.ToString() & vbCr & vbLf & _
                     "FORM: " & Current.Request.Form.ToString() & vbCr & vbLf & _
                     "QUERYSTRING: " & Current.Request.QueryString.ToString() & vbCr & vbLf & _
                     "SQL QUERY: " & query & vbCr & vbLf & _
                     "TARGETSITE: " & ex.TargetSite.ToString() & vbCr & vbLf & _
                     "REMOTE IP: " & Current.Request.ServerVariables("REMOTE_ADDR") & vbCr & vbLf & _
                     "*********************************************" & vbCr & vbLf & vbCr & vbLf)
        '  "STACKTRACE: " + ex.StackTrace.ToString() & vbCr & vbLf & _
        sw.Close()
        fs.Close()


        'Catch exx As Exception

        'End Try

        'SendMsg(96597225729, varmsg, "90031", 1, 0, "ERROR")
    End Sub


    Sub reportErrorInAPI(ByVal ex As Exception, _
                    Optional ByVal query As String = "")
        ' Try

        Dim fs As FileStream
        fs = New FileStream(Current.Server.MapPath("~\Logs\") & "err_" & Date.Today.ToString("yyyyMMdd") & ".txt", FileMode.Append)
        Dim sw As New StreamWriter(fs)
        sw.Write("*************** " & _
                        DateTime.Now.ToString("dddd, dd MMMM yyyy, hh:mm:ss tt") & _
                     " ***************" & vbCr & vbLf & _
                     "MESSAGE: " & ex.Message.ToString() & vbCr & vbLf & _
                     "SOURCE: " & ex.Source.ToString() & vbCr & vbLf & _
                     "StackTrace: " & ex.StackTrace.ToString() & vbCr & vbLf & _
                     "FORM: " & Current.Request.Form.ToString() & vbCr & vbLf & _
                     "QUERYSTRING: " & Current.Request.QueryString.ToString() & vbCr & vbLf & _
                     "SQL QUERY: " & query & vbCr & vbLf & _
                     "TARGETSITE: " & ex.TargetSite.ToString() & vbCr & vbLf & _
                     "REMOTE IP: " & Current.Request.ServerVariables("REMOTE_ADDR") & vbCr & vbLf & _
                     "*********************************************" & vbCr & vbLf & vbCr & vbLf)
        '  "STACKTRACE: " + ex.StackTrace.ToString() & vbCr & vbLf & _
        sw.Close()
        fs.Close()


        'Catch exx As Exception

        'End Try

        'SendMsg(96597225729, varmsg, "90031", 1, 0, "ERROR")
    End Sub

    Sub writetext(ByVal Str As String)
        Try

            Dim fs As FileStream
            fs = New FileStream(Current.Server.MapPath("~\Logs\") & "Write_" & Date.Today.ToString("yyyyMMdd") & ".txt", FileMode.Append)
            Dim sw As New StreamWriter(fs)
            sw.Write("*************** " & _
                        DateTime.Now.ToString("dddd, dd MMMM yyyy, hh:mm:ss tt") & _
                     " ***************" & vbCr & vbLf & _
                     Str & vbCr & vbLf)
            '  "STACKTRACE: " + ex.StackTrace.ToString() & vbCr & vbLf & _
            sw.Close()
            fs.Close()


        Catch exx As Exception

        End Try


    End Sub

    

End Class


