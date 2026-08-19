Imports System
Imports System.Net
Imports System.Net.Http
Imports System.Runtime.Serialization
Imports System.Text
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports System.Web.Script.Serialization
Imports System.Data.SqlClient
Imports System.Web
Imports Asg.Common

Namespace entities
    Public Class ottuPay

        Dim page As String = "https://epay.alsayerholding.com/pos/crt/"

        Public Structure resultoutput
            Dim rstatus As String   '0 Failed; 1 Success
            Dim rdescription As String
        End Structure

        Public Structure payment_basic
            Dim app_name As String
            Dim app_connection As String
            Dim empoyeeid As String
        End Structure


#Region "Payment Initiate"

        Public Structure payment_initiate
            Dim basic As payment_basic

            'Basic
            Dim disclosure_url As String
            Dim redirect_url As String

            Dim gateway_code As String

            'Order
            Dim order_no As String
            Dim currency_code As String
            Dim amount As String

            Dim vendor_name As String

            Dim customer_first_name As String
            'Dim customer_last_name As String

            Dim customer_email As String
            Dim customer_phone As String

            Dim page_url As String

            'Dim customer_address_country As String
            'Dim customer_address_state As String
            'Dim customer_address_city As String
            'Dim customer_address_line1 As String
            'Dim customer_address_line2 As String
            'Dim customer_address_postal_code As String

            'Dim email_notification As String
            'Dim email_payment_details As String

            'Dim extra As String
            'Dim language As String

            'Dim sms_notification As String
            'Dim sms_payment_details As String



        End Structure

        Public Structure payment_initiate_response
            Dim url As String
        End Structure

        Public Structure payment_initiate_output
            Dim result As resultoutput
            Dim url As String
        End Structure

        Function InitiatePayment(r As payment_initiate) As payment_initiate_output

            Dim res As New payment_initiate_output

            'If r.basic.app_connection = "" Then
            '    res.result.rstatus = "0"
            '    res.result.rdescription = "Missing Connect DB"
            '    res.url = ""
            '    Return res
            'End If


            Dim result As String = ""
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls12

            Dim client As New HttpClient
            client.DefaultRequestHeaders.Clear()

            Dim json = New JavaScriptSerializer().Serialize(r)
            Dim content As StringContent = New StringContent(json, Encoding.UTF8, "application/json")
            content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("application/json")



            Try

                ' Dim messge As HttpResponseMessage = client.PostAsync(page, content).Result

                Dim messge As HttpResponseMessage = client.PostAsync(r.page_url, content).Result


                If messge.IsSuccessStatusCode = True Then



                    Dim resJson As String = messge.Content.ReadAsStringAsync().GetAwaiter().GetResult()
                    Dim rs As payment_initiate_response = JsonConvert.DeserializeObject(Of payment_initiate_response)(resJson)

                    Dim payUrl As String = rs.url

                    res.url = payUrl

                    'Save PaymentDetail
                    'Dim s As New payment_data
                    's.b.app_name = r.basic.app_name
                    's.b.app_connection = r.basic.app_connection

                    's.actioncode = "8"
                    's.order_no = r.order_no
                    's.vendor_name = r.vendor_name
                    's.customer_email = r.customer_email
                    's.customer_phone = r.customer_phone
                    's.currency_code = r.currency_code
                    's.amount = r.amount
                    's.gateway_code = r.gateway_code
                    ''s.email_notification = r.email_notification
                    ''s.email_payment_details = r.email_payment_details
                    's.payment_url = payUrl
                    's.empid = r.basic.empoyeeid

                    'Dim ptranx As payment_tranx = Employeedetails(s)

                    'If Val(ptranx.rstatus) = 0 Then
                    '    res.result.rstatus = 0
                    '    res.result.rdescription = "Internal Error. Payment not saved"
                    '    res.url = payUrl
                    'Else
                    '    res.result.rstatus = messge.StatusCode
                    '    res.result.rdescription = "Okay"
                    'End If

                    res.result.rstatus = messge.StatusCode
                    res.result.rdescription = "Okay"

                Else
                    result = messge.Content.ReadAsStringAsync().GetAwaiter().GetResult()
                    res.result.rstatus = messge.StatusCode
                    res.result.rdescription = result

                End If

            Catch ex As Exception
                res.result.rstatus = 0
                res.result.rdescription = ex.ToString()
            End Try

            Return res

        End Function

#End Region

#Region "Payment DisClosure"

        Public Structure payment_response
            'Basic
            Dim customer_email As String
            Dim customer_phone As String
            Dim gateway_name As String
            Dim order_no As String
            Dim reference_number As String
            Dim amount As String
            Dim result As String
            Dim gateway_account As String
            Dim currency_code As String
            Dim gateway_response As Object
        End Structure


#End Region

#Region "Saving"


        Public Structure payment_data

            Dim b As payment_basic

            Dim actioncode As String
            Dim order_no As String
            Dim vendor_name As String
            Dim customer_email As String
            Dim customer_phone As String

            Dim gateway_name As String
            Dim gateway_account As String
            Dim currency_code As String
            Dim amount As String
            Dim gateway_code As String
            Dim email_notification As String
            Dim email_payment_details As String
            Dim payment_url As String

            Dim reference_number As String
            Dim result As String

            Dim gateway_response As String
            Dim commnets As String
            Dim empid As String
        End Structure

        Public Structure payment_tranx

            Dim rstatus As String   '0 Failed; 1 Success
            Dim rdescription As String
            Dim id As String

        End Structure

        Function SavePayment(r As payment_data) As payment_tranx

            Dim res As New payment_tranx

            Try

                Dim b As payment_basic = r.b
                If b.app_connection = "" Then
                    res.rstatus = "0"
                    res.rdescription = "Connection missing"
                    res.id = 0
                    Return res
                End If

                Dim cmd As SqlCommand = New SqlCommand("pym.ottu_payment_tranx_dml")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@actioncode", IIf(r.actioncode = "", DBNull.Value, r.actioncode))
                cmd.Parameters.AddWithValue("@order_no", IIf(r.order_no = "", DBNull.Value, r.order_no))
                cmd.Parameters.AddWithValue("@vendor_name", IIf(r.vendor_name = "", DBNull.Value, r.vendor_name))
                cmd.Parameters.AddWithValue("@customer_email", IIf(r.customer_email = "", DBNull.Value, r.customer_email))
                cmd.Parameters.AddWithValue("@customer_phone", IIf(r.customer_phone = "", DBNull.Value, r.customer_phone))
                cmd.Parameters.AddWithValue("@currency_code", IIf(r.currency_code = "", DBNull.Value, r.currency_code))
                cmd.Parameters.AddWithValue("@amount", IIf(r.amount = "", DBNull.Value, r.amount))
                cmd.Parameters.AddWithValue("@gateway_code", IIf(r.gateway_code = "", DBNull.Value, r.gateway_code))
                cmd.Parameters.AddWithValue("@email_notification", IIf(r.email_notification = "", DBNull.Value, r.email_notification))
                cmd.Parameters.AddWithValue("@email_payment_details", IIf(r.email_payment_details = "", DBNull.Value, r.email_payment_details))
                cmd.Parameters.AddWithValue("@payment_url", IIf(r.payment_url = "", DBNull.Value, r.payment_url))
                cmd.Parameters.AddWithValue("@reference_number", IIf(r.reference_number = "", DBNull.Value, r.reference_number))
                cmd.Parameters.AddWithValue("@result", IIf(r.result = "", DBNull.Value, r.result))
                cmd.Parameters.AddWithValue("@gateway_name", IIf(r.gateway_name = "", DBNull.Value, r.gateway_name))
                cmd.Parameters.AddWithValue("@gateway_account", IIf(r.gateway_account = "", DBNull.Value, r.gateway_account))
                cmd.Parameters.AddWithValue("@gateway_response", IIf(r.gateway_response = "", DBNull.Value, r.gateway_response))

                Dim objDB As New dbFunctions

                Dim ds As DataSet = Nothing
                ds = objDB.getDS(cmd, b.app_connection)

                If ds.Tables(0).Rows.Count <> 0 Then
                    If Not IsDBNull(ds.Tables(0).Rows(0)("resid")) Then res.rstatus = ds.Tables(0).Rows(0)("resid")
                    If Not IsDBNull(ds.Tables(0).Rows(0)("restxt")) Then res.rdescription = ds.Tables(0).Rows(0)("restxt")
                    If Not IsDBNull(ds.Tables(0).Rows(0)("id")) Then res.id = ds.Tables(0).Rows(0)("id")
                End If

            Catch ex As Exception
                res = Nothing
            End Try

            Return res
        End Function


        Function Employeedetails(r As payment_data) As payment_tranx

            Dim objdbcomd As New dbfunctionscommand
            Dim objLogs As New Utils.Logs
            Dim res As New payment_tranx

            Dim dt As DataTable = Nothing
            Try
                Dim cmd = New SqlCommand("spempyoeeDML")
                cmd.CommandType = CommandType.StoredProcedure

                Dim _searchXML As String = ""
                Dim _Str As String = ""
                Dim _intitatestage As String = "2"
                Dim _intiatestagetxt As String = "routed to K-net Page"

                Dim _browsearea As String = getbrowsearea()
                Dim _comments As String = getremoteip()

                Dim _dbname As String = getliveobjects()
                Dim _server As String = getliveserver()

                _Str = ""
                _Str = "<root>"
                _Str &= " <stable "
                _Str &= " employeeid=""" & r.empid & """"
                _Str &= " uuid=""" & r.order_no & """"
                _Str &= " amount=""" & r.amount & """"
                _Str &= " systemid=""" & _browsearea & """"
                _Str &= " intitatestage=""" & _intitatestage & """"
                _Str &= " intiatestagetxt=""" & _intiatestagetxt & """"
                _Str &= " />"
                _Str &= "</root>"
                _searchXML = _Str


                cmd.Parameters.AddWithValue("@actionCode ", IIf(r.actioncode = "", DBNull.Value, r.actioncode))
                cmd.Parameters.AddWithValue("@comments", IIf(r.commnets = "", DBNull.Value, r.commnets))
                cmd.Parameters.AddWithValue("@searchXML", IIf(_searchXML = "", DBNull.Value, _searchXML))

                dt = objdbcomd.gettable(cmd, _dbname, _server)

                If dt.Rows.Count > 0 Then
                    If Not IsDBNull(dt.Rows(0)("Rcode")) Then res.rstatus = dt.Rows(0)("Rcode")
                End If

                If r.actioncode = "8" Then
                    objLogs.WriteResponse("[dbo].[spempyoeeDML]" & r.actioncode & "," & _comments & "," & _searchXML)
                End If

            Catch ex As Exception
                objLogs.ReportError(ex, "")
            End Try
            Return res

        End Function

        Function getliveobjects() As String
            Dim _res As String = ""
            _res = "EmployeePayments"
            Return _res
        End Function
        Function getliveserver() As String
            Dim _res As String = ""
            _res = "6"
            Return _res
        End Function


        Function getremoteip() As String
            Dim Res As String = ""
            Res = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR").ToString()
            Return Res
        End Function

        Function getbrowsearea() As String
            Dim _result As String = "0"
            If HttpContext.Current.Request.Browser.IsMobileDevice = True Then
                _result = "M"
            Else
                _result = "W"
            End If
            Return _result
        End Function



        Public Structure payment_log
            Dim b As payment_basic
            Dim order_no As String
            Dim input_data As String
            Dim output_data As String
        End Structure

        Function SavePaymentLog(s As payment_log) As Boolean

            Dim res As Boolean = False

            Try
                Dim actioncode As String = "1"

                If s.b.app_connection = "" Then
                    Return res
                End If


                Dim cmd As SqlCommand = New SqlCommand("pym.ottu_payment_log_dml")
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@actioncode", IIf(actioncode = "", DBNull.Value, actioncode))
                cmd.Parameters.AddWithValue("@order_no", IIf(s.order_no = "", DBNull.Value, s.order_no))
                cmd.Parameters.AddWithValue("@input_data", IIf(s.input_data = "", DBNull.Value, s.input_data))
                cmd.Parameters.AddWithValue("@output_data", IIf(s.output_data = "", DBNull.Value, s.output_data))

                Dim objDB As New dbFunctions
                Dim ds As DataSet = objDB.getDS(cmd, s.b.app_connection)

            Catch ex As Exception
                res = False
            End Try
            Return res

        End Function

#End Region


#Region "Payment Read By Order No"

        Public Structure payment_read
            Dim b As payment_basic
            Dim order_no As String
        End Structure

        Function payment_tranx_read(r As payment_read) As DataSet

            If r.b.app_connection = "" Then
                Return Nothing
            End If

            Dim actioncode As String = "1"
            Dim lang As String = "en"

            Dim str As String = ""
            str &= "<root>"
            str &= "<stable "
            str &= " order_no=""" & r.order_no & """"
            str &= "/>"
            str &= "</root>"
            Dim cmd As SqlCommand = New SqlCommand("pym.ottu_payment_tranx_read")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@actioncode", IIf(actioncode = "", DBNull.Value, actioncode))
            cmd.Parameters.AddWithValue("@lang", IIf(lang = "", DBNull.Value, lang))
            cmd.Parameters.AddWithValue("@strXML", IIf(str = "", DBNull.Value, str))
            Dim ds As DataSet = Nothing
            Dim objDB As New dbFunctions
            ds = objDB.getDS(cmd, r.b.app_connection)
            Return ds

        End Function


#End Region

    End Class
End Namespace