using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace BillingInvoice
{
    public partial class MainWindow : Window
    {
        public static readonly string[] ProductNames = { "Product A", "Product B", "Product C", "Product D" };
        public static readonly decimal[] ProductPrices = { 1000m, 2500m, 1500m, 1800m };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnNextClick(object sender, RoutedEventArgs e)
        {
            // 1. Validate Customer Info
            if (string.IsNullOrWhiteSpace(TxtName.Text) || 
                string.IsNullOrWhiteSpace(TxtId.Text) || 
                string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                TxtError.Text = "Please fill in all customer details.";
                return;
            }

            // 2. Validate Payment Mode
            string mode = "";
            if (RbCash.IsChecked == true) mode = "Cash";
            else if (RbCard.IsChecked == true) mode = "Card";
            else if (RbUpi.IsChecked == true) mode = "UPI";
            else
            {
                TxtError.Text = "Please select a payment mode.";
                return;
            }

            // 3. Validate Quantities
            if (!int.TryParse(TxtQtyA.Text, out int qtyA) || qtyA < 0 ||
                !int.TryParse(TxtQtyB.Text, out int qtyB) || qtyB < 0 ||
                !int.TryParse(TxtQtyC.Text, out int qtyC) || qtyC < 0 ||
                !int.TryParse(TxtQtyD.Text, out int qtyD) || qtyD < 0)
            {
                TxtError.Text = "Quantities must be valid non-negative numbers.";
                return;
            }

            // 4. Proceed to Invoice Summary
            TxtError.Text = ""; 
            var invoiceWindow = new InvoiceWindow(this, TxtName.Text, TxtId.Text, TxtPhone.Text, mode, new[] { qtyA, qtyB, qtyC, qtyD });
            
            // If the user closes the invoice window directly, show this window again
            invoiceWindow.Closed += (s, args) => { if (!this.IsVisible) this.Show(); };
            
            invoiceWindow.Show();
            this.Hide();
        }

        private void OnResetClick(object sender, RoutedEventArgs e)
        {
            TxtName.Text = ""; TxtId.Text = ""; TxtPhone.Text = "";
            RbCash.IsChecked = false; RbCard.IsChecked = false; RbUpi.IsChecked = false;
            TxtQtyA.Text = "0"; TxtQtyB.Text = "0"; TxtQtyC.Text = "0"; TxtQtyD.Text = "0";
            TxtError.Text = "";
        }
    }
}