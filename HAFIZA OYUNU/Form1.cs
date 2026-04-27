namespace HAFIZA_OYUNU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random rastgele = new Random();
        int sure = 5;

        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
            button1.Enabled = false;
            timer1.Start();

            int sayi1, sayi2, sayi3, sayi4, sayi5, sayi6, sayi7, sayi8, sayi9, sayi10, sayi11, sayi12;

            sayi1 = rastgele.Next(0, 50);
            sayi2 = rastgele.Next(0, 50);
            sayi3 = rastgele.Next(0, 50);
            sayi4 = rastgele.Next(0, 50);
            sayi5 = rastgele.Next(0, 50);
            sayi6 = rastgele.Next(0, 50);
            sayi7 = rastgele.Next(0, 50);
            sayi8 = rastgele.Next(0, 50);
            sayi9 = rastgele.Next(0, 50);
            sayi10 = rastgele.Next(0, 50);
            sayi11 = rastgele.Next(0, 50);
            sayi12 = rastgele.Next(0, 50);

            label1.Text = sayi1.ToString();
            label2.Text = sayi2.ToString();
            label3.Text = sayi3.ToString();
            label4.Text = sayi4.ToString();
            label5.Text = sayi5.ToString();
            label6.Text = sayi6.ToString();
            label7.Text = sayi7.ToString();
            label8.Text = sayi8.ToString();
            label9.Text = sayi9.ToString();
            label10.Text = sayi10.ToString();
            label11.Text = sayi11.ToString();
            label12.Text = sayi12.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (label1.Text == textBox1.Text && label2.Text == textBox2.Text && label3.Text == textBox3.Text && label4.Text == textBox4.Text && label5.Text == textBox5.Text && label6.Text == textBox6.Text && label7.Text == textBox7.Text && label8.Text == textBox8.Text && label9.Text == textBox9.Text && label10.Text == textBox10.Text && label11.Text == textBox11.Text && label12.Text == textBox12.Text)
            {
                MessageBox.Show("Tebrikler, oyunu kazandýn. Hafýzan çok kuvvetli..!");
            }
            else
            {
                MessageBox.Show("Üzgünüm ama kaybettin. Daha fazla ceviz yemelisin..!");
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sure--;
            label13.Text = sure.ToString();
            if (sure == 0)
            {
                timer1.Stop();
                sure = 5;
                groupBox1.Visible = false;
                button3.Enabled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
            timer1.Start();
            button3.Enabled = false;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
        }
    }
}
