using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
using System.IO;
using System.Net;

namespace SAPConnect.Lib
{
    public class SAPCall
    {
         struct structConnBasic
        {
            public String username;
            public String password;
            public String url;
        }

        public struct structResponse
        {
            public int rstatus;
            public string rdescription;
            public string data;
        }

        //http://vhatcecdap01.hec.alsayergroup.com:8000/sap/opu/odata/sap/ZTOP_DEALER_PORTAL_SRV/userProfileSet(userName='')

        structConnBasic getConnBasic(string strprojectname, string systemId)
        {
            structConnBasic basic = new structConnBasic();

            if (systemId == "ECD")
            {
                basic.username = "crm_rfc";
                basic.password = "crm@1234";
                basic.url = "http://vhatcecdap01.hec.alsayergroup.com:8000/sap/opu/odata/sap/" + strprojectname;
          
            }

            if (systemId == "ECQ")
            {
                basic.username = "Globalrfc";
                basic.password = "A1B2C3D4@";
                basic.url = "http://vhatcecqap01.hec.alsayergroup.com:8000/sap/opu/odata/sap/" + strprojectname;
            

            }
            if (systemId == "ECP")
            {
                basic.username = "GLOBALRFC";
                basic.password = "A1B2C3D4@";
                basic.url = "http://vhatcecpap01.hec.alsayergroup.com:8000/sap/opu/odata/sap/" + strprojectname;
            }

            return basic;

        }


        public structResponse funcGetData(string strprojectname, string methodname, string inputForGetMethod, string inputInJsonFormat, string systemId = "ECD")
        {
            structResponse res = new structResponse();

            int rstatus = 0;
            string rdescription = "";
            string data = "";


            try
            {
                data = readdetailsbygetmethod (strprojectname, methodname, inputForGetMethod, inputInJsonFormat, systemId).GetAwaiter().GetResult();
                rstatus = 1;
                rdescription = "success";

            }
            catch (Exception e)
            {
                rstatus = 0;
                rdescription = e.ToString();
                data = "";
            }


            res.rstatus = rstatus;
            res.rdescription = rdescription;
            res.data = data;
            return res;
        }

        public structResponse funcPostData(string action,string strprojectname, string methodname, string inputForGetMethod, string inputInJsonFormat, string systemId = "ECD")
        {
            structResponse res = new structResponse();

            int rstatus = 0;
            string rdescription = "";
            string data = "";


            try
            {
                if (action == "1")
                {
                    data = submitToSAP(strprojectname, methodname, inputForGetMethod, inputInJsonFormat, systemId).GetAwaiter().GetResult();
                }
                else if (action == "2")
                {
                    data = submitToSAP1(strprojectname, methodname, inputForGetMethod, inputInJsonFormat, systemId).GetAwaiter().GetResult();
                }

                rstatus = 1;
                rdescription = "success";

            }
            catch (Exception e)
            {
                rstatus = 0;
                rdescription = e.ToString();
                data = "";
            }

            res.rstatus = rstatus;
            res.rdescription = rdescription;
            res.data = data;
            return res;
        }

        

        private Task<String> submitToSAP(string strprojectname, string methodname, string inputForGetMethod, string inputInJsonFormat, string systemid = "ECD" )
        {

            CookieContainer cookieContainer = new CookieContainer();
            string csrfToken;

            structConnBasic connbasic = getConnBasic(strprojectname, systemid);
            var userName = connbasic.username;
            var passwd = connbasic.password;


            String url = "";
            url = connbasic.url + "/" + methodname;
           
            var authToken = System.Text.Encoding.ASCII.GetBytes($"{userName}:{passwd}");

            Uri uriForGet = new Uri(url + inputForGetMethod);

            Uri uriForPost = new Uri(url);

            var request = (HttpWebRequest)WebRequest.Create(uriForGet);


            request.Method = WebRequestMethods.Http.Get;


            request.ContentType = "application/json";
            request.Accept = "application/json";

            request.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(authToken));

            // request.Credentials = Credentials;
            request.CookieContainer = cookieContainer;
            request.Headers["x-csrf-token"] = "Fetch";
            var responseget = (HttpWebResponse)request.GetResponse();


            request.ServicePoint.CloseConnectionGroup(request.ConnectionGroupName);
            request = null;

            csrfToken = responseget.Headers.Get("x-csrf-token");

            HttpWebRequest webRequest1 = (HttpWebRequest)WebRequest.Create(uriForPost);
            webRequest1.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(authToken));

           
            webRequest1.Method = WebRequestMethods.Http.Post;

            webRequest1.Headers.Add("x-csrf-token", csrfToken);

            webRequest1.CookieContainer = cookieContainer;

            webRequest1.ContentType = "application/json";
            webRequest1.Accept = "application/json";


            //postData = Newtonsoft.Json.JsonConvert.SerializeObject(input);
            webRequest1.ContentLength = inputInJsonFormat.Length;
            webRequest1.SendChunked = true;


            StreamWriter requestStream = new StreamWriter(webRequest1.GetRequestStream());
            requestStream.Write(inputInJsonFormat);
            requestStream.Flush();
            requestStream.Close();
            HttpWebResponse responsestr;/* TODO Change to default(_) if this is not a reference type */;
            StreamReader responseString = null;
            try
            {
                responsestr = (HttpWebResponse)webRequest1.GetResponse();
                responseString = new StreamReader(responsestr.GetResponseStream());

                webRequest1.ServicePoint.CloseConnectionGroup(webRequest1.ConnectionGroupName);
                webRequest1 = null;
                return Task.FromResult(responseString.ReadToEnd());
            }
            catch (Exception e)
            {
                return Task.FromResult(e.ToString());
            }
        }


        private Task<String> submitToSAP1(string strprojectname, string methodname, string inputForGetMethod, string inputInJsonFormat, string systemid = "ECD")
        {

            CookieContainer cookieContainer = new CookieContainer();
            string csrfToken;

            structConnBasic connbasic = getConnBasic(strprojectname, systemid);
            var userName = connbasic.username;
            var passwd = connbasic.password;


            String url = "";
            String purl = "";
            url = connbasic.url;
            purl = connbasic.url + "/" + methodname;

            var authToken = System.Text.Encoding.ASCII.GetBytes($"{userName}:{passwd}");

            Uri uriForGet = new Uri(url);

            Uri uriForPost = new Uri(purl + inputForGetMethod);

            var request = (HttpWebRequest)WebRequest.Create(uriForGet);


            request.Method = WebRequestMethods.Http.Get;


            request.ContentType = "application/json";
            request.Accept = "application/json";

            request.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(authToken));

            // request.Credentials = Credentials;
            request.CookieContainer = cookieContainer;
            request.Headers["x-csrf-token"] = "Fetch";
            var responseget = (HttpWebResponse)request.GetResponse();


            request.ServicePoint.CloseConnectionGroup(request.ConnectionGroupName);
            request = null;

            csrfToken = responseget.Headers.Get("x-csrf-token");

            HttpWebRequest webRequest1 = (HttpWebRequest)WebRequest.Create(uriForPost);
            webRequest1.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(authToken));


            webRequest1.Method = WebRequestMethods.Http.Post;

            webRequest1.Headers.Add("x-csrf-token", csrfToken);

            webRequest1.CookieContainer = cookieContainer;

            webRequest1.ContentType = "application/json";
            webRequest1.Accept = "application/json";


            //postData = Newtonsoft.Json.JsonConvert.SerializeObject(input);
            webRequest1.ContentLength = inputInJsonFormat.Length;
            webRequest1.SendChunked = true;


            StreamWriter requestStream = new StreamWriter(webRequest1.GetRequestStream());
            requestStream.Write(inputInJsonFormat);
            requestStream.Flush();
            requestStream.Close();
            HttpWebResponse responsestr;/* TODO Change to default(_) if this is not a reference type */;
            StreamReader responseString = null;

            try
            {
                responsestr = (HttpWebResponse)webRequest1.GetResponse();
                responseString = new StreamReader(responsestr.GetResponseStream());

                webRequest1.ServicePoint.CloseConnectionGroup(webRequest1.ConnectionGroupName);
                webRequest1 = null;
                return Task.FromResult(responseString.ReadToEnd());
            }
            catch (Exception e)
            {
                return Task.FromResult(e.ToString());
            }

        }


        private Task<String> readdetailsbygetmethod(string strprojectname, string methodname, string inputForGetMethod, string inputInJsonFormat, string systemid = "ECD")
        {

            CookieContainer cookieContainer = new CookieContainer();
            string csrfToken;

            structConnBasic connbasic = getConnBasic(strprojectname, systemid);
            var userName = connbasic.username;
            var passwd = connbasic.password;


            String url = "";
            url = connbasic.url + "/" + methodname;

            var authToken = System.Text.Encoding.ASCII.GetBytes($"{userName}:{passwd}");

            Uri uriForGet = new Uri(url + inputForGetMethod);


            var request = (HttpWebRequest)WebRequest.Create(uriForGet);


            request.Method = WebRequestMethods.Http.Get;


                             request.ContentType = "application/json";
            request.Accept = "application/json";

            request.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(authToken));

            // request.Credentials = Credentials;
            request.CookieContainer = cookieContainer;
           //  request.Headers["x-csrf-token"] = "Fetch";
            var responseget = (HttpWebResponse)request.GetResponse();

           //csrfToken = responseget.Headers.Get("x-csrf-token");

           // var responseget = (HttpWebResponse)request.GetResponse();

            StreamReader responseString = null;


            try
            {
                // responsestr = (HttpWebResponse)request.GetResponse();
                responseString = new StreamReader(responseget.GetResponseStream());
                return Task.FromResult(responseString.ReadToEnd());
            }
            catch (Exception e)
            {

                return Task.FromResult(e.ToString());

            }

        }
    }
}
