Public Class uctransactiondetails
    Inherits System.Web.UI.UserControl


    Dim objempdml As New ClsEmployeeDetails
    Dim objserverdetails As New ClsServerdetails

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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            gettransactiondetails()
        End If
    End Sub

    Sub gettransactiondetails()

        _empid = Session("empid")
        If _empid <> "" Then
            _actioncode = "12"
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
                rpttrdetails.DataSource = dt
                rpttrdetails.DataBind()
            End If

        End If


    End Sub

End Class