Imports System.Web.UI.WebControls
Imports System.Web.UI.Page
Imports System.IO
Imports System.Text

Namespace Entities
    Public Class ConvertFormats

        Dim objLogs As New Utils.Logs

        Function AnsitoUtf8(ByVal sourcefilePath As String, ByVal targetFilePath As String) As Boolean
            Dim res As Boolean = False
            Try
                Dim ansiBytes As Byte() = File.ReadAllBytes(sourcefilePath)
                Dim utf8String = Encoding.[Default].GetString(ansiBytes)
                File.WriteAllText(targetFilePath, utf8String)
                res = True
            Catch ex As Exception
                res = False
                objLogs.ReportError(ex, "Convert:ANSI2UTF8")
            End Try
            Return res

        End Function

        Function Utf8toAnsi(ByVal sourcefilePath As String, ByVal targetFilePath As String) As Boolean
            Dim res As Boolean = False
            Try
                Dim bytes As Byte() = File.ReadAllBytes(sourcefilePath)
                Dim inputEnc As System.Text.Encoding = System.Text.Encoding.UTF8
                Dim outputEnc As System.Text.Encoding = System.Text.Encoding.[Default]
                Dim decoded As Byte() = System.Text.Encoding.Convert(inputEnc, outputEnc, bytes, 0, bytes.Length)
                Dim fw As System.IO.FileStream = System.IO.File.OpenWrite(targetFilePath)
                fw.Write(decoded, 0, decoded.Length)
                fw.Close()
                res = True
            Catch ex As Exception
                res = False
                objLogs.ReportError(ex, "Convert:UTF8toANSI")
            End Try
            Return res
        End Function


    End Class
End Namespace

