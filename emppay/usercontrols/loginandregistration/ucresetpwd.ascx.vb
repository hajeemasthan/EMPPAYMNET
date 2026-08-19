Public Class ucresetpwd
    Inherits System.Web.UI.UserControl

    Dim objempdml As New ClsEmployeeDetails
    Dim objserverdetails As New ClsServerdetails
    Dim objgen As New clsgeneral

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
            btnsignin.Text = Resources.top.aspx.submit.ToString()
            txtnewpwd.Attributes.Add("placeholder", Resources.top.aspx.pleaseenternewpassword)
            txtcomppwd.Attributes.Add("placeholder", Resources.top.aspx.pleaseenterconfirmpassword)
            reqpwd.ErrorMessage = Resources.top.aspx.Pleaseenteryourpassword
            reqconpwd.ErrorMessage = Resources.top.aspx.Pleaseenteryourpassword
        End If
    End Sub

    Sub updatepassword()
        _actioncode = "7"
        _pwd = objgen.RepalceText(txtnewpwd.Value)
        _empid = objgen.getempid()
        _Str = ""
        _Str = "<root>"
        _Str &= " <stable "
        _Str &= " employeeid=""" & _empid & """"
        _Str &= " />"
        _Str &= "</root>"
        _searchXML = _Str
        _comments = _pwd

        If Trim(_pwd) = "Ash@1234" Then
            DivDanger.Visible = True
            ltlMsge.Text = Resources.top.aspx.passwordshouldnotbesame.ToString()
            Exit Sub
        End If
        Dim dt As DataTable
        dt = Nothing
        dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
        If dt.Rows.Count > 0 Then
            DivSucess.Visible = True
        Else
            DivDanger.Visible = True
        End If
    End Sub

    Private Sub btnsignin_Click(sender As Object, e As EventArgs) Handles btnsignin.Click
        updatepassword()
    End Sub
End Class