Imports System.Web.Security
Imports System.Security.Cryptography
Imports System.Text
Imports System.Data.SqlClient

Namespace Entities

    Public Class SecurityED

        Dim objLogs As New Utils.Logs

        Public Shared myKey As String = "ASP"
        Public Shared cryptDES3 As New TripleDESCryptoServiceProvider()
        Public Shared cryptMD5Hash As New MD5CryptoServiceProvider()

        Function Decrypt(ByVal myString As String, Optional ByRef IsError As Boolean = False) As String
            IsError = False
            Try
                cryptDES3.Key = cryptMD5Hash.ComputeHash(ASCIIEncoding.ASCII.GetBytes(myKey))
                cryptDES3.Mode = CipherMode.ECB
                Dim desdencrypt As ICryptoTransform = cryptDES3.CreateDecryptor()
                Dim buff() As Byte = Convert.FromBase64String(myString)
                Decrypt = ASCIIEncoding.ASCII.GetString(desdencrypt.TransformFinalBlock(buff, 0, buff.Length))
            Catch ex As Exception
                IsError = True
                Return ""
            End Try

        End Function

        Function Encrypt(ByVal myString As String) As String
            cryptDES3.Key = cryptMD5Hash.ComputeHash(ASCIIEncoding.ASCII.GetBytes(myKey))
            cryptDES3.Mode = CipherMode.ECB
            Dim desdencrypt As ICryptoTransform = cryptDES3.CreateEncryptor()
            Dim MyASCIIEncoding = New ASCIIEncoding()
            Dim buff() As Byte = ASCIIEncoding.ASCII.GetBytes(myString)
            Encrypt = Convert.ToBase64String(desdencrypt.TransformFinalBlock(buff, 0, buff.Length))
        End Function


    End Class

End Namespace