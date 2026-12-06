using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://permaviat.ru/";
        public static List<News> News = new List<News>();
        public static System.Timers.Timer Timer;
        public static Stream file = File.Create("debug.txt");
        public static TextWriterTraceListener listner = new TextWriterTraceListener(file);

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(listner);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту обновления:");
            string timeupdate = Console.ReadLine();
            if (timeupdate != "")
                TimeUpdate = Convert.ToInt32(timeupdate);

            Console.WriteLine("Введите период:");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate*1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
        }

        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            AsyncGetContent();
        }

        public static async void AsyncGetContent()
        {
            string Content = await GetContent();
            ParseContent(Content);
        }
        public static async Task<string> GetContent()
        {
            try
            {
                Trace.WriteLine("Получение контента");
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using(HttpWebResponse response = (HttpWebResponse) await request.GetResponseAsync())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string content = await reader.ReadToEndAsync();
                        return content;
                    }
                }
            } catch(Exception ex)
            {
                return null;
            }
        } 
        public static void ParseContent(string content)
        {
            try
            {
                News.Clear();
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(content);
                var doc = htmlDocument.DocumentNode;

                var ListNews = doc.SelectNodes("//div[@class='news']");

                foreach(var item in ListNews)
                {
                    string name = item.SelectSingleNode(".//div[@class='header']")?.InnerText??"";
                    string desc = item.SelectSingleNode(".//div[@class='text']")?.InnerText?? "";
                    string date = item.SelectSingleNode(".//div[@class='date']")?.InnerText ?? "";
                    string src = item.SelectSingleNode(".//a[not(@class)]")?.GetAttributeValue("href", "") ?? "";
                    string srcimg = item.SelectSingleNode(".//div[@class='framed'")?.GetAttributeValue("style", "") ?? "";

                    DateTime dd = DateTime.Parse(date);

                    News nNew = new News(name, desc, dd, src, srcimg);

                    News.Add(nNew);
                }

            } catch(Exception ex)
            {

            }
        }
    }
}