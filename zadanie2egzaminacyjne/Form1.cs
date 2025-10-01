namespace zadanie2egzaminacyjne
{
    public partial class Form1 : Form
    {
        double price = 0;
        string postalcode;
        public Form1()
        {
            InitializeComponent();
        }

        private void Postcard_CheckedChanged(object sender, EventArgs e)
        {
            if (Postcard.Checked)
            {
                price = 1;
                priceLabel.Text = "Cena: " + price + " z³";
            }
        }

        private void Letter_CheckedChanged(object sender, EventArgs e)
        {
            if (Letter.Checked)
            {
                price = 1.5;
                priceLabel.Text = "Cena: " + price + " z³";
            }
        }

        private void Parcel_CheckedChanged(object sender, EventArgs e)
        {
            if (Parcel.Checked)
            {
                price = 10;
                priceLabel.Text = "Cena: " + price + " z³";
            }

        }

        private void Street_TextChanged(object sender, EventArgs e)
        {

        }

        private void postalCode_TextChanged(object sender, EventArgs e)
        {
            postalcode = postalCode.Text;
        }

        private void CheckPrice_Click(object sender, EventArgs e)
        {
            if (Postcard.Checked)
            {
                price = 1;
                priceLabel.Text = "Cena: " + price + " z³";
            }
            if (Letter.Checked)
            {
                price = 1.5;
                priceLabel.Text = "Cena: " + price + " z³";
            }
            if (Parcel.Checked)
            {
                price = 10;
                priceLabel.Text = "Cena: " + price + " z³";
            }
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < postalCode.Text.Length; i++)
            {
                if (postalCode.Text.Length == 5)
                {
                    System.Windows.Forms.MessageBox.Show("Dane zosta³y wprowadzone");
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("Nieprawid³owa liczba cyfr w kodzie pocztowym");
                }
            }   
        }
    }
}
