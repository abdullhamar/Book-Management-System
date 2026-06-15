using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Book_management_project
{
    public partial class Form2 : Form
    {
        SqlConnection con = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        List<String> list = new List<string>();
        public int state;
        public Form2()
        {
            InitializeComponent();
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bunifuThinButton22_Click(object sender, EventArgs e)
        {
            Form cat_add = new ADD_CAT();
            bunifuTransition1.ShowSync(cat_add);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
                cmd.Connection = con;
                con.Open();
                cmd.CommandText = "SELECT CAT FROM TBCAT";
                var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(Convert.ToString(rd[0]));
                }
                int i = 0;
                while (i < list.LongCount())
                {
                    comboBox1.Items.Add(list[i]);
                    i = i + 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void Form2_Activated(object sender, EventArgs e)
        {
           

        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            if (TXT_TATLE.Text == "" || TXT_AUTHER.Text == "" || TXT_PRICE.Text == "")
            {
                MessageBox.Show("اكمل معلومات الكتاب ! ");
            }
            else
            {
                if (state == 0)
                {
                    try
                    {
                        //insart
                        //for convert image to binery
                        MemoryStream ms = new MemoryStream();
                        cover.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        var _cover = ms.ToArray();

                        con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "INSERT INTO BOOKS (TATLE,AUTHER,PRICE,CAT,DATE,RATE,COVER) VALUES (@TATLE,@AUTHER,@PRICE,@CAT,@DATE,@RATE,@COVER)";
                        cmd.Parameters.AddWithValue("@TATLE", TXT_TATLE.Text);
                        cmd.Parameters.AddWithValue("@AUTHER", TXT_AUTHER.Text);
                        cmd.Parameters.AddWithValue("@PRICE", TXT_PRICE.Text);
                        cmd.Parameters.AddWithValue("@CAT", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@DATE", VALUE_DATE.Value);
                        cmd.Parameters.AddWithValue("@RATE", VALUE_RATE.Value);
                        cmd.Parameters.AddWithValue("@COVER", _cover);
                        cmd.ExecuteNonQuery();
                        cmd.Clone();
                        Form FormAdd = new FRM_DIADD();
                        FormAdd.Show();
                        this.Close();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                    }
                }
                else
                {
                    //edit
                    //for convert image to binery
                    MemoryStream ms = new MemoryStream();
                    cover.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    var _cover = ms.ToArray();

                    con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = "UPDATE  BOOKS SET TATLE=@TATLE,AUTHER=@AUTHER,PRICE=@PRICE,CAT=@CAT,DATE=@DATE,RATE=@RATE,COVER=@COVER WHERE ID=@ID";
                    cmd.Parameters.AddWithValue("@TATLE", TXT_TATLE.Text);
                    cmd.Parameters.AddWithValue("@AUTHER", TXT_AUTHER.Text);
                    cmd.Parameters.AddWithValue("@PRICE", TXT_PRICE.Text);
                    cmd.Parameters.AddWithValue("@CAT", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@DATE", VALUE_DATE.Value);
                    cmd.Parameters.AddWithValue("@RATE", VALUE_RATE.Value);
                    cmd.Parameters.AddWithValue("@COVER", _cover);
                    cmd.Parameters.AddWithValue("@ID", state);
                    cmd.ExecuteNonQuery();
                    cmd.Clone();
                    Form FormEDIT = new FRM_DIEDIT();
                    FormEDIT.Show();
                    this.Close();

                }
               
            }

            cmd.Parameters.Clear();   

               
          
           
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var dia = new OpenFileDialog();
            var result = dia.ShowDialog();
            if (result == DialogResult.OK)
            {
                cover.Image = Image.FromFile(dia.FileName);
            }
        }
    }
}
