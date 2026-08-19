Public Class site
    Inherits System.Web.UI.MasterPage

    Dim objgc As New clsgeneral
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        '   FillMetaDetails()
        '  Session.Timeout = 900
        Dim SetLan As String = ""
        Dim res As String = ConfigurationManager.AppSettings("Lang")
        If Not Session("lang") Is Nothing Then
            res = Session("lang")
        End If
        Dim pagename As String = Page.ToString().Substring(4, Page.ToString().Substring(4).Length - 5) + ".aspx"

        If pagename = "default.aspx" Or Trim(pagename) = "\" Or Trim(pagename) = "/" Or Trim(pagename) = "/default.aspx" Then

            Dim url As String = Request.Url.AbsolutePath
            Dim _Res As String = url.Substring(1, 2)
            If UCase(_Res) = "AR" Then
                css1.Attributes.Add("Href", "/assets/plugins/global/plugins.bundle.rtl.css")
                css2.Attributes.Add("Href", "/assets/css/style.bundle.rtl.css")
                objgc.SetUpLangSettings(_Res)
            ElseIf UCase(_Res) = "EN" Then
                css1.Attributes.Add("Href", "/assets/plugins/global/plugins.bundle.css")
                css2.Attributes.Add("Href", "/assets/css/style.bundle.css")
                objgc.SetUpLangSettings(_Res)
            Else

                'Response.Write("hajee")
                'Response.End()
                Dim lang As String = ConfigurationManager.AppSettings("Lang")
                'If UCase(_Res) = "AR" Then
                '    css1.Attributes.Add("Href", "/assets/plugins/global/plugins.bundle.rtl.css")
                '    css2.Attributes.Add("Href", "/assets/css/style.bundle.rtl.css")
                'ElseIf UCase(_Res) = "EN" Then
                '    css1.Attributes.Add("Href", "/assets/plugins/global/plugins.bundle.css")
                '    css2.Attributes.Add("Href", "/assets/css/style.bundle.css")
                'End If
                Response.Redirect(Page.ResolveUrl("/" & lang & "/login"))
                ' objgc.SetUpLangSettings(lang)
            End If

        Else
            Dim url As String = Request.Url.AbsolutePath
            Dim _Res As String = url.Substring(1, 2)
            If UCase(_Res) = "AR" Then
                css1.Attributes.Add("Href", "/assets/plugins/global/plugins.bundle.rtl.css")
                css2.Attributes.Add("Href", "/assets/css/style.bundle.rtl.css")
            Else
                css1.Attributes.Add("Href", "/assets/plugins/global/plugins.bundle.css")
                css2.Attributes.Add("Href", "/assets/css/style.bundle.css")
            End If
            objgc.SetUpLangSettings(_Res)
        End If

    End Sub

End Class