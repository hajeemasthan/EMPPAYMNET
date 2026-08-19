Imports System.Globalization
Imports System.Threading
Public Class clsgeneral

    Function GetLanguage() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("Lang")
        Return UCase(Res)
    End Function


    Function getempid() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("empid")
        Return Res
    End Function

    Function getcatid() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("catid")
        Return Res
    End Function

    Function getsaporderid() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("orderid")
        Return Res
    End Function

    Function getorderidsap() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("orderid")
        Return Res
    End Function

    Function Getusername() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("uname")
        Return Res
    End Function

    Function getvehiclecode() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("vc")
        Return Res
    End Function

    Function getvehiclereconfirmcode() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("vrcid")
        Return Res
    End Function

    Function getorderid() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("orderid")
        Return Res
    End Function

    Function getrequeststatus() As String
        Dim Res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("rsts")
        Return Res
    End Function

    Function getliveobjects() As String
        Dim _res As String = ""
        _res = ConfigurationManager.AppSettings("liveobject")
        Return _res
    End Function

    Function getliveserver() As String
        Dim _res As String = ""
        _res = ConfigurationManager.AppSettings("liveserver")
        Return _res
    End Function

    Function getliveobjects1() As String
        Dim _res As String = ""
        _res = "HayyakL"
        Return _res
    End Function

    Function getremoteip() As String
        Dim Res As String = ""
        Res = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR").ToString()
        Return Res
    End Function
    Function getbrowsetype() As String
        Dim Res As String = "browser"
        If HttpContext.Current.Request.Browser.IsMobileDevice = True Then
            Res = "mobile"
        End If
        Return Res
    End Function

    Function getguid() As String
        Dim _guid As String = ""
        Dim sguid As Guid = Guid.NewGuid()
        _guid = sguid.ToString()
        Return _guid
    End Function

    Function GetCurrentLanguage() As String
        Dim res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("Lang")
        If res = "" Then
            Dim _lang As String = HttpContext.Current.Session("lang")
            If _lang = "" Then
                res = ConfigurationManager.AppSettings("Lang")
            Else
                res = _lang
            End If
        ElseIf UCase(res) = "EN" Or UCase(res) = "AR" Then
            res = res
        Else
            res = ConfigurationManager.AppSettings("Lang")
        End If
        Return LCase(res)
    End Function
    Function GetLang() As String
        Dim url As String = HttpContext.Current.Request.Url.AbsolutePath
        Dim _Res As String = url.Substring(1, 2)
        If UCase(_Res) = "EN" Or UCase(_Res) = "AR" Then
            _Res = _Res
        Else
            _Res = GetPageLanguage()
        End If
        Return LCase(_Res)
    End Function
    Function GetPageLanguage() As String
        Dim res As String = HttpContext.Current.Request.RequestContext.RouteData.Values("Lang")
        If res = "" Then
            res = ConfigurationManager.AppSettings("Lang")
        ElseIf res = "EN" Or res = "AR" Then
            res = res
        Else
            res = ConfigurationManager.AppSettings("Lang")
        End If
        Return res
    End Function

    Function Checktext(ByVal varpam As String) As String
        Try
            varpam = varpam.Replace("'", "''")
            varpam = varpam.Replace("--", " ")
            varpam = varpam.Replace("<", "&lt;")
            varpam = varpam.Replace(">", "&gt;")
            varpam = varpam.Replace("&", "&amp;")
            varpam = varpam.Replace("%", "&percnt;")
            varpam = varpam.Replace("%", "&excl;")
            varpam = varpam.Replace("@", "&commat;")
            varpam = varpam.Replace("/", "&sol;")
            varpam = varpam.Replace("\", "&bsol;")
            varpam = varpam.Replace("(", "&lpar;")
            varpam = varpam.Replace(")", "&rpar;")
            varpam = varpam.Replace("+", "&plus;")

        Catch ex As Exception
            '  ErrorReport(ex)
        End Try
        Return varpam
    End Function
    Function Checktextwithsingle(ByVal varpam As String) As String
        Try
            varpam = varpam.Replace("'", "''")
        Catch ex As Exception
            '  ErrorReport(ex)
        End Try
        Return varpam
    End Function
    Function RepalceText(ByVal varpam As String) As String
        Try
            varpam = varpam.Replace("'", "''")
            'varpam = varpam.Replace("--", " ")

        Catch ex As Exception
            '  ErrorReport(ex)
        End Try
        Return varpam
    End Function
    Sub SetUpLangSettings(Optional ByVal _varlang As String = "")

        If HttpContext.Current.Session("lang") Is Nothing Then
            'Current.Session("lang") = getCurrentLang()
            HttpContext.Current.Session("lang") = GetCurrentLanguage()
        End If

        '  Dim lang As String = getCurrentLang()
        Dim lang As String = _varlang

        If UCase(lang) = "AR" Then
            Dim cl As New CultureInfo("AR-KW")
            cl.DateTimeFormat.Calendar = cl.OptionalCalendars(0)
            cl.DateTimeFormat.LongDatePattern = "MM/dd/yyyy"
            cl.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"
            cl.DateTimeFormat.LongTimePattern = "HH:mm:ss"
            cl.DateTimeFormat.ShortTimePattern = "HH:mm"
            Thread.CurrentThread.CurrentCulture = cl
            Thread.CurrentThread.CurrentUICulture = cl
        End If

        If UCase(lang) = "EN" Then
            Dim cl As New CultureInfo("en-US")
            cl.DateTimeFormat.Calendar = cl.OptionalCalendars(0)
            cl.DateTimeFormat.LongDatePattern = "MM/dd/yyyy"
            cl.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"
            cl.DateTimeFormat.LongTimePattern = "HH:mm:ss"
            cl.DateTimeFormat.ShortTimePattern = "HH:mm"
            Thread.CurrentThread.CurrentCulture = cl
            Thread.CurrentThread.CurrentUICulture = cl
        End If

    End Sub
    Function getbrowsearea() As String
        Dim _result As String = "0"
        If HttpContext.Current.Request.Browser.IsMobileDevice = True Then
            _result = "M"
        Else
            _result = "W"
        End If
        Return _result
    End Function

End Class
