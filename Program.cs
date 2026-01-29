// See https://aka.ms/new-console-template for more information

using System;
using System.IO;
using System.Net;
using System.Text;

namespace Examples.System.Net
{
    public class WebRequestGetExample
    {
        public static void Main ()
        {

            Console.WriteLine("The current time is " + DateTime.Now);

            string url = "https://api.open-meteo.com/v1/forecast?latitude=53.5501&longitude=-113.4687&hourly=temperature_2m&timezone=auto";
            UTF8Encoding enc = new UTF8Encoding();

            WebRequest myReq = WebRequest.Create(url);
            WebResponse wr = myReq.GetResponse();
            Stream receiveStream = wr.GetResponseStream();
            StreamReader reader = new StreamReader(receiveStream, enc);
            string content = reader.ReadToEnd();

            Console.WriteLine(content);
            // Response.Write(content);
        }
    }
}