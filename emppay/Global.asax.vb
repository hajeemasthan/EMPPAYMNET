Imports System.Web.Routing
Public Class Global_asax
    Inherits HttpApplication

    Sub Application_Start(sender As Object, e As EventArgs)
        ' Fires when the application is started
        RegisterRoutes(RouteTable.Routes)
    End Sub

    Sub RegisterRoutes(ByVal routeCollection As RouteCollection)
        routeCollection.MapPageRoute("Default", "en",
                             "~/Default.aspx", False)
        routeCollection.MapPageRoute("Default1", "ar",
                            "~/Default.aspx", False)

        routeCollection.MapPageRoute("resetpwd", "{Lang}/reset-password/{empid}",
         "~/resetpwd.aspx", False)

        routeCollection.MapPageRoute("login", "{Lang}/login",
        "~/login.aspx", False)

        routeCollection.MapPageRoute("forgotpwd", "{Lang}/forgot-password",
        "~/forgotpwd.aspx", False)

        routeCollection.MapPageRoute("dashboard", "{Lang}/dash-board",
        "~/dashboard.aspx", False)

        routeCollection.MapPageRoute("logout", "{Lang}/logout",
  "~/logout.aspx", False)

        routeCollection.MapPageRoute("changepassword", "{Lang}/change-password",
  "~/changepwd.aspx", False)

        routeCollection.MapPageRoute("order-details-ottu", "{Lang}/order-details-ottu",
 "~/orderdetails.aspx", False)

        routeCollection.MapPageRoute("order-details", "{Lang}/order-details/{orderid}",
 "~/test.aspx", False)

        routeCollection.MapPageRoute("transaction-history", "{Lang}/transaction-history",
 "~/transactiondetails.aspx", False)


    End Sub
End Class