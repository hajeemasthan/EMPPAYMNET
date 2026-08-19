Public Class testdt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            getdate()
        End If
    End Sub

    Sub getdate()

        Dim yr = Year(Date.Today) + 1

        For i As Integer = 1 To 6
            Response.Write(i & "<br>")
            ' Response.End()
        Next



        Dim _dt As String = DateTime.Now.ToString("yyyyMMddHHmmss")

        Response.Write(_dt)
        Response.End()

        'Dim thisDate As Date = #2/12/1969#
        'Dim mm As String = Month(thisDate)
        'Dim _yr As String = Year(thisDate)
        'Dim dd As String = Day(thisDate)

        'Dim dt = New Date("2/12/1969")
        'Response.Write(dt.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'") & "-" & "hajee")

        'Response.Write(mm & "-" & yr & "-" & dd)
        'Response.End()
    End Sub

End Class