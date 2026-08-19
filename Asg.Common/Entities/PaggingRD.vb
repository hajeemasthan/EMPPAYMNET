Imports System.Web.UI.WebControls

Namespace Entities

    Public Class PaggingRD


        Public Shared Function FillWithContent(ByVal dt As DataTable, ByVal cnt As Long, ByVal CurrentPage As Integer) As PagedDataSource

            Dim pds As New PagedDataSource()
            pds.DataSource = dt.DefaultView
            pds.AllowPaging = True
            pds.PageSize = Convert.ToInt16(cnt)
            pds.CurrentPageIndex = CurrentPage

            Return pds

        End Function



    End Class

End Namespace
