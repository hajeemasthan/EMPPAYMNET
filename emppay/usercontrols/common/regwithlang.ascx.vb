Public Class regwithlang
    Inherits System.Web.UI.UserControl

    Dim objgen As New clsgeneral
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            formatelink()
        End If
    End Sub

    Sub formatelink()
        Dim lang As String = objgen.GetLang()
        Dim _link As String = ""
        Dim _setlang As String = ""
        Dim url As String = Request.Url.AbsolutePath
        Dim _Res As String = url.Substring(1, 2)
        If LCase(lang) = "ar" Then
            _setlang = "en"
            If url.Contains("/ar/") = True Then
                _link = url.Replace("/ar/", "/en/")
            ElseIf url.Contains("/AR/") = True Then
                _link = url.Replace("/AR/", "/en/")
            ElseIf url.Contains("/AR") = True Then
                _link = url.Replace("/AR", "/en")
            ElseIf url.Contains("/ar") = True Then
                _link = url.Replace("/ar", "/en")
            End If
            ' lblLang.Text = "ENGLISH"
        ElseIf LCase(lang) = "en" Then
            _setlang = "ar"
            If url.Contains("/EN/") = True Then
                _link = url.Replace("/EN/", "/ar/")
            ElseIf url.Contains("/en/") = True Then
                _link = url.Replace("/en/", "/ar/")
            ElseIf url.Contains("/EN") = True Then
                _link = url.Replace("/en", "/ar")
            ElseIf url.Contains("/en") = True Then
                _link = url.Replace("/en", "/ar")
            End If
            '   lblLang.Text = "العربية"
        End If

        'Response.Write(lang)
        'Response.End()

        HrefLang.HRef = Page.ResolveUrl(_link)
    End Sub

End Class