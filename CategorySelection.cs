using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BL;

namespace Poddprojekt_Grupp12
{
    public partial class CategorySelection : Form
    {
        private List<int> ids = new List<int>();
        private CategoryFrame catFrame;

        public CategorySelection(CategoryFrame catframe, int id)
        {
            InitializeComponent();
            this.catFrame = catframe;

            selectionContainer.Controls.Clear();
            RequestSQLResult reqSQL = new RequestSQLResult (
                "SELECT id, name FROM rssflow ORDER BY name ASC"
            );
            
            reqSQL.successful((List<List<string>> rows) => {
                int index = 0;
                foreach (List<string> row in rows)
                {
                    CheckBox checkBox = new CheckBox();
                    checkBox.AutoSize = true;
                    checkBox.Location = new System.Drawing.Point(13, 15 + index * 25);
                    checkBox.Name = $"checkBox{row[0]}";
                    checkBox.Size = new System.Drawing.Size(32, 17);
                    checkBox.TabIndex = 0;
                    checkBox.Text = row[1];
                    checkBox.UseVisualStyleBackColor = true;
                    checkBox.CheckedChanged += new EventHandler((object sender, EventArgs e) =>
                    {
                        ids.Remove(Convert.ToInt32(row[0]));
                        if(checkBox.Checked)
                        {
                            ids.Add(Convert.ToInt32(row[0]));
                        }
                    });
                    selectionContainer.Controls.Add(checkBox);
                    index++;
                }
            });

            reqSQL.failed(() =>
            {
                MessageBox.Show("Kunde inte hämta flödden försök igen senare!");
                this.Close();
            });

            Program.handler.SendRequest(reqSQL);

            RequestSQLResult reqSQLconnections = new RequestSQLResult(
                $"SELECT rssflowId FROM rsscategorying WHERE categoryId = {id}"
            );

            reqSQLconnections.successful((List<List<string>> rows) => {
                foreach (List<string> row in rows)
                {
                    Control[] controlBoxes =
                        selectionContainer.Controls.Find($"checkBox{row[0]}", true);

                    CheckBox[] checkBoxes =
                        (from box in controlBoxes
                        where box is CheckBox
                        select (CheckBox)box).ToArray();

                    foreach(CheckBox box in checkBoxes)
                    {
                        box.Checked = true;
                    }
                }
            });

            reqSQLconnections.failed(() =>
            {
                MessageBox.Show("Kunde inte hämta flödden försök igen senare!");
                this.Close();
            });

            Program.handler.SendRequest(reqSQLconnections);
        }

        private void DoneButton_Click(object sender, EventArgs e)
        {
            catFrame.setSelectedCategories(ids);
            this.Close();
        }
    }
}
