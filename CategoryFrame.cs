using BL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Poddprojekt_Grupp12
{
    public partial class CategoryFrame : Form
    {
        private int id = 0;
        private List<int> flowToAdd = new List<int>();
        private bool change = false;

        public CategoryFrame()
        {
            InitializeComponent();

            Title.Text = "Lägg Till Kategori";
            change = false;
        }

        public CategoryFrame(int id)
        {
            InitializeComponent();

            RequestSQLResult reqSQL = new RequestSQLResult(
                $"SELECT name FROM category WHERE id = {id}"
            );

            reqSQL.successful((List<List<string>> rows) =>
            {
                NameInput.Text = rows[0][0];
                RequestSQLResult reqSQLconnections = new RequestSQLResult(
                    $"SELECT rssflowId FROM rsscategorying WHERE id = {id}"
                );

                reqSQLconnections.successful((List<List<string>> rowsCon) =>
                {
                    flowToAdd = (from idstr in rowsCon
                                 select int.Parse(idstr[0])).ToList();
                });

                reqSQLconnections.failed(() =>
                {
                    MessageBox.Show("Kunde inte hämta kategori försök igen senare!");
                    this.Close();
                });

                Program.handler.SendRequest(reqSQLconnections);
            });

            reqSQL.failed(() =>
            {
                MessageBox.Show("Kunde inte hämta kategori försök igen senare!");
                this.Close();
            });

            Program.handler.SendRequest(reqSQL);

            Title.Text = "Ändra Kategori";
            this.id = id;
            change = true;
        }

        private void categorizingButton_Click(object sender, EventArgs e)
        {
            CategorySelection categorySelection = new CategorySelection(this, id);
            categorySelection.Show();
        }

        public void setSelectedCategories(List<int> ids)
        {
            flowToAdd = ids;
        }

        private void DoneButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateClass.regex(NameInput.Text, "^[a-zA-ZÅÄÖåäö ]+$"))
                {
                    throw new ValidateClass("Namn måste endast ha bokstäver!");
                }
                if (NameInput.Text.Length > 99)
                {
                    throw new ValidateClass("Namn får inte va längre än 99 karaktärer!");
                }

                string existsSQL = "";
                if(change)
                {
                    existsSQL = $"AND NOT id = {id}";
                }

                RequestSQLResult reqSQLAlreadyName = new RequestSQLResult(
                    $"SELECT name FROM category WHERE name = '{NameInput.Text}' {existsSQL}"
                );

                reqSQLAlreadyName.successful((List<List<string>> rows) =>
                {
                    try
                    {
                        if (rows.Count > 0)
                        {
                            throw new ValidateClass("Namnet används redan!");
                        }

                        if (change)
                        {
                            string[] categorySQL = new string[flowToAdd.Count + 4];

                            categorySQL[0] = "SET foreign_key_checks = 0";
                            categorySQL[1] = $"UPDATE category " +
                                $"SET name = '{NameInput.Text}'" +
                                $"WHERE id = {id}";

                            categorySQL[2] = $"DELETE FROM rsscategorying WHERE categoryId = {id}";

                            int index = 3;
                            foreach (int Flowid in flowToAdd)
                            {
                                categorySQL[index++] = $"INSERT INTO rsscategorying VALUES({Flowid},{id})";
                                Console.WriteLine($"INSERT INTO rsscategorying VALUES({Flowid},{id})");
                            }
                            categorySQL[flowToAdd.Count + 3] = "SET foreign_key_checks = 1";


                            RequestSQLVoid reqSQL = new RequestSQLVoid(
                                categorySQL
                            );

                            reqSQL.successful(() =>
                            {
                                MessageBox.Show("Lyckades ändra!");
                                this.Close();
                            });

                            reqSQL.failed(() =>
                            {
                                Console.WriteLine(reqSQL.query[0]);
                                MessageBox.Show("Lyckades inte ändra försök igen senare!");
                            });
                            Program.handler.SendRequest(reqSQL);

                        }
                        if (!change)
                        {
                            string[] categorySQL = new string[flowToAdd.Count + 3];

                            categorySQL[0] = "SET foreign_key_checks = 0";
                            categorySQL[1] = $"INSERT INTO category(name) VALUES('{NameInput.Text}')";

                            int index = 2;
                            foreach (int Flowid in flowToAdd)
                            {
                                categorySQL[index++] = $"INSERT INTO rsscategorying VALUES({Flowid}," +
                                $"(SELECT id FROM category WHERE name = '{NameInput.Text}'))";
                            }
                            categorySQL[flowToAdd.Count + 2] = "SET foreign_key_checks = 1";


                            RequestSQLVoid reqSQL = new RequestSQLVoid(
                                categorySQL
                            );

                            reqSQL.successful(() =>
                            {
                                MessageBox.Show("Lyckades lägga till!");
                                this.Close();
                            });

                            reqSQL.failed(() =>
                            {
                                MessageBox.Show("Lyckades inte lägga till försök igen senare!");
                            });
                            Program.handler.SendRequest(reqSQL);
                        }
                    }
                    catch (Exception err)
                    {

                    }
                });

                reqSQLAlreadyName.failed(() =>
                {
                    throw new ValidateClass("Kunde inte se om någon använde namnet försök igen senare!");
                });

                Program.handler.SendRequest(reqSQLAlreadyName);
            }
            catch (ValidateClass err)
            {

            }
        }
    }
}
