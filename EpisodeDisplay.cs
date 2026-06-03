using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Poddprojekt_Grupp12
{
    public partial class EpisodeDisplay : Form
    {
        public EpisodeDisplay(FlowModel flowmodel, Episode episode)
        {
            InitializeComponent();
            TitleLabel.Text = breakUpWords(flowmodel.Title, 400)+ 
                breakUpWords(episode.Title, 400);

            int labelHeight = TextRenderer.MeasureText(TitleLabel.Text, TitleLabel.Font).Height;

            string processedTxt =
                breakUpWords(flowmodel.Author, 400) + "\n\n" +
                breakUpWords(flowmodel.Description, 400) + "\n\n" +
                breakUpWords(episode.PublicationDate.ToString(), 400) + "\n\n" +
                breakUpWords(episode.Description, 400) + "\n\n";

            DescriptionLabel.Location = new Point(DescriptionLabel.Location.X,
                labelHeight);

            DescriptionLabel.Text = processedTxt;
        }

        private string breakUpWords(string s, int width)
        {
            string finished = "";

            Regex regexSpace = new Regex(@"\s");
            string[] brokenUp = regexSpace.Split(s);


            int index = 0;
            List<string> strings = new List<string>();
            strings.Add("");

            foreach(string str in brokenUp)
            {
                string temp = strings[index];
                Size size = TextRenderer.MeasureText(temp, TitleLabel.Font);

                if(size.Width > width)
                {
                    index++;
                    strings.Add("");
                }
                strings[index] += " "+str;
            }

            foreach(string str in strings)
            {
                finished += str + "\n";
            }

            return finished;
        }
    }
}
