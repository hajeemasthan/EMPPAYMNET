
Namespace asgempstr
    Public Class clsempstructure

    End Class
    Public Class clssapfunctiondetails
        Public Function getmethoddetails(Optional ByVal _empid As String = "0") As sapmethoddetails
            Dim res As New sapmethoddetails
            res.projectname = "ZEMP_DED_PG_SRV"
            res.methodname = ""
            res.inputForGetMethod = "getDetailSet?$filter=PERNR eq '" & _empid & "'"
            res.systeid = ConfigurationManager.AppSettings("serverid")
            Return res
        End Function

        Public Function getuuid(Optional ByVal _empid As String = "0",
                                Optional ByVal _month As String = "0",
                                Optional ByVal _yr As String = "0") As sapmethoddetails
            Dim res As New sapmethoddetails
            res.projectname = "ZEMP_DED_PG_SRV"
            res.methodname = ""
            res.inputForGetMethod = "sendUUIDSet(PERNR='" & _empid & "',PABRP='" & _month & "',PABRJ='" & _yr & "')"
            res.systeid = ConfigurationManager.AppSettings("serverid")
            Return res
        End Function

        Public Function getmethoddtosenddetailstosap(Optional ByVal _empid As String = "0") As sapmethoddetails
            Dim res As New sapmethoddetails
            res.projectname = "ZEMP_DED_PG_SRV"
            res.methodname = ""
            res.inputForGetMethod = "postPaymentSet"
            res.systeid = ConfigurationManager.AppSettings("serverid")
            Return res
        End Function

        Public Structure sapmethoddetails
            Public projectname As String
            Public methodname As String
            Public inputForGetMethod As String
            Public systeid As String
        End Structure



        Public Structure empcreditdetails
            Public d As empcreditarrayset
        End Structure
        Public Structure empcreditarrayset
            Public results() As creditinfo
        End Structure

        Public Structure creditinfo
            Public PERNR As String
            Public PABRP As String
            Public PABRJ As String
            Public ABKRS As String
            Public BUKRS As String
            Public SPCODE As String
            Public STAT2 As String
            Public PLANS As String
            Public WAERS As String
            Public BETRG As String
            Public LGART As String
            Public ENAME As String
            Public COMPNAME As String
            Public PAYAREA As String
            Public JOBTITLE As String
            Public PAYDT As String
            Public ENAME_AR As String
            Public AMT_WORD_EN As String
            Public AMT_WORD_AR As String
        End Structure

        Public Structure empuuiddetails
            Public d As empuuidresult
        End Structure

        Public Structure empuuidresult
            Public PERNR As String
            Public UUID As String
        End Structure

        'Public Structure empuuid
        '    Public PERNR As String
        '    Public UUID As String
        'End Structure

        Public Structure otturesponsedetails
            Public d As otturesponse
        End Structure

        Public Structure otturesponse
            Public UUID As String
            Public AMOUNT As String
            Public CURRENCY_CODE As String
            Public GATEWAY_CODE As String
            Public ORDER_NO As String
            Public EMAIL As String
            Public CUSTOMER_FIRST_NAME As String
            Public CUSTOMER_LAST_NAME As String
            Public RESULT As String
            Public EX_RECEIVED As String
        End Structure


    End Class
End Namespace
