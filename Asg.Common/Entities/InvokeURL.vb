Imports System.Net
Imports System.IO
Imports System.Web.HttpContext

Namespace Entities
    Public Class InvokeURL
        Function InvokeWebRequest(ByVal baseurl As String, Optional ByRef strResult As String = "") As Boolean
            strResult = ""
            Try
                Dim client As WebClient = New WebClient
                client.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSI 6.0; Winows NT 5.2; .NET CLR 1.0.3705;)")
                Dim data As Stream = client.OpenRead(baseurl)
                Dim reader As StreamReader = New StreamReader(data)
                Dim s As String = reader.ReadToEnd()
                strResult = s
                data.Close()
                reader.Close()
                Return True
            Catch ex As Exception
                Return False
            End Try

        End Function

    End Class

End Namespace
