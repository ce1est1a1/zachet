using System;
using System.Drawing;
using System.Windows.Forms;

namespace zachet
{
    internal class ExpenseForm : Form
    {
        private TextBox nameBox;
        private NumericUpDown amountBox;
        private ComboBox categoryBox;
        private DateTimePicker datePicker;
        private CheckBox requiredBox;

        public Expense Expense { get; private set; }

        public ExpenseForm(Expense expense)
        {
            Text = "Расход";
            Width = 540;
            Height = 380;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            if (expense == null)
            {
                Expense = new Expense();
            }
            else
            {
                Expense = new Expense();
                Expense.Id = expense.Id;
                Expense.Name = expense.Name;
                Expense.Amount = expense.Amount;
                Expense.Category = expense.Category;
                Expense.Date = expense.Date;
                Expense.RequiredExpense = expense.RequiredExpense;
            }

            CreateControls();
            FillControls();
        }

        private void CreateControls()
        {
            TableLayoutPanel panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(16);
            panel.RowCount = 6;
            panel.ColumnCount = 2;
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            Controls.Add(panel);

            Label nameLabel = new Label();
            nameLabel.Text = "Название";
            nameLabel.Dock = DockStyle.Fill;
            nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            panel.Controls.Add(nameLabel, 0, 0);

            nameBox = new TextBox();
            nameBox.Dock = DockStyle.Fill;
            nameBox.Margin = new Padding(3, 6, 3, 6);
            panel.Controls.Add(nameBox, 1, 0);

            Label amountLabel = new Label();
            amountLabel.Text = "Сумма";
            amountLabel.Dock = DockStyle.Fill;
            amountLabel.TextAlign = ContentAlignment.MiddleLeft;
            panel.Controls.Add(amountLabel, 0, 1);

            amountBox = new NumericUpDown();
            amountBox.DecimalPlaces = 2;
            amountBox.Minimum = 0;
            amountBox.Maximum = 1000000;
            amountBox.Increment = 0.01M;
            amountBox.Dock = DockStyle.Fill;
            amountBox.Margin = new Padding(3, 6, 3, 6);
            panel.Controls.Add(amountBox, 1, 1);

            Label categoryLabel = new Label();
            categoryLabel.Text = "Категория";
            categoryLabel.Dock = DockStyle.Fill;
            categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
            panel.Controls.Add(categoryLabel, 0, 2);

            categoryBox = new ComboBox();
            categoryBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryBox.Dock = DockStyle.Fill;
            categoryBox.Margin = new Padding(3, 6, 3, 6);
            ExpenseCategory[] categories = ExpenseCategoryList.GetCategories();
            int i = 0;
            while (i < categories.Length)
            {
                categoryBox.Items.Add(categories[i]);
                i++;
            }
            panel.Controls.Add(categoryBox, 1, 2);

            Label dateLabel = new Label();
            dateLabel.Text = "Дата";
            dateLabel.Dock = DockStyle.Fill;
            dateLabel.TextAlign = ContentAlignment.MiddleLeft;
            panel.Controls.Add(dateLabel, 0, 3);

            datePicker = new DateTimePicker();
            datePicker.Dock = DockStyle.Fill;
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Margin = new Padding(3, 6, 3, 6);
            panel.Controls.Add(datePicker, 1, 3);

            requiredBox = new CheckBox();
            requiredBox.Text = "Важно";
            requiredBox.Dock = DockStyle.Fill;
            requiredBox.AutoSize = false;
            requiredBox.Margin = new Padding(3, 5, 3, 5);
            panel.Controls.Add(requiredBox, 1, 4);

            TableLayoutPanel buttonPanel = new TableLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.ColumnCount = 2;
            buttonPanel.RowCount = 1;
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            panel.SetColumnSpan(buttonPanel, 2);
            panel.Controls.Add(buttonPanel, 0, 5);

            Button saveButton = new Button();
            saveButton.Text = "Сохранить";
            saveButton.Dock = DockStyle.Fill;
            saveButton.Margin = new Padding(3, 8, 8, 8);
            saveButton.Click += SaveButton_Click;
            buttonPanel.Controls.Add(saveButton, 0, 0);

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.Dock = DockStyle.Fill;
            cancelButton.Margin = new Padding(8, 8, 3, 8);
            cancelButton.Click += CancelButton_Click;
            buttonPanel.Controls.Add(cancelButton, 1, 0);
        }

        private void FillControls()
        {
            nameBox.Text = Expense.Name;
            amountBox.Value = Expense.Amount;
            categoryBox.SelectedItem = Expense.Category;
            datePicker.Value = Expense.Date;
            requiredBox.Checked = Expense.RequiredExpense;

            if (categoryBox.SelectedIndex < 0)
            {
                categoryBox.SelectedIndex = 4;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            string name = nameBox.Text.Trim();
            if (name == string.Empty)
            {
                MessageBox.Show("Введите название.");
                return;
            }

            if (amountBox.Value <= 0)
            {
                MessageBox.Show("Сумма должна быть больше нуля.");
                return;
            }

            Expense.Name = name;
            Expense.Amount = amountBox.Value;
            Expense.Category = (ExpenseCategory)categoryBox.SelectedItem;
            Expense.Date = datePicker.Value.Date;
            Expense.RequiredExpense = requiredBox.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
