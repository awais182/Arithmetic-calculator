namespace c__project1_arithmatic_operator
{
    public partial class Form1 : Form
    {
        int value1, value2;
        char sign;
        public Form1()
        {
            InitializeComponent();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "2";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "7";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            numberbox.Text = "";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            value1 = int.Parse(numberbox.Text);
            sign = '/';
            numberbox.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "1";

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "3";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "5";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "6";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "8";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "9";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            numberbox.Text = numberbox.Text + "0";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            value1 = int.Parse(numberbox.Text);
            sign = '+';
            numberbox.Text = "";


        }

        private void button15_Click(object sender, EventArgs e)
        {
            value1 = int.Parse(numberbox.Text);
            sign = '-';
            numberbox.Text = "";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            value1 = int.Parse(numberbox.Text);
            sign = '*';
            numberbox.Text = "";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            value2 = int.Parse(numberbox.Text);
            int result;

            if (sign == '+')
            {
                result = value1 + value2;
                numberbox.Text = result.ToString();
            }
            else if (sign == '-')
            {
                result = value1 - value2;
                numberbox.Text = result.ToString();
            }
            else if (sign == '*')
            {
                result = value1 * value2;
                numberbox.Text = result.ToString();
            }
          
           
            else
            {
                result = value1 / value2;
                numberbox.Text = result.ToString();
            }

            
        }
    }
}