namespace sınav
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("ID", "ID");
                dataGridView1.Columns.Add("Ad", "Ad");
                dataGridView1.Columns.Add("Soyad", "Soyad");
                dataGridView1.Columns.Add("Branş", "Branş");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
                dataGridView1.Rows.Count + 0,
                textBox1.Text,
                textBox2.Text,
                textBox3.Text
                 );
            Form3 form3 = new Form3();
            form3.comboBox1.Items.Add(textBox1.Text + " " + textBox2.Text + " " + textBox3.Text);
            form3.ShowDialog();




        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            Form2 form2 = new Form2();
            form2.ShowDialog();
            
        }
    }
}
