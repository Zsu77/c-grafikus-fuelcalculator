using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AutoKoltsegKalkulator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public double FuelPriceValue { get; set; }
        public double DistanceValue { get; set; }
        public double FuelConsumptionValue { get; set; }
        public bool NeedsVignette { get; set; }


        public MainWindow()
        {
            InitializeComponent();
        }



        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            this.NeedsVignette = (bool)VignetteNeed.IsChecked;
        }

        private void FuelPrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                this.FuelPriceValue = Convert.ToDouble(FuelConsumtion.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("A fogyasztás csak szám lehet");
                FuelPrice.Text = FuelPriceValue.ToString();
            }
        }

        private void FuelConsumtion_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                this.FuelConsumptionValue = Convert.ToDouble(FuelConsumtion.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("A fogyasztás csak szám lehet");
                FuelConsumtion.Text = this.FuelConsumptionValue.ToString();
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                this.DistanceValue = Convert.ToDouble(FuelConsumtion.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("A fogyasztás csak szám lehet");
                Distance.Text = this.DistanceValue.ToString();
            }
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.FuelPriceValue != null && this.FuelConsumptionValue != null && this.DistanceValue != null && this.NeedsVignette != null)
                {
                    if (this.FuelPriceValue != 0 && this.FuelConsumptionValue != 0 && this.DistanceValue != 0)
                    {
                        var price_of_trip = this.FuelPriceValue * this.FuelConsumptionValue * (this.DistanceValue / 100) + (this.NeedsVignette ? 3500 : 0);
                        MessageBox.Show("Az utazás ára: " + price_of_trip + "Ft");
                    }
                    else
                    {
                        MessageBox.Show("Nem lehet semmi sem nulla");
                        Environment.Exit(0);
                    }
                }
                else
                {
                    MessageBox.Show("Nem lehet semmi sem üres");
                    Environment.Exit(0);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Valamilyen hiba lépett fel");
                Environment.Exit(0);
            }
        }
    }
}//Kavarnyik Zsuzsanna
