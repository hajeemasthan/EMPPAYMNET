Public Class secure
    Inherits System.Web.UI.MasterPage

    Dim objgc As New clsgeneral

    Dim _uname As String = ""
    Dim _empid As String = ""
    Dim _imganame As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            getinitialvalues()
            If Session("uname") = "" Then
                Response.Redirect(Page.ResolveUrl("/" & Resources.top.aspx.CurrentLang & "/login"))
            End If
        End If
    End Sub
    Sub getinitialvalues()
        _uname = Session("uname")
        _empid = Session("empid")
        _imganame = Session("img")
        hdnbpid.Value = _empid
        hdnuid.Value = _uname

        lblname.Text = _uname
        lblempid.Text = _empid

        'imgtag2.Src = "/images/" & _imganame
        'imgtag3.Src = "/images/" & _imganame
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
                Dim lang As String = ConfigurationManager.AppSettings("Lang")
                If lang = "AR" Then
                    'cssbar.Attributes.Add("Href", "/css/bootstrap-rtl.css")
                    'cssar.Attributes.Add("Href", "/style-rtl.css")
                End If
                objgc.SetUpLangSettings(lang)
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
            formatelink()
        End If

    End Sub

    Sub formatelink()
        Dim lang As String = objgc.GetLang()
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
            lbllang.Text = "ENGLISH"
        ElseIf LCase(lang) = "en" Then
            _setlang = "ar"
            If url.Contains("/EN/") = True Then
                _link = url.Replace("/EN/", "/ar/")
            ElseIf url.Contains("/en/") = True Then
                _link = url.Replace("/en/", "/ar/")
            ElseIf url.Contains("/EN") = True Then
                _link = url.Replace("/en", "/ar")
            ElseIf url.Contains("/en") = True Then
                _link = url.Replace("/ar", "/ar")
            End If
            lbllang.Text = "العربية"
        End If

        'Response.Write(lang)
        'Response.End()

        HrefLang.HRef = Page.ResolveUrl(_link)
    End Sub

    Function readname(ByVal _id As String) As Boolean
        Dim res As String = ""
        Return res = True
    End Function

End Class