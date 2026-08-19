Public Class test
    Inherits System.Web.UI.Page

    Dim objgen As New clsgeneral
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            getorderid()
        End If
    End Sub

    Sub getorderid()
        Dim _orderid As String = objgen.getsaporderid()
        Dim _lang As String = Resources.top.aspx.CurrentLang.ToString()

        If _lang = "" Then
            _lang = "en"
        End If

        'Response.Write(_orderid)
        'Response.End()
        If _orderid <> "" Then
            Response.Redirect("/" & _lang & "/order-details-ottu?order_no=" & _orderid & "")
        End If
    End Sub

End Class