Imports emppay.asgempstr
Imports emppay.asgempstr.clssapfunctiondetails
Imports Newtonsoft.Json

Public Class uclogin
    Inherits System.Web.UI.UserControl

    Dim objempdml As New ClsEmployeeDetails
    Dim objserverdetails As New ClsServerdetails
    Dim objgen As New clsgeneral
    Dim objsapfn As New clssapfunctiondetails
    Dim objSAPCall As New SAPConnect.Lib.SAPCall

    Dim _dbname As String = objserverdetails.getliveobjects()
    Dim _server As String = objserverdetails.getliveserver()

    Dim _actioncode As String
    Dim _comments As String = ""
    Dim _searchXML As String = ""
    Dim _cmdcomments As String = ""
    Dim _Str As String = ""
    Dim _empid As String = ""
    Dim _pwd As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            '  checkcredentials()
            btnlnksignin.Text = Resources.top.aspx.login.ToString()
            'txtuserid.Attributes.Add("placeholder", Resources.top.aspx.pleaseentername)
            'txtuserpwd.Attributes.Add("placeholder", Resources.top.aspx.Pleaseenteryourpassword)
            txtuserid.Attributes.Add("placeholder", Resources.top.aspx.username)
            txtuserpwd.Attributes.Add("placeholder", Resources.top.aspx.password)
            requsername.ErrorMessage = Resources.top.aspx.pleaseentername
            reqpwd.ErrorMessage = Resources.top.aspx.Pleaseenteryourpassword
        End If
    End Sub
    ' DATE: 2025/11/17
    ' REASON: this is used to authenticate the user- by using the employee id and Civilid.
    ' if that employee id and civil id match with the my SQL database records allowing them to dashboard.

    Sub checkcredentilas()
        _actioncode = "18"
        _empid = objgen.Checktextwithsingle(Trim(txtuserid.Value))
        _pwd = objgen.Checktextwithsingle(Trim(txtuserpwd.Value))

        _Str = ""
        _Str = "<root>"
        _Str &= " <stable "
        _Str &= " employeeid=""" & _empid & """"
        _Str &= " />"
        _Str &= "</root>"
        _searchXML = _Str
        _comments = objgen.Checktextwithsingle(Trim(txtuserpwd.Value))

        Dim dt As DataTable
        dt = Nothing
        dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
        If dt.Rows.Count > 0 Then
            Dim _lng As String = Resources.top.aspx.CurrentLang.ToString()

            If Trim(UCase(_lng)) = "EN" Then
                Session("uname") = dt.Rows(0)("name1")
            Else
                Session("uname") = dt.Rows(0)("name2")
            End If

            Dim _psts As String = dt.Rows(0)("pwdchange")
            Dim _civilid As String = dt.Rows(0)("civilid")
            Dim _employeeid As String = dt.Rows(0)("employeeid")
            Dim _cpwd As String = dt.Rows(0)("cpwd")

            Session("empid") = dt.Rows(0)("employeeid")
            Session("empid") = dt.Rows(0)("employeeid")

            If _psts = "0" Then
                ' im checking employee id and civil id employee
                If Trim(_employeeid) = Trim(_empid) And Trim(_civilid) = Trim(_comments) Then
                    Response.Redirect(Page.ResolveUrl("" & Resources.top.aspx.CurrentLang.ToString() & "/reset-password/" & _empid & ""))
                Else
                    divdanger.Visible = True
                End If

            ElseIf _psts = "1" Then
                If Trim(_employeeid) = Trim(_empid) And Trim(_cpwd) = Trim(_comments) Then
                        Response.Redirect(Page.ResolveUrl("" & Resources.top.aspx.CurrentLang.ToString() & "/dash-board"))
                    Else
                        divdanger.Visible = True
                    End If
                End If
            Else
                divdanger.Visible = True
        End If
    End Sub

    ' this function im using it for  old functionality
    ' based new requirement logic got changed

    Sub checkcredentilasold()
        _actioncode = "6"
        _empid = objgen.Checktextwithsingle(Trim(txtuserid.Value))
        _Str = ""
        _Str = "<root>"
        _Str &= " <stable "
        _Str &= " employeeid=""" & _empid & """"
        _Str &= " />"
        _Str &= "</root>"
        _searchXML = _Str
        _comments = objgen.Checktextwithsingle(Trim(txtuserpwd.Value))
        Dim dt As DataTable
        dt = Nothing
        dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
        If dt.Rows.Count > 0 Then
            Session("uname") = dt.Rows(0)("name2")
            Session("empid") = dt.Rows(0)("employeeid")

            'Response.Write(Session("empid"))
            'Response.End()

            Dim _psts As String = dt.Rows(0)("pwdchange")

            If Trim(_psts) = "0" Then
                Response.Redirect(Page.ResolveUrl("" & Resources.top.aspx.CurrentLang.ToString() & "/reset-password/" & _empid & ""))
            Else
                'getemployeepaymentlist()
                Response.Redirect(Page.ResolveUrl("" & Resources.top.aspx.CurrentLang.ToString() & "/dash-board"))
            End If
        Else
            divdanger.Visible = True
        End If
    End Sub

    Private Sub btnlnksignin_Click(sender As Object, e As EventArgs) Handles btnlnksignin.Click
        ' Response.Redirect(Page.ResolveUrl("" & Resources.top.aspx.CurrentLang.ToString() & "/dash-board"))
        checkcredentilas()
    End Sub

    Sub getemployeepaymentlist()
        Dim _empid As String = Session("empid")
        If _empid <> "" Then
            Dim apicalldt As New sapmethoddetails
            apicalldt = objsapfn.getmethoddetails(_empid)
            Dim inputInJsonFormat As String = ""
            Dim res As New SAPConnect.Lib.SAPCall.structResponse

            res = objSAPCall.funcGetData(apicalldt.projectname, apicalldt.methodname, apicalldt.inputForGetMethod, inputInJsonFormat, apicalldt.systeid)
            If res.rstatus = "1" Then
                Dim resData As empcreditdetails
                resData = JsonConvert.DeserializeObject(Of empcreditdetails)(res.data)

                'first im deleting the exsisting records in local databse.
                ' so whenver he/she logges in to the system- they get SAP fresh data
                _empid = objgen.Checktextwithsingle(txtuserid.Value)
                _actioncode = "13"
                _Str = ""
                _Str = "<root>"
                _Str &= " <stable "
                _Str &= " employeeid=""" & _empid & """"
                _Str &= " />"
                _Str &= "</root>"
                _searchXML = _Str
                objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
                'kk-------------------------------------------------------------------------------------

                Dim dt1 As New DataTable
                dt1.Columns.Add("PERNR")
                dt1.Columns.Add("PABRP")
                dt1.Columns.Add("PABRJ")
                dt1.Columns.Add("ABKRS")
                dt1.Columns.Add("BUKRS")
                dt1.Columns.Add("SPCODE")
                dt1.Columns.Add("STAT2")
                dt1.Columns.Add("PLANS")
                dt1.Columns.Add("WAERS")
                dt1.Columns.Add("BETRG")
                dt1.Columns.Add("LGART")
                dt1.Columns.Add("ENAME")
                dt1.Columns.Add("COMPNAME")
                dt1.Columns.Add("PAYAREA")
                dt1.Columns.Add("JOBTITLE")
                dt1.Columns.Add("date")

                If (resData.d.results.Length > 0) Then
                    For i As Integer = 0 To resData.d.results.Length - 1
                        dt1.Rows.Add()
                        dt1.Rows(dt1.Rows.Count - 1)("PERNR") = resData.d.results(i).PERNR
                        dt1.Rows(dt1.Rows.Count - 1)("PABRP") = resData.d.results(i).PABRP 'this month
                        dt1.Rows(dt1.Rows.Count - 1)("PABRJ") = resData.d.results(i).PABRJ 'this year
                        dt1.Rows(dt1.Rows.Count - 1)("ABKRS") = resData.d.results(i).ABKRS
                        dt1.Rows(dt1.Rows.Count - 1)("BUKRS") = resData.d.results(i).BUKRS
                        dt1.Rows(dt1.Rows.Count - 1)("SPCODE") = resData.d.results(i).SPCODE
                        dt1.Rows(dt1.Rows.Count - 1)("STAT2") = resData.d.results(i).STAT2
                        dt1.Rows(dt1.Rows.Count - 1)("PLANS") = resData.d.results(i).PLANS
                        dt1.Rows(dt1.Rows.Count - 1)("WAERS") = resData.d.results(i).WAERS
                        dt1.Rows(dt1.Rows.Count - 1)("BETRG") = resData.d.results(i).BETRG
                        dt1.Rows(dt1.Rows.Count - 1)("LGART") = resData.d.results(i).LGART
                        dt1.Rows(dt1.Rows.Count - 1)("ENAME") = resData.d.results(i).ENAME
                        dt1.Rows(dt1.Rows.Count - 1)("COMPNAME") = resData.d.results(i).COMPNAME
                        dt1.Rows(dt1.Rows.Count - 1)("PAYAREA") = resData.d.results(i).PAYAREA
                        dt1.Rows(dt1.Rows.Count - 1)("JOBTITLE") = resData.d.results(i).JOBTITLE
                        dt1.Rows(dt1.Rows.Count - 1)("date") = resData.d.results(i).PABRP & "/" & resData.d.results(i).PABRJ

                        'INSERTING NEW VALUES
                        _actioncode = "14"
                        _Str = ""
                        _Str = "<root>"
                        _Str &= " <stable "
                        _Str &= " employeeid=""" & resData.d.results(i).PERNR & """"
                        _Str &= " month=""" & resData.d.results(i).PABRP & """"
                        _Str &= " cyr=""" & resData.d.results(i).PABRJ & """"
                        _Str &= " abkrs=""" & resData.d.results(i).ABKRS & """"
                        _Str &= " bukrs=""" & resData.d.results(i).BUKRS & """"
                        _Str &= " spcode=""" & resData.d.results(i).SPCODE & """"
                        _Str &= " stat2=""" & resData.d.results(i).STAT2 & """"
                        _Str &= " plans=""" & resData.d.results(i).PLANS & """"
                        _Str &= " waers=""" & resData.d.results(i).WAERS & """"
                        _Str &= " betrg=""" & resData.d.results(i).BETRG & """"
                        _Str &= " lgart=""" & resData.d.results(i).LGART & """"
                        _Str &= " ename=""" & resData.d.results(i).ENAME & """"
                        _Str &= " payarea=""" & resData.d.results(i).PAYAREA & """"
                        _Str &= " />"
                        _Str &= "</root>"
                        _searchXML = _Str
                        _comments = resData.d.results(i).COMPNAME
                        objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
                    Next
                Else

                End If
            End If
        End If
    End Sub

End Class