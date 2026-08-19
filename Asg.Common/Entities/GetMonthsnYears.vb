Imports System.Web.UI.WebControls
Imports System.Web.UI.Page
Imports System.IO
Imports System.Text

Namespace Entities
    Public Class GetMonthsnYears

        Dim objLogs As New Utils.Logs

        Sub FillddlMonths(ByVal ddl As DropDownList, Optional ByVal addEmpty As Boolean = True, Optional ByVal defaultValue As String = "")
            'month
            ddl.Items.Clear()

            If addEmpty = True Then
                ddl.Items.Add("-")
                ddl.Items(ddl.Items.Count - 1).Value = ""
            End If

            For f As Integer = 1 To 12
                ddl.Items.Add(Left(MonthName(f).ToString(), 3))
                'ddl.Items.Add(f)
                ddl.Items(ddl.Items.Count - 1).Value = f
            Next

            If defaultValue <> "" Then
                ddl.SelectedValue = Val(defaultValue)
            End If

        End Sub

        Sub FillddlDays(ByVal ddl As DropDownList, Optional ByVal addEmpty As Boolean = True, Optional ByVal defaultValue As String = "")
            'month
            ddl.Items.Clear()

            If addEmpty = True Then
                ddl.Items.Add("-")
                ddl.Items(ddl.Items.Count - 1).Value = ""
            End If

            For f As Integer = 1 To 31
                ddl.Items.Add(f)
                ddl.Items(ddl.Items.Count - 1).Value = f
            Next

            If defaultValue <> "" Then
                ddl.SelectedValue = Val(defaultValue)
            End If

        End Sub

        Sub FillddlYear(ByVal ddl As DropDownList, Optional ByVal yrStartfrom As String = "", Optional ByVal defaultValue As String = "")
            'month
            ddl.Items.Clear()
            If yrStartfrom = "" Then yrStartfrom = 1950

            For f As Integer = Now.Year To Val(yrStartfrom) Step -1
                ddl.Items.Add(f)
                ddl.Items(ddl.Items.Count - 1).Value = f
            Next
            If defaultValue = "" Then defaultValue = Now.Year
            If defaultValue <> "" Then
                ddl.SelectedValue = Val(defaultValue)
            End If

        End Sub


    End Class
End Namespace

