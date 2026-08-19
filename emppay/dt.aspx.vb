Public Class dt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            getdata()
        End If
    End Sub

    Sub getdata()
        Dim order_no As String = Request.QueryString("order_no")

        Dim _lang As String = Resources.top.aspx.CurrentLang.ToString()

        If _lang = "" Then
            _lang = "en"
        End If

        If order_no <> "" Then
            Response.Redirect("https://emppay.alsayergroup.com/" & _lang & "/order-details/" & order_no & "")
        End If
    End Sub

End Class