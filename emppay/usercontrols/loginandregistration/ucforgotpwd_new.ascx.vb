Imports emppay.asgempstr
Imports emppay.asgempstr.clssapfunctiondetails
Imports Newtonsoft.Json
Public Class ucforgotpwd_new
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
            txtuserid.Attributes.Add("placeholder", Resources.top.aspx.pleaseenteremployeeid.ToString())
            txtuserpwd.Attributes.Add("placeholder", Resources.top.aspx.Pleaseentercivilid.ToString())


            requsername.ErrorMessage = Resources.top.aspx.pleaseenteremployeeid
            reqpwd.ErrorMessage = Resources.top.aspx.Pleaseentercivilid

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
            Session("uname") = dt.Rows(0)("name2")
            Session("empid") = dt.Rows(0)("employeeid")

            Dim _psts As String = dt.Rows(0)("pwdchange")
            Dim _civilid As String = dt.Rows(0)("civilid")
            Dim _employeeid As String = dt.Rows(0)("employeeid")
            Dim _cpwd As String = dt.Rows(0)("cpwd")
            If _psts = "0" Then
                'Response.Write(_psts)
                'Response.End()

                lbldangertxt.Text = Resources.top.aspx.youarenotregisteredinthesystem.ToString()
                divdanger.Visible = True

            ElseIf _psts = "1" Then
                'Response.Write(_psts)
                'Response.End()

                If Trim(_employeeid) = Trim(_empid) And Trim(_comments) = Trim(_civilid) Then
                    Response.Redirect(Page.ResolveUrl("" & Resources.top.aspx.CurrentLang.ToString() & "/reset-password/" & _empid & ""))
                Else
                    lbldangertxt.Text = Resources.top.aspx.youremployeeidandcivilidisnotmatching.ToString()
                    divdanger.Visible = True
                End If
            End If
        Else
            divdanger.Visible = True
        End If
    End Sub

    Private Sub btnlnksignin_Click(sender As Object, e As EventArgs) Handles btnlnksignin.Click
        checkcredentilas()
    End Sub
End Class