using LinkCrawler.Utils;
using LinkCrawler.Utils.Extensions;
using StructureMap;
using System;
using System.Net;
using LinkCrawler.Utils.Parsers;
using LinkCrawler.Utils.Settings;

namespace LinkCrawler
{
    class Program
    {
        static void Main(string[] args)
        {
            // GitHub and most other sites require TLS 1.2 or newer. .NET Framework
            // 4.5.2 does not enable TLS 1.2 by default, so HTTPS requests fail with
            // status code 0 unless we opt in here.
            ServicePointManager.SecurityProtocol |=
                SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;

            using (var container = Container.For<StructureMapRegistry>())
            {
                var linkCrawler = container.GetInstance<LinkCrawler>();
                if (args.Length > 0)
                {
                    string parsed;
                    var validUrlParser = new ValidUrlParser(new Settings());
                    var result = validUrlParser.Parse(args[0], out parsed);
                    if (result)
                    {
                        linkCrawler.BaseUrl = parsed;
                        linkCrawler.ValidUrlParser.BaseUrl = new Uri(parsed).RemoveSegments();
                    }
                }
                linkCrawler.Start();
                linkCrawler.WaitForCompletion();
            }
        }
    }
}
