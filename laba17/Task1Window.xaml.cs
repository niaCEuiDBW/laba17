using System;
using System.Windows;

namespace laba17
{
    public partial class Task1Window : Window
    {
        public Task1Window()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double n1 = double.Parse(TxtNum1.Text);
                double n2 = double.Parse(TxtNum2.Text);
                double res = 0;

                switch (ComboOperations.SelectedIndex)
                {
                    case 0: res = n1 + n2; break;
                    case 1: res = n1 - n2; break;
                    case 2: res = n1 * n2; break;
                    case 3:
                        if (n2 == 0) { MessageBox.Show("Деление на 0!"); return; }
                        res = n1 / n2;
                        break;
                }
                TxtResult.Text = res.ToString("F4");
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных.");
            }
        }
    }
}