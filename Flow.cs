using System;
using System.ServiceModel.Syndication;
using System.Xml;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using Model;
using System.Windows.Forms;

namespace DAL
{
    public class Flow : IConnectivity
    {
        protected string replaceIfNull(string str)
        {
            return str == null ? "" : str;
        }

        public bool canConnect()
        {
            HttpResponseMessage httpResp;
            HttpClient client = new HttpClient();
            httpResp = client.GetAsync("https://www.google.com").Result;
            bool connectable = httpResp.StatusCode == HttpStatusCode.OK;

            if(!connectable)
            {
                MessageBox.Show("Kunde inte koppla sig till internet!");
            }

            return connectable;
        }

        public async virtual Task<FlowModel> getFlow(string url)
        {
            FlowModel flowmodel = null;
            try
            {
                SyndicationFeed syndFeed = null;

                await Task.Run(() =>
                {
                    XmlReader reader = XmlReader.Create(url);
                    syndFeed = SyndicationFeed.Load(reader);
                });

                flowmodel = new FlowModel();
                flowmodel.Title = syndFeed.Title.Text;
                flowmodel.Description = syndFeed.Description.Text;

                string[] authors = new string[syndFeed.Authors.Count];
                for (int i = 0; i < authors.Length; i++)
                {
                    authors[i] = syndFeed.Authors[i].Name;
                }

                flowmodel.Author = string.Join(", ", authors);
            }
            catch (Exception err) 
            {
                MessageBox.Show("Misslyckades försök igen senare!");
                Console.WriteLine(err.Message);    
            }

            return flowmodel;
        }
    }
}
