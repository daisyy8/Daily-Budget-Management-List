using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace My_Budget_List
{
    public partial class MainWindow : Window
    {

        string[] itemName = new string[100];
        double[] price = new double[100];
        string[] category = new string[100];
        string[] type = new string[100];

        int count = 0;
        int selectedIndex = -1;

        double totalBudget = 0;
        double totalExpense = 0;

        public MainWindow()
        {
            InitializeComponent();
            txtItem.TextChanged += CheckInputFields;
            txtPrice.TextChanged += CheckInputFields;
            comboCategory.SelectionChanged += CheckInputFields;
            rbNeed.Checked += CheckInputFields;
            rbWant.Checked += CheckInputFields;
        }

        // SAVE TODAY'S BUDGET
        private void btnSaveBudget_Click(object sender, RoutedEventArgs e)
        {
            if (txtBudget.Text == "")
            {
                MessageBox.Show("Please enter today's budget first!");
                return;
            }

            try
            {
                totalBudget = Convert.ToDouble(txtBudget.Text);
                lblBudget.Text = "₱ " + totalBudget.ToString("N2");
            }
            catch
            {
                MessageBox.Show("Invalid budget input!");
            }
            MessageBox.Show($"Saved! Current Budget: ₱ {totalBudget.ToString("N2")}");
        }

        // ADD ITEM
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (totalBudget == 0)
            {
                MessageBox.Show("Please save today's budget first!");
                return;
            }

            if (txtItem.Text == "" || txtPrice.Text == "" || comboCategory.SelectedIndex == -1 ||
                (rbNeed.IsChecked != true && rbWant.IsChecked != true))
            {
                MessageBox.Show("Please complete all fields before adding!");
                return;
            }

            double itemPrice;

            // VALIDATE PRICE INPUT
            if (!double.TryParse(txtPrice.Text, out itemPrice))
            {
                MessageBox.Show("Invalid price input!");
                return;
            }

            if (count >= 100)
            {
                MessageBox.Show("Item Full!");
                return;
            }

            if (totalExpense + itemPrice > totalBudget)
            {
                MessageBox.Show("Insufficient Budget!");
                return;
            }
            if (totalExpense + itemPrice <= totalBudget)
            {
                MessageBox.Show("Successfully Added!");
            }


            itemName[count] = txtItem.Text;
            price[count] = itemPrice;
            category[count] = (comboCategory.SelectedItem as ComboBoxItem).Content.ToString();

            if (rbNeed.IsChecked == true)
                type[count] = "Need";
            else
                type[count] = "Want";

            totalExpense += itemPrice;
            count++;

            RefreshTable();
            ClearForm();
        }

        // REFRESH TABLE
        private void RefreshTable()
        {
            dataGrid.Items.Clear();

            for (int i = 0; i < count; i++)
            {
                dataGrid.Items.Add(new
                {
                    Item = itemName[i],
                    Price = "₱ " + price[i].ToString("N2"),
                    Category = category[i],
                    Type = type[i]
                });
            }
        }

        // CLEAR FORM
        private void ClearForm()
        {
            txtItem.Text = "";
            txtPrice.Text = "";
            comboCategory.SelectedIndex = -1;
            rbNeed.IsChecked = false;
            rbWant.IsChecked = false;

            btnAdd.Background = Brushes.White;
        }

        // CHECK INPUTS FOR SAVE BUTTON BRUSHES
        private void CheckInputFields(object sender, EventArgs e)
        {
            if (txtItem.Text != "" && txtPrice.Text != "" &&
                comboCategory.SelectedIndex != -1 &&
                (rbNeed.IsChecked == true || rbWant.IsChecked == true))
            {
                btnAdd.Background = Brushes.Green;
            }
            else
            {
                btnAdd.Background = Brushes.White;
            }
        }

        // SELECT ROW
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedIndex = dataGrid.SelectedIndex;

            if (selectedIndex >= 0)
            {
                txtItem.Text = itemName[selectedIndex];
                txtPrice.Text = price[selectedIndex].ToString();
                comboCategory.Text = category[selectedIndex];

                if (type[selectedIndex] == "Need")
                    rbNeed.IsChecked = true;
                else
                    rbWant.IsChecked = true;

                btnAdd.Background = Brushes.LightGray;
                btnUpdate.Background = Brushes.LightBlue;
                btnDelete.Background = Brushes.LightPink;
                btnReset.Background = Brushes.LightYellow;
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (selectedIndex < 0) return;

            double newPrice;

            if (!double.TryParse(txtPrice.Text, out newPrice))
            {
                MessageBox.Show("Invalid price input!");
                return;
            }

            double tempExpense = totalExpense - price[selectedIndex] + newPrice;

            if (tempExpense > totalBudget)
            {
                MessageBox.Show("Budget exceeded!");
                return;
            }

            totalExpense = tempExpense;

            itemName[selectedIndex] = txtItem.Text;
            price[selectedIndex] = newPrice;
            category[selectedIndex] = (comboCategory.SelectedItem as ComboBoxItem).Content.ToString();

            if (rbNeed.IsChecked == true)
                type[selectedIndex] = "Need";
            else
                type[selectedIndex] = "Want";

            RefreshTable();
            ClearForm();
            MessageBox.Show("Successfully Updated!");
        }

        // DELETE
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedIndex < 0) return;

            totalExpense -= price[selectedIndex];

            for (int i = selectedIndex; i < count - 1; i++)
            {
                itemName[i] = itemName[i + 1];
                price[i] = price[i + 1];
                category[i] = category[i + 1];
                type[i] = type[i + 1];
            }

            count--;

            RefreshTable();
            ClearForm();

            btnUpdate.Background = Brushes.White;
            btnDelete.Background = Brushes.White;
            btnReset.Background = Brushes.White;
            MessageBox.Show("Deleted!");
        }

        // RESET
        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            count = 0;
            totalExpense = 0;

            Array.Clear(itemName, 0, itemName.Length);
            Array.Clear(price, 0, price.Length);
            Array.Clear(category, 0, category.Length);
            Array.Clear(type, 0, type.Length);

            RefreshTable();
            ClearForm();
            MessageBox.Show("Item list successfully reseted!");

            btnUpdate.Background = Brushes.White;
            btnDelete.Background = Brushes.White;
            btnReset.Background = Brushes.White;
        }


        // SHOW SUMMARY
        private void btnShowSummary_Click(object sender, RoutedEventArgs e)
        {
            listSummary.Items.Clear();

            double expense = 0;

            for (int i = 0; i < count; i++)
            {
                string item = itemName[i].PadRight(15);
                string cost = "₱ " + price[i].ToString("N2");

                listSummary.Items.Add(item + cost);
                expense += price[i];
            }

            lblTotalExpense.Text = "Total Expense: ₱ " + expense.ToString("N2");

            double remaining = totalBudget - expense;
            lblRemaining.Text = "Remaining Budget: ₱ " + remaining.ToString("N2");
        }
    }
}
