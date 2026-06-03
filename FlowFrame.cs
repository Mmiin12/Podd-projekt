using BL;
using Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Poddprojekt_Grupp12
{
    public partial class FlowFrame : Form
    {
        private int id = 0;
        private bool change = false;

        public FlowFrame()
        {
            InitializeComponent();
            Title.Text = "Lägg Till Flöde";
            change = false;
        }

        public FlowFrame(int id)
        {
            InitializeComponent();

            RequestSQLResult reqSQL = new RequestSQLResult(
                $"SELECT name, url FROM rssflow WHERE id = {id}"
            );

            reqSQL.successful((List<List<string>> rows) =>
            {
                NameInput.Text = rows[0][0];
                URLinput.Text = rows[0][1];
            });

            reqSQL.failed(() =>
            {
                MessageBox.Show("Kunde inte hämta flödde försök igen senare!");
                this.Close();
            });

            Program.handler.SendRequest(reqSQL);

            change = true;
            Title.Text = "Ändra Flöde";
            this.id = id;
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
                if (URLinput.Text.Length > 99)
                {
                    throw new ValidateClass("URL:en får inte va längre än 99 karaktärer!");
                }
                if (!ValidateClass.regex(URLinput.Text, @"\b(?:https?|ftp|www|feed|data):\/\/[-A-Za-z0-9+&@#/%=~_|$?!:,.]*[A-Za-z0-9+&@#/%=~_|$]"))
                {
                    throw new ValidateClass("URL är inte en giltig länk!");
                }

                RequestSQLResult reqSQLAlreadyName = new RequestSQLResult(
                    $"SELECT name FROM rssflow WHERE name = '{NameInput.Text}' AND NOT id = {id}"
                );

                reqSQLAlreadyName.successful((List<List<string>> rowsName) =>
                {
                    try
                    {
                        if(rowsName.Count > 0)
                        {
                            throw new ValidateClass("Namnet används redan!");
                        }

                        RequestSQLResult reqSQLAlreadyURL = new RequestSQLResult(
                            $"SELECT url FROM rssflow WHERE url = '{URLinput.Text}' AND NOT id = {id}"
                        );

                        reqSQLAlreadyURL.successful((List<List<string>> rowsURL) =>
                        {
                            try
                            {
                                if (rowsURL.Count > 0)
                                {
                                    throw new ValidateClass("URL:et används redan!");
                                }

                                RequestFlow reqFlow = new RequestFlow(URLinput.Text);
                                reqFlow.failed(() =>
                                {
                                    try
                                    {
                                        throw new ValidateClass("Applikation kan inte hämta flöddet från denna länk försök med en annan!");
                                    }
                                    catch(ValidateClass err)
                                    {

                                    }
                                });

                                reqFlow.successful((FlowModel flowModel) => {
                                    if (change)
                                    {
                                        RequestSQLVoid reqSQL = new RequestSQLVoid(
                                            $"UPDATE rssflow " +
                                            $"SET name = '{NameInput.Text}', url = '{URLinput.Text}' " +
                                            $"WHERE id = {id}"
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
                                        RequestSQLVoid reqSQL = new RequestSQLVoid(
                                            $"INSERT INTO rssflow(name, url) VALUES('{NameInput.Text}','{URLinput.Text}')"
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
                                });

                                Program.handler.SendRequest(reqFlow);
                            }
                            catch (ValidateClass err)
                            {

                            }
                        });

                        reqSQLAlreadyURL.failed(() =>
                        {
                            throw new ValidateClass("Kunde inte se om någon använde URL:en försök igen senare!");
                        });

                        Program.handler.SendRequest(reqSQLAlreadyURL);

                        
                    } catch (ValidateClass err)
                    {

                    }
                });

                Program.handler.SendRequest(reqSQLAlreadyName);
            }
            catch (ValidateClass err)
            {

            }
        }
    }
}