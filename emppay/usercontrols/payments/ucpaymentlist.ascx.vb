Imports emppay.asgempstr.clssapfunctiondetails
Imports emppay.asgempstr
Imports Newtonsoft.Json

Public Class ucpaymentlist
    Inherits System.Web.UI.UserControl

    Dim objempdml As New ClsEmployeeDetails
    Dim objsapfn As New clssapfunctiondetails
    Dim objSAPCall As New SAPConnect.Lib.SAPCall
    Dim objserverdetails As New ClsServerdetails
    Dim objgen As New clsgeneral

    Dim _actioncode As String
    Dim _comments As String = ""
    Dim _searchXML As String = ""
    Dim _cmdcomments As String = ""
    Dim _Str As String = ""
    Dim _empid As String = ""
    Dim _browsearea As String = ""
    Dim _intitatestage As String = ""
    Dim _intiatestagetxt As String = ""

    Dim _dbname As String = objserverdetails.getliveobjects()
    Dim _server As String = objserverdetails.getliveserver()

    'Dim disclosure_url As String = "https://apipay.alsayerholding.com/api/v1/read-knet-response-payroll-qty"
    'Dim redirect_url As String = "https://apipay.alsayerholding.com/test.aspx"

    Dim disclosure_url As String = "https://apipay.alsayergroup.com/api/v1/read-knet-response-payroll-qty"

    Dim redirect_url As String = "https://apipay.alsayerholding.com/test.aspx"

    'Dim redirect_url1 As String = "https://emppay.alsayerholding.com/en/order-details/"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            getemployeepaymentlist()
            ' getemployeeduedetails()
        End If
    End Sub

    Sub getemployeeduedetails()
        _empid = Session("empid")
        If _empid <> "" Then
            _actioncode = "15"
            _Str = ""
            _Str = "<root>"
            _Str &= " <stable "
            _Str &= " employeeid=""" & _empid & """"
            _Str &= " />"
            _Str &= "</root>"
            _searchXML = _Str

            Dim dt As DataTable
            dt = Nothing
            dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
            If dt.Rows.Count > 0 Then
                rptemppaymentlist.DataSource = dt
                rptemppaymentlist.DataBind()
            End If

        End If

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
                dt1.Columns.Add("ENAME") 'EMPLOYEE NAME 
                dt1.Columns.Add("COMPNAME")
                dt1.Columns.Add("PAYAREA")
                dt1.Columns.Add("JOBTITLE")
                dt1.Columns.Add("date")
                dt1.Columns.Add("PAYDT")
                dt1.Columns.Add("ENAME_AR")
                dt1.Columns.Add("AMT_WORD_EN")
                dt1.Columns.Add("AMT_WORD_AR")

                If (resData.d.results.Length > 0) Then
                    For i As Integer = 0 To resData.d.results.Length - 1
                        dt1.Rows.Add()
                        dt1.Rows(dt1.Rows.Count - 1)("PERNR") = resData.d.results(i).PERNR
                        dt1.Rows(dt1.Rows.Count - 1)("PABRP") = resData.d.results(i).PABRP 'this month
                        dt1.Rows(dt1.Rows.Count - 1)("PABRJ") = resData.d.results(i).PABRJ 'this year
                        dt1.Rows(dt1.Rows.Count - 1)("ABKRS") = resData.d.results(i).BUKRS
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
                        dt1.Rows(dt1.Rows.Count - 1)("PAYDT") = resData.d.results(i).PAYDT
                        dt1.Rows(dt1.Rows.Count - 1)("ENAME_AR") = resData.d.results(i).ENAME_AR
                        dt1.Rows(dt1.Rows.Count - 1)("AMT_WORD_EN") = resData.d.results(i).AMT_WORD_EN
                        dt1.Rows(dt1.Rows.Count - 1)("AMT_WORD_AR") = resData.d.results(i).AMT_WORD_AR

                        Dim _clang As String = Resources.top.aspx.CurrentLang.ToString()
                        If Trim(UCase(_clang)) = "AR" Then
                            dt1.Rows(dt1.Rows.Count - 1)("ENAME") = resData.d.results(i).ENAME_AR
                            dt1.Rows(dt1.Rows.Count - 1)("AMT_WORD_EN") = resData.d.results(i).AMT_WORD_AR
                        End If

                        dt1.Rows(dt1.Rows.Count - 1)("date") = resData.d.results(i).PABRP & "/" & resData.d.results(i).PABRJ
                    Next

                    ' Response.Write (resData.d.results(i).PERNR)

                    If dt1.Rows.Count > 0 Then
                        rptemppaymentlist.DataSource = dt1
                        rptemppaymentlist.DataBind()
                    End If
                Else

                End If
            End If
        End If
    End Sub

    Private Sub rptemppaymentlist_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rptemppaymentlist.ItemCommand
        If e.Item.ItemType = ListItemType.AlternatingItem Or e.Item.ItemType = ListItemType.Item Then
            Dim hdnempid As HiddenField = CType(e.Item.FindControl("hdnempid"), HiddenField)
            Dim hdnsapdate As HiddenField = CType(e.Item.FindControl("hdnsapdate"), HiddenField)
            Dim hdnplan As HiddenField = CType(e.Item.FindControl("hdnplan"), HiddenField)
            Dim hdnamount As HiddenField = CType(e.Item.FindControl("hdnamount"), HiddenField)
            Dim hdnyr As HiddenField = CType(e.Item.FindControl("hdnyr"), HiddenField)
            Dim hdnmonth As HiddenField = CType(e.Item.FindControl("hdnmonth"), HiddenField)
            Dim hdngateway As HiddenField = CType(e.Item.FindControl("hdngateway"), HiddenField)
            Dim _gatewatid As String = ""
            If UCase(e.CommandName) = "PAY" Then
                Dim apicalldt As New sapmethoddetails
                apicalldt = objsapfn.getuuid(hdnempid.Value, hdnmonth.Value, hdnyr.Value)
                Dim inputInJsonFormat As String = ""
                Dim res As New SAPConnect.Lib.SAPCall.structResponse

                res = objSAPCall.funcGetData(apicalldt.projectname, apicalldt.methodname, apicalldt.inputForGetMethod, inputInJsonFormat, apicalldt.systeid)

                If res.rstatus = "1" Then

                    Dim resData As empuuiddetails
                    resData = JsonConvert.DeserializeObject(Of empuuiddetails)(res.data)

                    'Response.Write(resData.d.PERNR)
                    'Response.End()

                    Dim dt1 As New DataTable
                    dt1.Columns.Add("PERNR")
                    dt1.Columns.Add("UUID")
                    dt1.Rows.Add()
                    dt1.Rows(dt1.Rows.Count - 1)("PERNR") = resData.d.PERNR
                    dt1.Rows(dt1.Rows.Count - 1)("UUID") = resData.d.UUID 'this is unique is generated by SAP

                    If dt1.Rows.Count > 0 Then

                        _browsearea = objgen.getbrowsearea()
                        _comments = objgen.getremoteip()

                        _actioncode = "8"
                        _intitatestage = "1" 'inticate that he/she clicked on paynow button
                        _intiatestagetxt = "clicked on paynow button"

                        _Str = ""
                        _Str = "<root>"
                        _Str &= " <stable "
                        _Str &= " employeeid=""" & hdnempid.Value & """"
                        _Str &= " uuid=""" & resData.d.UUID & """"
                        _Str &= " sapdate=""" & hdnsapdate.Value & """"
                        _Str &= " amount=""" & hdnamount.Value & """"
                        _Str &= " plans=""" & hdnplan.Value & """"
                        _Str &= " systemid=""" & _browsearea & """"
                        _Str &= " intitatestage=""" & _intitatestage & """"
                        _Str &= " intiatestagetxt=""" & _intiatestagetxt & """"
                        _Str &= " />"
                        _Str &= "</root>"
                        _searchXML = _Str

                        ' this one using to save the logs in "EMPLOYEELOGS" table 
                        objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)

                        If hdngateway.Value = "" Then
                            _gatewatid = "3001"
                        Else
                            _gatewatid = hdngateway.Value
                        End If

                        inititeknetpage(hdnamount.Value, resData.d.UUID, hdnempid.Value, hdnsapdate.Value, hdnplan.Value, _gatewatid)

                    Else
                        divdanger.Visible = True
                        ltldmsge.Text = Resources.top.aspx.somethingwentwrongwhilegeneratingUUIDPleasecheckwithIT
                    End If
                End If
            End If
        End If
    End Sub

    Sub inititeknetpage(Optional ByVal _ammount As String = "",
                        Optional ByVal _ordernumber As String = "",
                        Optional ByVal _empid As String = "",
                        Optional ByVal _spadate As String = "",
                        Optional ByVal _sapplan As String = "",
                        Optional ByVal _getway_companycode As String = "")

        Dim s As New OttuPayLib.entities.ottuPay.payment_initiate
        '------------------------------------------------------------------

        ' here im getting payment gate caode
        Dim dt As DataTable

        _Str = ""
        _Str = "<root>"
        _Str &= " <stable "
        _Str &= " bukrs=""" & _getway_companycode & """"
        _Str &= " />"
        _Str &= "</root>"
        _searchXML = _Str

        ' actioncode "17"  'is quality

        Dim _employeeid As String = Session("empid")

        If _employeeid = "" Then
            _employeeid = "1312004"
        End If

        Dim actioncode As String = "19"  ''id prodcution

        'Dim actioncode As String = "17"

        dt = objempdml.Employeedetails(actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)

        If dt.Rows.Count > 0 Then
            s.amount = Val(_ammount)
            s.currency_code = "KWD"
            s.order_no = _ordernumber
            s.gateway_code = dt.Rows(0)("gatewayname")
            's.disclosure_url = disclosure_url
            's.redirect_url = redirect_url
            s.disclosure_url = dt.Rows(0)("disclosure_url")
            s.redirect_url = dt.Rows(0)("redirect_url")
            s.vendor_name = "ALSAYER"
            s.customer_first_name = "TESTEXTRA" & _ordernumber
            s.customer_email = "" & _employeeid & "@alsayergroup.com"
            s.customer_phone = "9657379596"
            s.page_url = dt.Rows(0)("triggerurl")
            s.basic.empoyeeid = _empid

            's.basic. = ""
            '------------------------------------------------------------------

            Dim obj As New OttuPayLib.entities.ottuPay
            Dim r As OttuPayLib.entities.ottuPay.payment_initiate_output = obj.InitiatePayment(s)

            If r.url <> "" Then

                _browsearea = objgen.getbrowsearea()
                _comments = objgen.getremoteip()

                _actioncode = "8"
                _intitatestage = "2"
                _intiatestagetxt = "Routed to K-net page"
                _Str = ""
                _Str = "<root>"
                _Str &= " <stable "
                _Str &= " employeeid=""" & _empid & """"
                _Str &= " uuid=""" & _ordernumber & """"
                _Str &= " sapdate=""" & _spadate & """"
                _Str &= " amount=""" & _ammount & """"
                _Str &= " plans=""" & _sapplan & """"
                _Str &= " systemid=""" & _browsearea & """"
                _Str &= " intitatestage=""" & _intitatestage & """"
                _Str &= " intiatestagetxt=""" & _intiatestagetxt & """"
                _Str &= " />"
                _Str &= "</root>"
                _searchXML = _Str

                objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)

                Response.Redirect(r.url)
            Else
                _actioncode = "8"
                _intitatestage = "3"
                _intiatestagetxt = "Issue calling K-net page"
                _Str = ""
                _Str = "<root>"
                _Str &= " <stable "
                _Str &= " employeeid=""" & _empid & """"
                _Str &= " uuid=""" & _ordernumber & """"
                _Str &= " sapdate=""" & _spadate & """"
                _Str &= " amount=""" & _ammount & """"
                _Str &= " plans=""" & _sapplan & """"
                _Str &= " systemid=""" & _browsearea & """"
                _Str &= " intitatestage=""" & _intitatestage & """"
                _Str &= " intiatestagetxt=""" & _intiatestagetxt & """"
                _Str &= " />"
                _Str &= "</root>"
                _searchXML = _Str

                objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
                divdanger.Visible = True
                ltldmsge.Text = Resources.top.aspx.somethingwentwrongwhileroutingtoknetpleasecheckwithIT
            End If
        Else
            divdanger.Visible = True
            ltldmsge.Text = Resources.top.aspx.gatewayissuepleasecheckwithIT
        End If



    End Sub
End Class