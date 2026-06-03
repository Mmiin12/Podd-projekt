using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace DAL
{
    public class SQL : IConnectivity
    {
        private string connectionString;

        // skapar SQL kopplings sträng
        public SQL(string address, string database, string user, string password) {

            connectionString = 
                $@"Server = {address};" +
                $@"Database = {database};" +
                $@"User Id = {user};" +
                $@"Password = {password};";
        }

        public bool canConnect()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                con.Close();
            }
            catch (Exception err)
            {
                MessageBox.Show($"Kunde inte koppla sig till databasen: {err.Message}");
                return false;
            }
            return true;
        }


        // skickar query och returerar rader
        public async Task<List<List<string>>> QueryResult(string query) {

            List<List<string>> rows = new List<List<string>>();
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                await con.OpenAsync();

                if(con.State != System.Data.ConnectionState.Open)
                {
                    throw new Exception("Kunde inte kopplas till databasen");
                }

                MySqlCommand sqlcom = new MySqlCommand();
                sqlcom.Connection = con;
                sqlcom.CommandText = query;
                sqlcom.CommandType = System.Data.CommandType.Text;
                MySqlDataReader sqldr = (MySqlDataReader)await sqlcom.ExecuteReaderAsync();

                while (await sqldr.ReadAsync())
                {
                    List<string> row = new List<string>();
                    for (int i = 0; i < sqldr.FieldCount; i++) 
                    {
                        row.Add(sqldr.GetString(i));   
                    }
                    rows.Add(row);
                }

                con.Close();
            } catch (Exception err)
            {
            }

            return rows;
        }

        // skickar query men returerar inget
        public async Task<bool> QueryVoid(string query) {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                await con.OpenAsync();

                if (con.State != System.Data.ConnectionState.Open)
                {
                    throw new Exception("Kunde inte kopplas till databasen");
                }

                MySqlCommand sqlcom = new MySqlCommand(query, con);
                await sqlcom.ExecuteNonQueryAsync();

                con.Close();
            }
            catch (Exception err)
            {
                MessageBox.Show("Misslyckades försök igen senare!");
                Console.WriteLine(err);
                return false;
            }
            return true;
        }
    }
}
