using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Npgsql;

namespace practika
{
    public partial class QiwiWindow : Window
    {
        private string phone11;
        private string connStr;
        private decimal selectedAmount = 0;
        private decimal currentPhoneBal = 0;

        public QiwiWindow(string phoneNumber, string connectionString)
        {
            InitializeComponent();
            connStr = connectionString;

            var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());
            if (digits.StartsWith("8") && digits.Length == 11)
                digits = "7" + digits.Substring(1);
            phone11 = digits;

            LoadPhoneBalance();
            UpdateUI();
        }

        private void LoadPhoneBalance()
        {
            if (phone11.Length < 3) return;

            try
            {
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();

                string balQuery = "SELECT balance FROM qiwi_wallets WHERE phonenumber = @ph";
                using (var cmd = new NpgsqlCommand(balQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@ph", phone11);
                    var res = cmd.ExecuteScalar();
                    if (res != null)
                        currentPhoneBal = Convert.ToDecimal(res);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadQiwiBalance error: {ex.Message}");
            }
        }

        private void UpdateUI()
        {
            string formatted = phone11.Length == 11 ?
                $"+7 {phone11.Substring(1, 3)} {phone11.Substring(4, 3)} {phone11.Substring(7, 2)} {phone11.Substring(9, 2)}" :
                phone11;

            txtPhone.Text = $"Номер: {formatted}";
            txtPhoneBal.Text = $"Баланс: {currentPhoneBal:F2} руб.";
            txtAmount.Text = $"Сумма к оплате: {selectedAmount:F2} руб.";
        }

        private void AmountButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                var content = btn.Content?.ToString() ?? "";
                var cleanAmount = content.Replace("₽", "").Trim();

                if (decimal.TryParse(cleanAmount, out decimal amt))
                {
                    selectedAmount = amt;
                    UpdateUI();
                }
            }
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            if (selectedAmount <= 0)
            {
                MessageBox.Show("Выберите сумму пополнения");
                return;
            }

            try
            {
                ExecutePayment();
                MessageBox.Show("Qiwi кошелёк успешно пополнен!");
                selectedAmount = 0;
                LoadPhoneBalance();
                UpdateUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ExecutePayment()
        {
            using var conn = new NpgsqlConnection(connStr);
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                decimal termBal = 0;
                int termId = 0;
                string tQuery = "SELECT balanceid, currentbalance FROM terminalbalance ORDER BY lastupdated DESC LIMIT 1 FOR UPDATE";

                using (var cmd = new NpgsqlCommand(tQuery, conn, tx))
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        termId = r.GetInt32(0);
                        termBal = r.GetDecimal(1);
                    }
                    else
                    {
                        using var initCmd = new NpgsqlCommand(
                            "INSERT INTO terminalbalance (currentbalance) VALUES (0) RETURNING balanceid, currentbalance",
                            conn, tx);
                        using var initReader = initCmd.ExecuteReader();
                        if (initReader.Read())
                        {
                            termId = initReader.GetInt32(0);
                            termBal = initReader.GetDecimal(1);
                        }
                    }
                }

                decimal newTermBal = termBal + selectedAmount;

                string insTrans = @"INSERT INTO transactions 
                    (phonenumber, serviceid, operatorid, amount, paymenttype, status, 
                     terminalbalancebefore, terminalbalanceafter, transactiondate, description) 
                    VALUES (@ph, NULL, NULL, @amt, 'Наличные', 'Success', @bef, @aft, NOW(), 'Пополнение Qiwi')";

                using (var cmd = new NpgsqlCommand(insTrans, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@ph", phone11);
                    cmd.Parameters.AddWithValue("@amt", selectedAmount);
                    cmd.Parameters.AddWithValue("@bef", termBal);
                    cmd.Parameters.AddWithValue("@aft", newTermBal);
                    cmd.ExecuteNonQuery();
                }

                string upQiwi = @"INSERT INTO qiwi_wallets (phonenumber, balance, lastupdated) 
                                 VALUES (@ph, @amt, NOW()) 
                                 ON CONFLICT (phonenumber) 
                                 DO UPDATE SET balance = qiwi_wallets.balance + EXCLUDED.balance, 
                                              lastupdated = NOW()";

                using (var cmd = new NpgsqlCommand(upQiwi, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@ph", phone11);
                    cmd.Parameters.AddWithValue("@amt", selectedAmount);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new NpgsqlCommand(
                    "UPDATE terminalbalance SET currentbalance = @nb, lastupdated = NOW() WHERE balanceid = @id",
                    conn, tx))
                {
                    cmd.Parameters.AddWithValue("@nb", newTermBal);
                    cmd.Parameters.AddWithValue("@id", termId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}