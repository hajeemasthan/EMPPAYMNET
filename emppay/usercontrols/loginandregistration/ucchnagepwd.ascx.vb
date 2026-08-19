Public Class ucchnagepwd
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
    Dim _oldpwd As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            '  checkcredentials()
            btnsignin.Text = Resources.top.aspx.submit.ToString()
            txtoldpwd.Attributes.Add("placeholder", Resources.top.aspx.pleaseenteroldpassword)
            txtnewpwd.Attributes.Add("placeholder", Resources.top.aspx.pleaseenternewpassword)
            txtcomppwd.Attributes.Add("placeholder", Resources.top.aspx.pleaseenterconfirmpassword)
            reqpwd.ErrorMessage = Resources.top.aspx.Pleaseenteryourpassword
            reqconpwd.ErrorMessage = Resources.top.aspx.Pleaseenteryourpassword
            reqolspwd.ErrorMessage = Resources.top.aspx.pleaseenteroldpassword
        End If
    End Sub

    Sub updatepassword()
        _oldpwd = objgen.RepalceText(txtoldpwd.Value)
        _pwd = objgen.RepalceText(txtnewpwd.Value)
        _empid = Session("empid")
        _actioncode = "6"
        _Str = ""
        _Str = "<root>"
        _Str &= " <stable "
        _Str &= " employeeid=""" & _empid & """"
        _Str &= " />"
        _Str &= "</root>"
        _searchXML = _Str

        _comments = _oldpwd

        Dim dt As DataTable
        dt = Nothing
        dt = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
        If dt.Rows.Count > 0 Then
            _comments = _pwd
            Dim dt1 As DataTable
            dt1 = Nothing
            _actioncode = "16"
            dt1 = objempdml.Employeedetails(_actioncode, _comments, _searchXML, _dbname, _server, _cmdcomments)
            If dt1.Rows.Count > 0 Then
                DivSucess.Visible = True
            End If
        Else
            DivDanger.Visible = True
            ltlMsge.Text = Resources.top.aspx.oldpassworddoesntmatchplease_check
        End If
    End Sub

    Private Sub btnsignin_Click(sender As Object, e As EventArgs) Handles btnsignin.Click
        updatepassword()
    End Sub

End Class