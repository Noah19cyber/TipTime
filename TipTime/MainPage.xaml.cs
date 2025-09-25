using Microsoft.Maui.Controls;

    namespace TipTime
    {
        public partial class MainPage : ContentPage
        {
            double bill = 0;
            double tipPercentage = 0.15;

            public MainPage()
            {
                InitializeComponent();
                UpdateUI();
            }

            void OnBillChanged(object sender, TextChangedEventArgs e)
            {
                if (double.TryParse(BillEntry?.Text, out double value))
                    bill = value;
                else
                    bill = 0;
                UpdateUI();
            }

            void OnTip15Clicked(object sender, EventArgs e) { tipPercentage = 0.15; UpdateUI(); }
            void OnTip20Clicked(object sender, EventArgs e) { tipPercentage = 0.20; UpdateUI(); }

            void OnRoundDownClicked(object sender, EventArgs e)
            {
                double tip = bill * tipPercentage;
                double total = Math.Floor(bill + tip);
                UpdateUI(total, tip);
            }

            void OnRoundUpClicked(object sender, EventArgs e)
            {
                double tip = bill * tipPercentage;
                double total = Math.Ceiling(bill + tip);
                UpdateUI(total, tip);
            }

            void OnRoundNearestClicked(object sender, EventArgs e)
            {
                double tip = bill * tipPercentage;
                double total = Math.Round(bill + tip);
                UpdateUI(total, tip);
            }

            void UpdateUI(double? totalOverride = null, double? tipOverride = null)
            {
                double tip = tipOverride ?? (bill * tipPercentage);
                double total = totalOverride ?? (bill + tip);

                TipLabel.Text = $"Tip: {tip:C}";
                TotalLabel.Text = $"Total: {total:C}";
                TipPercentageLabel.Text = $"Tip Percentage: {(int)(tipPercentage * 100)}%";
            }
        }
    }




