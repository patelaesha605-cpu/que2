namespace que2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox2.Text, out double basicSalary))
            {
                double hra = basicSalary * 0.20;
                double da = basicSalary * 0.10;
                double grossSalary = basicSalary + hra + da;

                textBox3.Text = hra.ToString("N2");
                textBox4.Text = da.ToString("N2");
                textBox5.Text = grossSalary.ToString("N2");
            }
            else
            {
                MessageBox.Show("enter numeric value for Basic Salary.");
            }
        }
        }
    }

