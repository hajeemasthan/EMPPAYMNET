Imports emppay.asgempstr
Imports emppay.asgempstr.clssapfunctiondetails
Imports Newtonsoft.Json
Public Class recall
    Inherits System.Web.UI.Page

    Dim objempdml As New ClsEmployeeDetails
    Dim objserverdetails As New ClsServerdetails
    Dim objsapfn As New clssapfunctiondetails
    Dim objSAPCall As New SAPConnect.Lib.SAPCall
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
    Dim _email As String = ""
    Dim _EX_RECEIVED As String = "1"
    Dim _CUSTOMER_FIRST_NAME As String = "HAJEE"
    Dim _CUSTOMER_LAST_NAME As String = "MASTHAN"
    Dim _result As String = ""

    Dim _dbname As String = objserverdetails.getliveobjects()
    Dim _server As String = objserverdetails.getliveserver()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

        End If
    End Sub

    Sub getorderdetails()

        Dim order_no As String = txtorderid.Text
        _empid = txtempid.Text
        _comments = txtempid.Text

        If order_no <> "" Or _empid <> "" Then
            _actioncode = "20"
            _Str = ""
            _Str = "<root>"
            _Str &= " <stable "
            _Str &= " orderid=""" & order_no & """"
            _Str &= " />"
            _Str &= "</root>"
            _searchXML = _Str


            Dim dt As DataTable
            dt = Nothing
            dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
            If dt.Rows.Count > 0 Then



                divcontent.Visible = True

                rptcustomer.DataSource = dt
                rptcustomer.DataBind()

                'ltlorderidtop.Text = IIf(IsDBNull(dt.Rows(0)("order_no")), "", dt.Rows(0)("order_no"))
                'ltlordennumber.Text = IIf(IsDBNull(dt.Rows(0)("order_no")), "", dt.Rows(0)("order_no"))
                'ltlamount.Text = IIf(IsDBNull(dt.Rows(0)("amt")), "", dt.Rows(0)("amt"))
                'ltlpaymentid.Text = IIf(IsDBNull(dt.Rows(0)("paymentid")), "", dt.Rows(0)("paymentid"))
                'ltlrefencenumber.Text = IIf(IsDBNull(dt.Rows(0)("reference_number")), "", dt.Rows(0)("reference_number"))
                'ltlresult.Text = IIf(IsDBNull(dt.Rows(0)("result")), "", dt.Rows(0)("result"))
                'ltltransactionid.Text = IIf(IsDBNull(dt.Rows(0)("tranid")), "", dt.Rows(0)("tranid"))
                'Dim _authcode As String = IIf(IsDBNull(dt.Rows(0)("auth")), "", dt.Rows(0)("auth"))
                'Dim _ref As String = IIf(IsDBNull(dt.Rows(0)("reference_number")), "", dt.Rows(0)("reference_number"))
                '_result = IIf(IsDBNull(dt.Rows(0)("otturesult")), "", dt.Rows(0)("otturesult"))

                '_email = "hajee@alsayergroup.com"
                'Dim apicalldt As New sapmethoddetails

                'apicalldt = objsapfn.getmethoddtosenddetailstosap()
                'Dim inputInJsonFormat As String = "{""UUID"":""" & IIf(IsDBNull(dt.Rows(0)("order_no")), "", dt.Rows(0)("order_no")) & """, ""AMOUNT"":""" & IIf(IsDBNull(dt.Rows(0)("amt")), "", dt.Rows(0)("amt")) & """,""CURRENCY_CODE"":""" & IIf(IsDBNull(dt.Rows(0)("currency_code")), "", dt.Rows(0)("currency_code")) & """,""GATEWAY_CODE"":""" & IIf(IsDBNull(dt.Rows(0)("gateway_name")), "", dt.Rows(0)("gateway_name")) & """,""ORDER_NO"":""" & IIf(IsDBNull(dt.Rows(0)("trackid")), "", dt.Rows(0)("trackid")) & """,""EMAIL"":""" & _email & """,""CUSTOMER_FIRST_NAME"":""" & _CUSTOMER_FIRST_NAME & """,""CUSTOMER_LAST_NAME"":""" & _CUSTOMER_LAST_NAME & """,""RESULT"":""" & _result & """,""REFER_NUM"":""" & _ref & """,""AUTH_CODE"":""" & _authcode & """}"
                'Dim res As New SAPConnect.Lib.SAPCall.structResponse

                'Response.Write(inputInJsonFormat)
                'Response.End()

                ' change 2026/04/06
                ' this is im using it to send the data to SAP system.
                ' i commented the below code bcz same API is geeting called from API.

                '2026/06/04 - START

                'res = objSAPCall.funcPostData(2, apicalldt.projectname, apicalldt.methodname, apicalldt.inputForGetMethod, inputInJsonFormat, apicalldt.systeid)

                'If res.rstatus = "1" Then
                '    Dim resData As otturesponsedetails
                '    resData = JsonConvert.DeserializeObject(Of otturesponsedetails)(res.data)
                '    If (resData.d.EX_RECEIVED <> "") Then
                '        Dim _EX_RECEIVED As String = resData.d.EX_RECEIVED
                '        If Trim(UCase(_EX_RECEIVED)) = "X" Then
                '            divsuccess.Visible = True
                '            ltlsmsge.Text = "Transaction Successful"
                '        ElseIf Trim(UCase(_EX_RECEIVED)) = "F" Then
                '            divdanger.Visible = True
                '            ltldmsge.Text = "Transaction failed"
                '        End If
                '    End If
                'End If

                '2026/06/04 - END


                ' after sending the deatils to SAP im updating the logs for 

                '_actioncode = "8"
                '_intitatestage = "3" 'inticate that he/she clicked on paynow button
                '_intiatestagetxt = "K-Net Response"
                '_browsearea = objgen.getbrowsearea()
                '_comments = objgen.getremoteip()
                '_Str = ""
                '_Str = "<root>"
                '_Str &= " <stable "
                '_Str &= " employeeid=""" & IIf(IsDBNull(dt.Rows(0)("empid")), "", dt.Rows(0)("empid")) & """"
                '_Str &= " uuid=""" & IIf(IsDBNull(dt.Rows(0)("order_no")), "", dt.Rows(0)("order_no")) & """"
                '_Str &= " sapdate=""" & IIf(IsDBNull(dt.Rows(0)("order_no")), "", dt.Rows(0)("order_no")) & """"
                '_Str &= " amount=""" & IIf(IsDBNull(dt.Rows(0)("postdate")), "", dt.Rows(0)("postdate")) & """"
                '_Str &= " systemid=""" & _browsearea & """"
                '_Str &= " intitatestage=""" & _intitatestage & """"
                '_Str &= " intiatestagetxt=""" & _intiatestagetxt & """"
                '_Str &= " />"
                '_Str &= "</root>"
                '_searchXML = _Str

                '' this one using to save the logs in "EMPLOYEELOGS" table 
                'objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)

            End If

        Else
            ' divdanger.Visible = True
            ltldmsge.Text = Resources.top.aspx.ordernumberismissingpleasecheckwithIT
        End If


    End Sub

    Private Sub rptcustomer_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rptcustomer.ItemCommand
        If e.Item.ItemType = ListItemType.AlternatingItem Or e.Item.ItemType = ListItemType.Item Then
            If UCase(e.CommandName) = "RECALL" Then

                Dim hdnid As HiddenField = CType(e.Item.FindControl("hdnid"), HiddenField)

                _actioncode = "21"
                _Str = ""
                _Str = "<root>"
                _Str &= " <stable "
                _Str &= " orderid=""" & hdnid.Value & """"
                _Str &= " />"
                _Str &= "</root>"
                _searchXML = _Str




                Dim dt As DataTable
                dt = Nothing
                dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)

                If dt.Rows.Count > 0 Then

                    ' CALLING  SAP DETAILS 

                    Dim _ref As String = IIf(IsDBNull(dt.Rows(0)("reference_number")), "", dt.Rows(0)("reference_number"))
                    _result = IIf(IsDBNull(dt.Rows(0)("otturesult")), "", dt.Rows(0)("otturesult"))
                    Dim _authcode As String = IIf(IsDBNull(dt.Rows(0)("auth")), "", dt.Rows(0)("auth"))
                    Dim _customer_email As String = IIf(IsDBNull(dt.Rows(0)("customer_email")), "", dt.Rows(0)("customer_email"))

                    'If Trim(UCase(_result)) = "CAPTURED" Or Trim(UCase(_result)) = "SUCCESS" Then
                    '    _sapsts = "SUCCESS"
                    'Else
                    '    _sapsts = "FAILURE"
                    'End If

                    Dim apicalldt As New sapmethoddetails
                    'Dim sapresult As New SF.Lib.GlobalSAPCall.structResponse

                    apicalldt = objsapfn.getmethoddtosenddetailstosap()
                    Dim inputInJsonFormat As String = "{""UUID"":""" & IIf(IsDBNull(dt.Rows(0)("order_no")), "", dt.Rows(0)("order_no")) & """, ""AMOUNT"":""" & IIf(IsDBNull(dt.Rows(0)("amt")), "", dt.Rows(0)("amt")) & """,""CURRENCY_CODE"":""" & IIf(IsDBNull(dt.Rows(0)("currency_code")), "", dt.Rows(0)("currency_code")) & """,""GATEWAY_CODE"":""" & IIf(IsDBNull(dt.Rows(0)("gateway_name")), "", dt.Rows(0)("gateway_name")) & """,""ORDER_NO"":""" & IIf(IsDBNull(dt.Rows(0)("trackid")), "", dt.Rows(0)("trackid")) & """,""EMAIL"":""" & _customer_email & """,""CUSTOMER_FIRST_NAME"":""" & _customer_email & """,""CUSTOMER_LAST_NAME"":""" & _customer_email & """,""RESULT"":""" & _result & """,""REFER_NUM"":""" & _ref & """,""AUTH_CODE"":""" & _authcode & """}"
                    Dim res As New SAPConnect.Lib.SAPCall.structResponse

                    'Response.Write(inputInJsonFormat)
                    'Response.End()

                    res = objSAPCall.funcPostData(2, apicalldt.projectname, apicalldt.methodname, apicalldt.inputForGetMethod, inputInJsonFormat, apicalldt.systeid)

                    If res.rstatus = "1" Then
                        Dim resData As otturesponsedetails
                        resData = JsonConvert.DeserializeObject(Of otturesponsedetails)(res.data)
                        If (resData.d.EX_RECEIVED <> "") Then
                            Dim _EX_RECEIVED As String = resData.d.EX_RECEIVED
                            If Trim(UCase(_EX_RECEIVED)) = "X" Then
                                'divsuccess.Visible = True
                                ltldmsge.Text = "DONE SENT TO SAP"
                            ElseIf Trim(UCase(_EX_RECEIVED)) = "F" Then
                                ltldmsge.Text = "FAILED TO SEND SAP"
                            End If
                        End If
                    End If

                Else
                    ltldmsge.Text = "failed to read the data from SQLs erver"
                End If

            End If

        End If
    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        getorderdetails()
    End Sub
End Class