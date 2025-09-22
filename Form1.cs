namespace ChangeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Convert the input to an integer
            int amount = int.Parse(textBox1.Text);

            // Calculate the number of each type of coin needed
            int quarters = amount / 25;
            amount %= 25;

            int dimes = amount / 10;
            amount %= 10;

            int nickels = amount / 5;
            amount %= 5;

            int pennies = amount;

            // Display the results
            label1.Text = quarters.ToString();
            label2.Text = dimes.ToString();
            label3.Text = nickels.ToString();
            label4.Text = pennies.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
