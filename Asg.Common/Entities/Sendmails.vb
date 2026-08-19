Imports System.Data
Imports System.IO
Imports System.Net.Mail
Imports ASPDropBox.Common.Utils

Namespace Entities

    Public Class Sendmails

        Dim objLogs As New Utils.Logs

        Function SendEmail(ByVal varFrom As String, ByVal varTo As String, ByVal varsubject As String, ByVal varBody As String, Optional ByVal varCC As String = "", Optional ByVal varBCc As String = "") As String
            Try
                varFrom = "Do-Not-Reply<maqsood@aiwagulf.com>"

                Dim Email As New MailMessage()
                Dim ctr As Integer
                Email.From = New MailAddress(varFrom)
                Dim toAddress As String() = Split(varTo, ";")
                Dim ccAddress As String() = Split(varCC, ";")
                Dim bccAddress As String() = Split(varBCc, ";")
                For ctr = 0 To toAddress.Length - 1
                    Email.To.Add(New MailAddress(toAddress(ctr)))
                Next
                If varCC.Trim <> "" Then
                    For ctr = 0 To ccAddress.Length - 1
                        If (ccAddress(ctr) <> "") Then
                            Email.CC.Add(New MailAddress(ccAddress(ctr)))
                        End If
                    Next
                End If
                If varBCc.Trim <> "" Then
                    For ctr = 0 To bccAddress.Length - 1
                        If (bccAddress(ctr) <> "") Then
                            Email.Bcc.Add(New MailAddress(bccAddress(ctr)))
                        End If
                    Next
                End If

                Email.From = New MailAddress(varFrom)
                Email.IsBodyHtml = True
                Email.Subject = varsubject
                Email.Body = varBody
                Dim mailClient As New System.Net.Mail.SmtpClient()
                Dim basicAuthenticationInfo As New System.Net.NetworkCredential("bis@aiwagulf", "aiwabis0099")
                mailClient.Host = "mail.aiwagulf.com"
                mailClient.UseDefaultCredentials = False
                mailClient.Credentials = basicAuthenticationInfo
                mailClient.Send(Email)

                Return "1"

            Catch ex As Exception
                objLogs.ReportError(ex, "Send Mails")
                Return "0"

            End Try

        End Function


    End Class

End Namespace