using System;
using System.Collections.Generic;
using System.IO;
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

namespace Credit_Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //What value payment history generates
        double paymentHistoryMultiplier = 0;
        //How long you've had a credit history
        double historyLengthMultiplier = 0;
        //Percent of credit limit used
        double creditUtilizationMultiplier = 0;
        //inquiriesMultiplier
        double inquiriesMultiplier = 0;
        //Debt counts
        double debtsMultiplier = 0;
        int installmentCount = 0;
        int revolvingCount = 0;

        public MainWindow()
        {
            InitializeComponent();

            paymentHistoryMultiplier = 1 - Math.Floor((slider1.Value / 2.5)) / 4.0;
            historyLengthMultiplier = (slider2.Value / 1.428571429) / (7);
            calculateCreditScore();

            debug_text.Text = slider1.Value.ToString();
            if (slider1.Value == 0)
            {
                payment_history.Text = "0";
            }
            else if (slider1.Value == 10)
            {
                payment_history.Text = ("4+").ToString();
            }

            history_length.Text = (slider2.Value / (1.428571429)).ToString();
            if (slider2.Value == 0)
            {
                history_length.Text = "0";
            }
            else if (slider2.Value == 10)
            {
                historyLengthMultiplier = Math.Ceiling((slider2.Value / 1.428571429) / (7));
                history_length.Text = ("7+").ToString();
            }

            utilization.Text = (Math.Round(((slider3.Value / 2.857142857) * 10), 2) + 15).ToString() + "%";
            if (slider3.Value == 0)
            {
                utilization.Text = utilization.Text + "-";
                creditUtilizationMultiplier = 1;
            }
            else if (slider3.Value == 10)
            {
                utilization.Text = utilization.Text + "+";
                creditUtilizationMultiplier = 0;
            }

            debug_text.Text = slider4.Value.ToString();
            if (slider4.Value == 0)
            {
                inquiries.Text = "0";
                inquiriesMultiplier = 1;
            }
            else if (slider4.Value == 10)
            {
                inquiries.Text = ("4+").ToString();
                inquiriesMultiplier = 0;
            }

            revolvingDebtManager();
            calculateCreditScore();
        }

        //payment history slider
        private void slider1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            debug_text.Text = slider1.Value.ToString();
            payment_history.Text = Math.Floor((slider1.Value) / 2.5).ToString();
            paymentHistoryMultiplier = 1 - Math.Floor((slider1.Value / 2.5)) / 4.0;
            if (slider1.Value == 0)
            {
                payment_history.Text = "0";
            }
            else if (slider1.Value == 10)
            {
                payment_history.Text = ("4+").ToString();
            }
            calculateCreditScore();
        }

        //Length of credit history
        private void slider2_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            history_length.Text = (slider2.Value / (1.428571429)).ToString();
            historyLengthMultiplier = (slider2.Value / 1.428571429) / (7);
            if (slider2.Value == 0)
            {
                history_length.Text = "0";
            }
            else if (slider2.Value == 10)
            {
                historyLengthMultiplier = Math.Ceiling((slider2.Value / 1.428571429) / (7));
                history_length.Text = ("7+").ToString();
            }
            calculateCreditScore();
        }

        //credit utilization
        private void slider3_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            utilization.Text = (Math.Round(((slider3.Value / 2.857142857) * 10), 2) + 15).ToString() + "%";
            creditUtilizationMultiplier = 1 - ((slider3.Value / 2.857142857) / 3.5);
            if (slider3.Value == 0)
            {
                utilization.Text = utilization.Text + "-";
                creditUtilizationMultiplier = 1;
            }
            else if (slider3.Value == 10)
            {
                utilization.Text = utilization.Text + "+";
                creditUtilizationMultiplier = 0;
            }


            calculateCreditScore();
        }

        //Credit inquiries
        private void slider4_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            inquiries.Text = Math.Floor((slider4.Value) / 2.5).ToString();
            inquiriesMultiplier = 1 - Math.Floor((slider4.Value / 2.5)) / 4.0;
            if (slider4.Value == 0)
            {
                inquiries.Text = "0";
            }
            else if (slider4.Value == 10)
            {
                inquiries.Text = ("4+").ToString();
            }
            calculateCreditScore();
            revolvingDebtManager();
        }

        void revolvingDebtManager()
        {
            installment.Text = installmentCount.ToString();
            revolving.Text = revolvingCount.ToString();

            if (installmentCount == 0 && revolvingCount == 0)
            {
                debtsMultiplier = 0;
            }
            else if (installmentCount == 0 && revolvingCount == 1)
            {
                debtsMultiplier = .25;
            }
            else if (installmentCount == 1 && revolvingCount == 0)
            {
                debtsMultiplier = .5;
            }
            else if (installmentCount + revolvingCount >= 4)
            {
                debtsMultiplier = 1;
            }
            else if (installmentCount + revolvingCount >= 2)
            {
                debtsMultiplier = .75;
            }
        }

        //add installmetCount
        private void installmentPlus_Click(object sender, RoutedEventArgs e)
        {
            installmentCount += 1;
            if (installmentCount > 4)
            {
                installmentCount = 4;
            }
            revolvingDebtManager();
            calculateCreditScore();
        }

        //subtract installmentCount
        private void installmentMinus_Click(object sender, RoutedEventArgs e)
        {
            installmentCount -= 1;
            if (installmentCount < 0)
            {
                installmentCount = 0;
            }
            revolvingDebtManager();
            calculateCreditScore();
        }

        //add revolvingCount
        private void revolvingPlus_Click(object sender, RoutedEventArgs e)
        {
            revolvingCount += 1;
            if (revolvingCount > 4)
            {
                revolvingCount = 4;
            }
            revolvingDebtManager();
            calculateCreditScore();
        }

        //subtract revolvingCount
        private void revolvingMinus_Click(object sender, RoutedEventArgs e)
        {
            revolvingCount -= 1;
            if (revolvingCount < 0)
            {
                revolvingCount = 0;
            }
            revolvingDebtManager();
            calculateCreditScore();
        }

        public void calculateCreditScore()
        {
            debug_text.Text = Math.Floor((192.5 * paymentHistoryMultiplier) + (165 * creditUtilizationMultiplier) + (82.5 * historyLengthMultiplier) + (55 * inquiriesMultiplier) + (55 * debtsMultiplier) + 300).ToString();
            //debug_text.Text = paymentHistoryMultiplier.ToString();
            //debug_text.Text = creditUtilizationMultiplier.ToString();
            //debug_text.Text = inquiriesMultiplier.ToString();
            //debug_text.Text = debtsMultiplier.ToString();
        }

    }
}
