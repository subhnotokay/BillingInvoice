using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace BillingInvoice
{
    public partial class InvoiceWindow : Window
    {
        private readonly MainWindow _owner;

        public InvoiceWindow(MainWindow owner, string name, string id, string phone, string mode, int[] qty)
        {
            InitializeComponent();
            _owner = owner;

            TxtCustName.Text = $"Name: {name}";
            TxtCustId.Text = $"ID: {id}";
            TxtCustPhone.Text = $"Phone: {phone}";
            TxtCustMode.Text = $"Payment Mode: {mode}";

            decimal[] prices = MainWindow.ProductPrices;
            decimal[] totals = new decimal[4];
            decimal overallTotal = 0;

            for (int i = 0; i < 4; i++)
            {
                totals[i] = prices[i] * qty[i];
                overallTotal += totals[i];
            }

            TxtTotA.Text = $"{MainWindow.ProductNames[0]} (x{qty[0]}): ₹{totals[0]:N2}";
            TxtTotB.Text = $"{MainWindow.ProductNames[1]} (x{qty[1]}): ₹{totals[1]:N2}";
            TxtTotC.Text = $"{MainWindow.ProductNames[2]} (x{qty[2]}): ₹{totals[2]:N2}";
            TxtTotD.Text = $"{MainWindow.ProductNames[3]} (x{qty[3]}): ₹{totals[3]:N2}";

            decimal discountPct = overallTotal > 20000 ? 20 :
                                  overallTotal > 15000 ? 15 :
                                  overallTotal > 10000 ? 10 :
                                  overallTotal >= 5000 ? 5 : 0;

            decimal discountAmt = overallTotal * (discountPct / 100);
            decimal finalPrice = overallTotal - discountAmt;

            TxtTotal.Text = $"Overall Total: ₹{overallTotal:N2}";
            TxtDiscountPct.Text = $"Discount Percentage: {discountPct}%";
            TxtDiscountAmt.Text = $"Discount Amount: ₹{discountAmt:N2}";
            TxtFinalPrice.Text = $"₹{finalPrice:N2}";
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            _owner.Show();
            this.Close();
        }
    }
}