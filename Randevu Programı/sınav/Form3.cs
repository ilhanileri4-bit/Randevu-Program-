using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sınav
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
                dataGridView1.Rows.Count + 1,
                comboBox1.Text,
                comboBox2.Text,
                dateTimePicker1.Text,
                textBox1.Text);




        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
           
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("ID", "ID");
                dataGridView1.Columns.Add("doktor", "doktor");
                dataGridView1.Columns.Add("hasta", "hasta");
                dataGridView1.Columns.Add("tarih", "tarih");
                Form1 form1 = new Form1();
                comboBox1.Items.Add(form1.textBox1.Text);
                Form2 form2 = new Form2();
                comboBox2.Items.Add(form2.textBox1.Text);
                
            }
            


        }
    }
}
