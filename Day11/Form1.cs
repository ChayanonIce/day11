using MySql.Data.MySqlClient;

namespace day11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (showlist.SelectedItem == null || showlist2.SelectedItem == null)
            {
                MessageBox.Show("กรุณาเลือก column ก่อน");
                return;
            }

            string connect_string = "Server=localhost;Database=db_cshape;User ID=root;Password=12345678;";

            using (MySqlConnection connection = new MySqlConnection(connect_string))
            {
                try
                {
                    connection.Open();

                    string getcolumn = showlist.SelectedItem.ToString();
                    string getcolumn2 = showlist2.SelectedItem.ToString();

                    string query_con = $"SELECT {getcolumn}, {getcolumn2} FROM db_persons";

                    MySqlCommand cmd = new MySqlCommand(query_con, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    string showtext = "";

                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            showtext += reader[i].ToString() + " ";
                        }
                        showtext += Environment.NewLine;
                    }

                    showresult.Text = showtext;

                    reader.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connect_string = "Server=localhost;Database=db_cshape;User ID=root;Password=12345678;";

            using (MySqlConnection connection = new MySqlConnection(connect_string))
            {
                try
                {
                    connection.Open();

                    string query_con = "SELECT * FROM db_persons";

                    MySqlCommand cmd = new MySqlCommand(query_con, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    string showtext = "";

                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            showtext += reader[i].ToString() + " ";
                        }
                        showtext += Environment.NewLine;
                    }

                    showresult.Text = showtext;

                    reader.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}