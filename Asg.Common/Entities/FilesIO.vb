Imports System.Web.UI.WebControls
Imports System.Web.UI.Page
Imports System.IO
Imports System.Text

Namespace Entities
    Public Class FilesIO

        Dim objLogs As New Utils.Logs

        Function createFolder(ByVal targetFilePath As String) As Boolean
            Dim res As Boolean = False
            Try
                If Directory.Exists(targetFilePath) = False Then
                    Directory.CreateDirectory(targetFilePath)
                    If Directory.Exists(targetFilePath) Then
                        res = True
                    End If
                Else
                    res = True
                End If
                
            Catch ex As Exception
                res = False
                objLogs.ReportError(ex, "Create Directory")
            End Try
            Return res
        End Function

        
    End Class
End Namespace

