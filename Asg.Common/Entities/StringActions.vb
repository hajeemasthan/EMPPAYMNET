Namespace Entities
    Public Class StringActions

        Public Shared Function ReplaceSingleQuotation(ByVal str As String) As String

            If str = "" Then Return ""

            Return Replace(str, "'", "''").Trim
        End Function

        Public Shared Function ReplaceKamaWithEmpty(ByVal str As String) As String
            str = Trim(str)
            Return Replace(str, ",", "")
        End Function

        Public Shared Function CurrencyFormatKwt(ByVal str As String) As String
            Return FormatNumber(Val(str), 3)
        End Function

        Public Shared Function returnDateLikeMMddyyyy(ByVal dt As DateTime) As String
            Return dt.Month & "/" & dt.Day & "/" & dt.Year
        End Function
  
    End Class
End Namespace
