using System.Windows.Forms;
using BL;
using System;
using Model;
using System.Collections.Generic;
using System.Drawing;
using System.Timers;

namespace Poddprojekt_Grupp12
{
    public partial class Form1 : Form
    {
        private Episode currentEpisode;
        private FlowModel currentFlow;
        private Label selectedFlow = null, selectedCategori = null, selectedEpisode = null;
        private Color OldselectedFlowColor, OldselectedCategoriColor, OldselectedEpisodeColor;
        private System.Timers.Timer timer = null;

        public Form1()
        {
            InitializeComponent();
            if(!Program.handler.allWorking())
            {
                Environment.Exit(1);
            }

            updateFlowTable();
            updateCategoryTable();
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            update();
        }

        private void UpdateIntervalButton_Click(object sender, EventArgs e)
        {
            if(timer == null)
            {
                TimerFrame timerFrame = new TimerFrame(this);
                timerFrame.Show();
            }
            else
            {
                MessageBox.Show("Det finns redan en timmer!");
            }
        }

        private void RemoveUpdateIntervalButton_Click(object sender, EventArgs e)
        {
            if(timer != null)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
                TimerLabel.Text = "";
                MessageBox.Show("Interval updatering klocka avslutades!");
            }
            else
            {
                MessageBox.Show("Interval updatering klocka finns inte!");
            }
        }

        public void setTimer(int ms)
        {
            int[] timeSpansInt =
            {
                86400000, // dagar
                3600000, // timmar
                60000, // minuter
                1000, // sekunder
            };

            string[] timeSpansStr =
            {
                "dagar",
                "timmer",
                "minuter",
                "sekunder"
            };

            int timeInt = ms;
            string updateString = "Updaterar Varje ";

            int index = 0;
            foreach(int timespan in timeSpansInt)
            {
                if(timeInt / timespan > 0)
                {
                    updateString += (timeInt / timespan) + " " + timeSpansStr[index]+" ";
                    timeInt %= timespan;
                }
                index++;
            }

            if(timeInt > 0)
            {
                updateString += timeInt + " millisekunder";
            }

            TimerLabel.Text = updateString;

            timer = new System.Timers.Timer(ms);
            timer.Elapsed += (object sender, ElapsedEventArgs e) =>
            {
                Invoke(new Action(() => { update(); }));
            };
            timer.Start();
        }

        private void update()
        {
            if (selectedCategori != null)
            {
                int id = Convert.ToInt32(selectedCategori.Name.Substring(5));
                updateFlowTable($"SELECT * FROM rssflow WHERE id IN (SELECT rssflowId FROM rsscategorying WHERE categoryId = {id}) ORDER BY name ASC;");
                updateCategoryTable();
            }
            else
            {
                updateFlowTable();
                updateCategoryTable();
            }

            updateEpisodeTable(currentFlow);
            if (selectedFlow == null)
            {
                selectedEpisode = null;
                currentFlow = null;
                currentEpisode = null;
            }
            selectionReminder();
        }

        private void SortByCategoryButton_Click(object sender, EventArgs e)
        {
            if (selectedCategori == null)
            {
                updateFlowTable();
                selectionReminder();

                if(selectedFlow == null)
                {
                    selectedEpisode = null;
                    currentFlow = null;
                    currentEpisode = null;
                    updateEpisodeTable(null);
                }
                return;
            }

            int id = Convert.ToInt32(selectedCategori.Name.Substring(5));
            updateFlowTable($"SELECT * FROM rssflow WHERE id IN (SELECT rssflowId FROM rsscategorying WHERE categoryId = {id}) ORDER BY name ASC;");
            selectionReminder();

            if (selectedFlow == null)
            {
                selectedEpisode = null;
                currentFlow = null;
                currentEpisode = null;
                updateEpisodeTable(null);
            }
        }

        private void GetFlowButton_Click(object sender, EventArgs e)
        {
            if (currentFlow != null) {
                EpisodeDisplay epiForm = new EpisodeDisplay(currentFlow, currentEpisode);
                epiForm.Show();
            }
        }

        private void RemoveFlowButton_Click(object sender, EventArgs e)
        {
            if(selectedFlow != null)
            {
                int id = Convert.ToInt32(selectedFlow.Name.Substring(5));

                DialogResult result = MessageBox.Show(
                    $"Är du säker på att du vill ta bort {selectedFlow.Text}?",
                    "Ta bort",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    return;
                }

                RequestSQLVoid reqVoid = new RequestSQLVoid(
                    $"DELETE FROM rsscategorying WHERE rssflowId = {id};",
                    $"DELETE FROM rssflow WHERE id = {id};"
                );

                reqVoid.successful(() =>
                {
                    updateFlowTable();
                });

                reqVoid.failed(() =>
                {
                    MessageBox.Show("Kunde inte ta bort flödde tryck OK för att försöka igen!");
                    Program.handler.SendRequest(reqVoid);
                });

                Program.handler.SendRequest(reqVoid);
                selectedFlow = null;
            }
            else
            {
                MessageBox.Show("Ingen Flödde har valts!");
            }
        }

        private void RemoveCategoryButton_Click(object sender, EventArgs e)
        {
            if(selectedCategori != null)
            {
                int id = Convert.ToInt32(selectedCategori.Name.Substring(5));

                DialogResult result = MessageBox.Show(
                    $"Är du säker på att du vill ta bort {selectedCategori.Text}?", 
                    "Ta bort", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question
                );

                if(result == DialogResult.No)
                {
                    return;
                }

                RequestSQLVoid reqVoid = new RequestSQLVoid(
                    $"DELETE FROM rsscategorying WHERE categoryId = {id};",
                    $"DELETE FROM category WHERE id = {id};"
                );

                reqVoid.successful(() =>
                {
                    updateCategoryTable();
                });

                reqVoid.failed(() =>
                {
                    MessageBox.Show("Kunde inte ta bort kategori tryck OK för att försöka igen!");
                    Program.handler.SendRequest(reqVoid);
                });

                Program.handler.SendRequest(reqVoid);
                selectedCategori = null;
            }
            else
            {
                MessageBox.Show("Ingen Kategori har valts!");
            }
        }

        private void AddFlowButton_Click(object sender, EventArgs e)
        {
            FlowFrame flowFrame = new FlowFrame();
            flowFrame.Show();
        }
        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
            CategoryFrame categoryFrame = new CategoryFrame();
            categoryFrame.Show();
        }

        private void ChangeFlowButton_Click(object sender, EventArgs e)
        {
            if(selectedFlow != null)
            {
                int id = Convert.ToInt32(selectedFlow.Name.Substring(5));
                FlowFrame flowFrame = new FlowFrame(id);
                flowFrame.Show();
            } 
            else
            {
                MessageBox.Show("Inget flödde har valts!");
            }
        }

        private void ChangeCategoryButton_Click(object sender, EventArgs e)
        {
            if(selectedCategori != null)
            {
                int id = Convert.ToInt32(selectedCategori.Name.Substring(5));
                CategoryFrame categoryFrame = new CategoryFrame(id);
                categoryFrame.Show();
            }
            else
            {
                MessageBox.Show("Inget kategori har valts!");
            }
        }

        private void selectionReminder()
        {
            if(selectedFlow != null)
            {
                Control[] names = Controls.Find(selectedFlow.Name, true);
                selectedFlow.BackColor = OldselectedFlowColor;

                if (names.Length > 0)
                {
                    Label labelFound = (Label)names[0];
                    selectedFlow.BackColor = OldselectedFlowColor;
                    OldselectedFlowColor = labelFound.BackColor;
                    selectedFlow = labelFound;
                    selectedFlow.BackColor = Color.LightBlue;
                }
                else
                {
                    selectedFlow = null;
                }
            }

            if(selectedCategori != null)
            {
                Control[] name = Controls.Find(selectedCategori.Name, true);
                selectedCategori.BackColor = OldselectedCategoriColor;

                if (name.Length > 0)
                {
                    Label labelFound = (Label)name[0];
                    OldselectedCategoriColor = labelFound.BackColor;
                    selectedCategori = labelFound;
                    selectedCategori.BackColor = Color.LightBlue;
                }
                else
                {
                    selectedCategori = null;
                }
            }

            if(selectedEpisode != null)
            {
                Control[] name = Controls.Find(selectedEpisode.Name, true);
                selectedEpisode.BackColor = OldselectedEpisodeColor;

                if (name.Length > 0)
                {
                    Label labelFound = (Label)name[0];
                    OldselectedEpisodeColor = labelFound.BackColor;
                    selectedEpisode = labelFound;
                    selectedEpisode.BackColor = Color.LightBlue;
                }
                else
                {
                    selectedEpisode = null;
                    currentEpisode = null;
                }
            }
        }

        private void updateFlowTable() {

            updateFlowTable("SELECT * FROM rssflow ORDER BY name ASC");
        }

        private void updateFlowTable(string sql)
        {
            FlowTable.SuspendLayout();
            FlowTable.Controls.Clear();
            FlowTable.RowCount = 1;
            FlowTable.ResumeLayout();

            RequestSQLResult reqSQLFlow = new RequestSQLResult(sql);

            reqSQLFlow.successful((List<List<string>> rows) =>
            {
                FlowTable.SuspendLayout();
                foreach (List<string> row in rows)
                {
                    Label label = new Label();
                    label.Font = new Font(label.Font.FontFamily, 14f);
                    label.BackColor = FlowTable.RowCount % 2 == 1 ? Color.White : Color.LightGray;
                    label.Text = row[1];
                    label.Dock = DockStyle.Fill;
                    label.Name = $"label{row[0]}";
                    label.Cursor = Cursors.Hand;

                    label.Click += new EventHandler((object sender, EventArgs e) =>
                    {
                        if (label == selectedFlow)
                        {
                            selectedFlow = null;
                            updateEpisodeTable(null);
                            label.BackColor = OldselectedFlowColor;
                            return;
                        }

                        if (selectedFlow != null)
                        {
                            selectedFlow.BackColor = OldselectedFlowColor;
                        }

                        selectedFlow = label;
                        OldselectedFlowColor = label.BackColor;
                        selectedFlow.BackColor = Color.LightBlue;

                        RequestFlow reqFlow = new RequestFlow(row[2]);

                        reqFlow.successful((FlowModel model) =>
                        {
                            currentFlow = model;
                            updateEpisodeTable(currentFlow);
                        });

                        reqFlow.failed(() =>
                        {
                            MessageBox.Show("Kunde inte hämta flödde försök igen senare!");
                        });

                        Program.handler.SendRequest(reqFlow);
                    });

                    Size preferredSize = TextRenderer.MeasureText(label.Text, label.Font);
                    int labelHeight = preferredSize.Height;

                    FlowTable.RowStyles.Insert(FlowTable.RowCount - 1,
                            new RowStyle(SizeType.AutoSize));

                    FlowTable.Controls.Add(label, 0, FlowTable.RowCount);
                    FlowTable.RowCount++;
                }
                FlowTable.RowStyles.Insert(FlowTable.RowCount - 1,
                        new RowStyle(SizeType.AutoSize));

                FlowTable.Size = new Size(298, Math.Max(298, 25 * FlowTable.RowCount - 1));
                FlowTable.Controls.Add(new Label(), 0, FlowTable.RowCount);
                FlowTable.ResumeLayout();
            });

            reqSQLFlow.failed(() =>
            {
                Program.handler.SendRequest(reqSQLFlow);
            });

            Program.handler.SendRequest(reqSQLFlow);
        }

        public void updateCategoryTable()
        {
            CategoryTable.SuspendLayout();
            CategoryTable.Controls.Clear();
            CategoryTable.RowCount = 1;
            CategoryTable.ResumeLayout();

            RequestSQLResult reqSQLCategory = new RequestSQLResult(
                "SELECT * FROM category ORDER BY name DESC"
            );

            reqSQLCategory.successful((List<List<string>> rows) =>
            {

                CategoryTable.SuspendLayout();

                foreach (List<string> row in rows)
                {
                    Label label = new Label();
                    label.Font = new Font(label.Font.FontFamily, 14f);
                    label.BackColor = CategoryTable.RowCount % 2 == 1 ? Color.White : Color.LightGray;
                    label.Text = row[1];
                    label.Dock = DockStyle.Fill;
                    label.Name = $"label{row[0]}";
                    label.Cursor = Cursors.Hand;

                    label.Click += new EventHandler((object sender, EventArgs e) =>
                    {
                        if (label == selectedCategori)
                        {
                            selectedCategori = null;
                            label.BackColor = OldselectedCategoriColor;
                            return;
                        }

                        if (selectedCategori != null)
                        {
                            selectedCategori.BackColor = OldselectedCategoriColor;
                        }
                        selectedCategori = label;
                        OldselectedCategoriColor = label.BackColor;
                        selectedCategori.BackColor = Color.LightBlue;
                    });

                    CategoryTable.RowStyles.Insert(CategoryTable.RowCount - 1,
                            new RowStyle(SizeType.AutoSize));

                    CategoryTable.Controls.Add(label, 0, CategoryTable.RowCount);
                    CategoryTable.RowCount++;
                }
                CategoryTable.RowStyles.Insert(CategoryTable.RowCount - 1,
                        new RowStyle(SizeType.AutoSize));

                CategoryTable.Size = new Size(396, Math.Max(370, 25 * CategoryTable.RowCount - 1));
                CategoryTable.Controls.Add(new Label(), 0, CategoryTable.RowCount);
                CategoryTable.ResumeLayout();
            });

            reqSQLCategory.failed(() =>
            {
                Program.handler.SendRequest(reqSQLCategory);
            });

            Program.handler.SendRequest(reqSQLCategory);
        }

        public void updateEpisodeTable(FlowModel flowmodel)
        {
            EpisodeTable.SuspendLayout();
            EpisodeTable.Controls.Clear();
            EpisodeTable.RowCount = 1;
            EpisodeTable.ResumeLayout();

            if(flowmodel == null || flowmodel.Episodes.Count == 0)
            {
                return;
            }

            EpisodeTable.SuspendLayout();
            foreach (Episode epi in flowmodel.Episodes)
            {
                Label label = new Label();
                label.Font = new Font(label.Font.FontFamily, 14f);
                label.BackColor = EpisodeTable.RowCount % 2 == 1 ? Color.White : Color.LightGray;
                label.Text = epi.Title;
                label.Dock = DockStyle.Fill;
                label.Name = $"label{epi.Title}";
                label.Cursor = Cursors.Hand;

                label.Click += new EventHandler((object sender, EventArgs e) =>
                {
                    if (label == selectedEpisode)
                    {
                        currentEpisode = null;
                        currentFlow = null;
                        selectedEpisode = null;
                        label.BackColor = OldselectedEpisodeColor;
                        return;
                    }

                    if (selectedEpisode != null)
                    {
                        selectedEpisode.BackColor = OldselectedEpisodeColor;
                    }
                    selectedEpisode = label;
                    OldselectedEpisodeColor = label.BackColor;
                    selectedEpisode.BackColor = Color.LightBlue;
                    currentEpisode = epi;
                    currentFlow = flowmodel;
                });

                EpisodeTable.RowStyles.Insert(EpisodeTable.RowCount - 1,
                        new RowStyle(SizeType.AutoSize));

                EpisodeTable.Controls.Add(label, 0, EpisodeTable.RowCount);
                EpisodeTable.RowCount++;
            }
            EpisodeTable.RowStyles.Insert(EpisodeTable.RowCount - 1,
                    new RowStyle(SizeType.AutoSize));

            EpisodeTable.Size = new Size(396, Math.Max(370, 25 * EpisodeTable.RowCount - 1));
            EpisodeTable.Controls.Add(new Label(), 0, EpisodeTable.RowCount);
            EpisodeTable.ResumeLayout();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}