using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace zachet
{
    internal class MainForm : Form
    {
        private List<Expense> expenses;
        private DataGridView expensesGrid;
        private NumericUpDown limitBox;
        private ProgressBar budgetProgressBar;
        private Label balanceLabel;
        private ComboBox categoryFilterBox;
        private DateTimePicker monthPicker;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Label percentLabel;
        private System.Windows.Forms.Timer autoSaveTimer;
        private bool budgetWarningShown;
        private string dataFileName;
        private string logFileName;
        private string allCategoriesText;
        private bool loadingData;

        public MainForm()
        {
            expenses = new List<Expense>();
            dataFileName = "expenses.json";
            logFileName = "budget_log.txt";
            allCategoriesText = "Все";
            budgetWarningShown = false;
            loadingData = false;

            Text = "Расходы";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(760, 520);

            CreateControls();
            LoadData();
            Log("Запуск приложения");
            RefreshGrid();
            UpdateBudget();

            FormClosing += MainForm_FormClosing;
        }

        private void CreateControls()
        {
            TableLayoutPanel mainPanel = new TableLayoutPanel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.RowCount = 5;
            mainPanel.ColumnCount = 1;
            mainPanel.Padding = new Padding(8);
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            Controls.Add(mainPanel);

            TableLayoutPanel controlPanel = new TableLayoutPanel();
            controlPanel.Dock = DockStyle.Fill;
            controlPanel.ColumnCount = 3;
            controlPanel.RowCount = 2;
            controlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            controlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            controlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            controlPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            controlPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            mainPanel.Controls.Add(controlPanel, 0, 0);

            Label limitLabel = new Label();
            limitLabel.Text = "Лимит";
            limitLabel.Dock = DockStyle.Fill;
            limitLabel.TextAlign = ContentAlignment.MiddleLeft;
            limitLabel.AutoSize = false;
            controlPanel.Controls.Add(limitLabel, 0, 0);

            limitBox = new NumericUpDown();
            limitBox.DecimalPlaces = 2;
            limitBox.Maximum = 100000000;
            limitBox.Minimum = 0;
            limitBox.Increment = 1000;
            limitBox.Dock = DockStyle.Fill;
            limitBox.Margin = new Padding(3, 0, 10, 4);
            limitBox.ValueChanged += LimitBox_ValueChanged;
            controlPanel.Controls.Add(limitBox, 0, 1);

            Label filterLabel = new Label();
            filterLabel.Text = "Категория";
            filterLabel.Dock = DockStyle.Fill;
            filterLabel.TextAlign = ContentAlignment.MiddleLeft;
            filterLabel.AutoSize = false;
            controlPanel.Controls.Add(filterLabel, 1, 0);

            categoryFilterBox = new ComboBox();
            categoryFilterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryFilterBox.Dock = DockStyle.Fill;
            categoryFilterBox.Margin = new Padding(3, 0, 10, 4);
            categoryFilterBox.Items.Add(allCategoriesText);
            AddCategories(categoryFilterBox);
            categoryFilterBox.SelectedIndex = 0;
            categoryFilterBox.SelectedIndexChanged += FilterChanged;
            controlPanel.Controls.Add(categoryFilterBox, 1, 1);

            Label monthLabel = new Label();
            monthLabel.Text = "Месяц";
            monthLabel.Dock = DockStyle.Fill;
            monthLabel.TextAlign = ContentAlignment.MiddleLeft;
            monthLabel.AutoSize = false;
            controlPanel.Controls.Add(monthLabel, 2, 0);

            monthPicker = new DateTimePicker();
            monthPicker.Format = DateTimePickerFormat.Custom;
            monthPicker.CustomFormat = "MM.yyyy";
            monthPicker.ShowUpDown = true;
            monthPicker.Dock = DockStyle.Fill;
            monthPicker.Margin = new Padding(3, 0, 3, 4);
            monthPicker.ValueChanged += FilterChanged;
            controlPanel.Controls.Add(monthPicker, 2, 1);

            TableLayoutPanel budgetPanel = new TableLayoutPanel();
            budgetPanel.Dock = DockStyle.Fill;
            budgetPanel.ColumnCount = 3;
            budgetPanel.RowCount = 1;
            budgetPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            budgetPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            budgetPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            mainPanel.Controls.Add(budgetPanel, 0, 1);

            budgetProgressBar = new ProgressBar();
            budgetProgressBar.Dock = DockStyle.Fill;
            budgetProgressBar.Minimum = 0;
            budgetProgressBar.Maximum = 100;
            budgetProgressBar.Margin = new Padding(3, 8, 8, 8);
            budgetPanel.Controls.Add(budgetProgressBar, 0, 0);

            percentLabel = new Label();
            percentLabel.Dock = DockStyle.Fill;
            percentLabel.TextAlign = ContentAlignment.MiddleLeft;
            percentLabel.AutoSize = false;
            budgetPanel.Controls.Add(percentLabel, 1, 0);

            balanceLabel = new Label();
            balanceLabel.Dock = DockStyle.Fill;
            balanceLabel.TextAlign = ContentAlignment.MiddleLeft;
            balanceLabel.AutoSize = false;
            budgetPanel.Controls.Add(balanceLabel, 2, 0);

            TableLayoutPanel buttonPanel = new TableLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.ColumnCount = 6;
            buttonPanel.RowCount = 1;
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            mainPanel.Controls.Add(buttonPanel, 0, 2);

            Button addButton = new Button();
            addButton.Text = "Добавить";
            addButton.Dock = DockStyle.Fill;
            addButton.Margin = new Padding(3, 3, 3, 3);
            addButton.Click += AddButton_Click;
            buttonPanel.Controls.Add(addButton, 0, 0);

            Button editButton = new Button();
            editButton.Text = "Изменить";
            editButton.Dock = DockStyle.Fill;
            editButton.Margin = new Padding(3, 3, 3, 3);
            editButton.Click += EditButton_Click;
            buttonPanel.Controls.Add(editButton, 1, 0);

            Button deleteButton = new Button();
            deleteButton.Text = "Удалить";
            deleteButton.Dock = DockStyle.Fill;
            deleteButton.Margin = new Padding(3, 3, 3, 3);
            deleteButton.Click += DeleteButton_Click;
            buttonPanel.Controls.Add(deleteButton, 2, 0);

            Button clearMonthButton = new Button();
            clearMonthButton.Text = "Очистить";
            clearMonthButton.Dock = DockStyle.Fill;
            clearMonthButton.Margin = new Padding(3, 3, 3, 3);
            clearMonthButton.Click += ClearMonthButton_Click;
            buttonPanel.Controls.Add(clearMonthButton, 3, 0);

            Button statsButton = new Button();
            statsButton.Text = "Статистика";
            statsButton.Dock = DockStyle.Fill;
            statsButton.Margin = new Padding(3, 3, 3, 3);
            statsButton.Click += StatsButton_Click;
            buttonPanel.Controls.Add(statsButton, 4, 0);

            Button saveButton = new Button();
            saveButton.Text = "Сохранить";
            saveButton.Dock = DockStyle.Fill;
            saveButton.Margin = new Padding(3, 3, 3, 3);
            saveButton.Click += SaveButton_Click;
            buttonPanel.Controls.Add(saveButton, 5, 0);

            expensesGrid = new DataGridView();
            expensesGrid.Dock = DockStyle.Fill;
            expensesGrid.AllowUserToAddRows = false;
            expensesGrid.AllowUserToDeleteRows = false;
            expensesGrid.ReadOnly = true;
            expensesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            expensesGrid.MultiSelect = false;
            expensesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            expensesGrid.RowHeadersVisible = false;
            expensesGrid.Columns.Add("NameColumn", "Название");
            expensesGrid.Columns.Add("AmountColumn", "Сумма");
            expensesGrid.Columns.Add("CategoryColumn", "Категория");
            expensesGrid.Columns.Add("DateColumn", "Дата");
            DataGridViewCheckBoxColumn requiredColumn = new DataGridViewCheckBoxColumn();
            requiredColumn.Name = "RequiredColumn";
            requiredColumn.HeaderText = "Важно";
            expensesGrid.Columns.Add(requiredColumn);
            expensesGrid.CellDoubleClick += ExpensesGrid_CellDoubleClick;
            mainPanel.Controls.Add(expensesGrid, 0, 3);

            statusStrip = new StatusStrip();
            statusStrip.Dock = DockStyle.Fill;
            statusStrip.SizingGrip = false;
            statusLabel = new ToolStripStatusLabel();
            statusStrip.Items.Add(statusLabel);
            mainPanel.Controls.Add(statusStrip, 0, 4);

            autoSaveTimer = new System.Windows.Forms.Timer();
            autoSaveTimer.Interval = 30000;
            autoSaveTimer.Tick += AutoSaveTimer_Tick;
            autoSaveTimer.Start();
        }

        private void AddCategories(ComboBox box)
        {
            ExpenseCategory[] categories = ExpenseCategoryList.GetCategories();
            int i = 0;
            while (i < categories.Length)
            {
                box.Items.Add(categories[i]);
                i++;
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            ExpenseForm form = new ExpenseForm(null);
            DialogResult result = form.ShowDialog();
            if (result == DialogResult.OK)
            {
                Expense expense = form.Expense;
                expense.Id = GetNextId();
                expenses.Add(expense);
                Log("Добавление расхода: " + ExpenseToText(expense));
                SaveData();
                RefreshGrid();
                UpdateBudget();
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            EditSelectedExpense();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Expense expense = GetSelectedExpense();
            if (expense == null)
            {
                MessageBox.Show("Выберите расход.");
                return;
            }

            DialogResult result = MessageBox.Show("Удалить расход?", "Удаление", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                expenses.Remove(expense);
                Log("Удаление расхода: " + ExpenseToText(expense));
                SaveData();
                RefreshGrid();
                UpdateBudget();
            }
        }

        private void ClearMonthButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить траты за месяц?", "Удаление", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }

            int removedCount = 0;
            DateTime month = monthPicker.Value;
            int i = expenses.Count - 1;
            while (i >= 0)
            {
                Expense expense = expenses[i];
                if (expense.Date.Month == month.Month && expense.Date.Year == month.Year)
                {
                    expenses.RemoveAt(i);
                    removedCount++;
                }
                i--;
            }

            Log("Очистка трат за месяц: " + month.ToString("MM.yyyy") + ", удалено: " + removedCount.ToString());
            SaveData();
            RefreshGrid();
            UpdateBudget();
        }

        private void StatsButton_Click(object sender, EventArgs e)
        {
            StatisticsForm form = new StatisticsForm(expenses, monthPicker.Value);
            form.ShowDialog();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            SaveData();
            MessageBox.Show("Сохранено.");
        }

        private void ExpensesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedExpense();
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            budgetWarningShown = false;
            RefreshGrid();
            UpdateBudget();
        }

        private void LimitBox_ValueChanged(object sender, EventArgs e)
        {
            if (loadingData)
            {
                return;
            }

            Log("Изменение лимита бюджета: " + limitBox.Value.ToString("0.00"));
            SaveData();
            UpdateBudget();
        }

        private void AutoSaveTimer_Tick(object sender, EventArgs e)
        {
            SaveData();
            Log("Автосохранение состояния");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveData();
            Log("Закрытие приложения");
        }

        private void EditSelectedExpense()
        {
            Expense expense = GetSelectedExpense();
            if (expense == null)
            {
                MessageBox.Show("Выберите расход.");
                return;
            }

            string oldText = ExpenseToText(expense);
            ExpenseForm form = new ExpenseForm(expense);
            DialogResult result = form.ShowDialog();
            if (result == DialogResult.OK)
            {
                Expense editedExpense = form.Expense;
                expense.Name = editedExpense.Name;
                expense.Amount = editedExpense.Amount;
                expense.Category = editedExpense.Category;
                expense.Date = editedExpense.Date;
                expense.RequiredExpense = editedExpense.RequiredExpense;
                Log("Редактирование расхода: " + oldText + " на " + ExpenseToText(expense));
                SaveData();
                RefreshGrid();
                UpdateBudget();
            }
        }

        private Expense GetSelectedExpense()
        {
            if (expensesGrid.SelectedRows.Count == 0)
            {
                return null;
            }

            DataGridViewRow row = expensesGrid.SelectedRows[0];
            return row.Tag as Expense;
        }

        private int GetNextId()
        {
            int maxId = 0;
            int i = 0;
            while (i < expenses.Count)
            {
                if (expenses[i].Id > maxId)
                {
                    maxId = expenses[i].Id;
                }
                i++;
            }
            return maxId + 1;
        }

        private void RefreshGrid()
        {
            expensesGrid.Rows.Clear();
            DateTime month = monthPicker.Value;
            string selectedCategory = categoryFilterBox.Text;

            int i = 0;
            while (i < expenses.Count)
            {
                Expense expense = expenses[i];
                bool monthOk = expense.Date.Month == month.Month && expense.Date.Year == month.Year;
                bool categoryOk = selectedCategory == allCategoriesText || expense.Category.ToString() == selectedCategory;

                if (monthOk && categoryOk)
                {
                    int rowIndex = expensesGrid.Rows.Add();
                    DataGridViewRow row = expensesGrid.Rows[rowIndex];
                    row.Cells[0].Value = expense.Name;
                    row.Cells[1].Value = expense.Amount.ToString("0.00");
                    row.Cells[2].Value = expense.Category.ToString();
                    row.Cells[3].Value = expense.Date.ToShortDateString();
                    row.Cells[4].Value = expense.RequiredExpense;
                    row.Tag = expense;
                }
                i++;
            }
        }

        private void UpdateBudget()
        {
            decimal spent = GetMonthSpent(monthPicker.Value);
            decimal limit = limitBox.Value;
            decimal balance = limit - spent;
            int progress = 0;

            if (limit > 0)
            {
                decimal percent = spent / limit * 100;
                if (percent > 100)
                {
                    progress = 100;
                }
                else
                {
                    progress = (int)percent;
                }
            }

            budgetProgressBar.Value = progress;
            percentLabel.Text = progress.ToString() + "%";
            balanceLabel.Text = "Траты: " + spent.ToString("0.00") + " руб. Остаток: " + balance.ToString("0.00") + " руб.";

            if (limit > 0 && spent > limit)
            {
                decimal over = spent - limit;
                statusStrip.BackColor = Color.LightCoral;
                statusLabel.Text = "Превышение: " + over.ToString("0.00") + " руб.";
                if (!budgetWarningShown)
                {
                    Log("Превышение бюджета: " + over.ToString("0.00"));
                    MessageBox.Show("Лимит превышен на " + over.ToString("0.00") + " руб.");
                    budgetWarningShown = true;
                }
            }
            else
            {
                statusStrip.BackColor = SystemColors.Control;
                statusLabel.Text = "В пределах лимита";
                budgetWarningShown = false;
            }
        }

        private decimal GetMonthSpent(DateTime month)
        {
            decimal sum = 0;
            int i = 0;
            while (i < expenses.Count)
            {
                Expense expense = expenses[i];
                if (expense.Date.Month == month.Month && expense.Date.Year == month.Year)
                {
                    sum += expense.Amount;
                }
                i++;
            }
            return sum;
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(dataFileName))
                {
                    string text = File.ReadAllText(dataFileName);
                    loadingData = true;
                    BudgetData data = JsonSerializer.Deserialize<BudgetData>(text, CreateJsonOptions());
                    if (data != null)
                    {
                        if (data.Expenses != null)
                        {
                            expenses = data.Expenses;
                        }
                        limitBox.Value = data.MonthlyLimit;
                    }
                    loadingData = false;
                    Log("Загрузка из файла");
                }
            }
            catch (Exception ex)
            {
                loadingData = false;
                MessageBox.Show("Ошибка загрузки файла: " + ex.Message);
                Log("Ошибка загрузки файла: " + ex.Message);
            }
        }

        private void SaveData()
        {
            try
            {
                BudgetData data = new BudgetData();
                data.Expenses = expenses;
                data.MonthlyLimit = limitBox.Value;
                string text = JsonSerializer.Serialize(data, CreateJsonOptions());
                File.WriteAllText(dataFileName, text);
                Log("Сохранение в файл");
            }
            catch (Exception ex)
            {
                Log("Ошибка сохранения файла: " + ex.Message);
            }
        }

        private void Log(string text)
        {
            try
            {
                string line = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " | " + text + Environment.NewLine;
                File.AppendAllText(logFileName, line);
            }
            catch
            {
            }
        }

        private string ExpenseToText(Expense expense)
        {
            return expense.Name + ", " + expense.Amount.ToString("0.00") + ", " + expense.Category;
        }

        private JsonSerializerOptions CreateJsonOptions()
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }
    }
}
