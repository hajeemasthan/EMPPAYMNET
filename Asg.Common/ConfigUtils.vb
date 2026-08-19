Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Configuration

Public Class ConfigUtils

    Public Shared Function ApplicationName() As String
        Return ConfigurationManager.AppSettings("appName").ToString()
    End Function

    Public Shared Function ConnectionString() As String
        Return ConfigurationManager.ConnectionStrings("dbConnectionString").ToString()
    End Function

    Public Shared Function ConnectionOnlineMaketing() As String
        Return ConfigurationManager.ConnectionStrings("dbConnectionOnlineMaketing").ToString()
    End Function


    Public Shared Function ConnectionBms() As String
        Return ConfigurationManager.ConnectionStrings("dbConnectionbms").ToString()
    End Function



    Public Shared Function ConnectionToNews() As String
        Return ConfigurationManager.ConnectionStrings("dbConnectionforNews").ToString()
    End Function


    
End Class