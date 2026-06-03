using System;
using System.ServiceModel.Syndication;
using System.Xml;
using System.Threading.Tasks;
using Model;
using System.Net.Http;
using System.IO;
using System.Net;

namespace DAL
{
    public class PoddFlow : Flow
    {
        public async override Task<FlowModel> getFlow(string url)
        {
            FlowModel flowmodel = null;
            try
            {
                SyndicationFeed syndFeed = null;

                HttpClientHandler handler = new HttpClientHandler();
                handler.UseCookies = true;
                handler.CookieContainer = new CookieContainer();
                HttpClient httpClient = new HttpClient(handler);
                httpClient.Timeout = new TimeSpan(0, 0, 3);

                try 
                {
                    string rssContent = await httpClient.GetStringAsync(url);
                    XmlReader reader = XmlReader.Create(new StringReader(rssContent));
                    syndFeed = SyndicationFeed.Load(reader);
                }
                catch (Exception err)
                {
                    Console.WriteLine(err);
                }

                if(syndFeed == null)
                {
                    return null;
                }

                flowmodel = new FlowModel();
                flowmodel.Title = syndFeed.Title.Text;
                flowmodel.Description = syndFeed.Description.Text;

                string[] authors = new string[syndFeed.Authors.Count];
                for (int i = 0; i < authors.Length; i++) 
                {
                    authors[i] = syndFeed.Authors[i].Name;
                }

                flowmodel.Author = string.Join(", ", authors);

                foreach(SyndicationItem item in syndFeed.Items)
                {
                    Episode eposide = new Episode();

                    if (item.Title != null)
                    {
                        eposide.Title = item.Title.Text;
                    }

                    if (item.Summary != null)
                    {
                        eposide.Description = item.Summary.Text;
                    }

                    if (item.PublishDate != null)
                    {
                        eposide.PublicationDate = item.PublishDate.Date;
                    }
                    flowmodel.Episodes.Add(eposide);
                }

            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }
            return flowmodel;
        }
    }
}
