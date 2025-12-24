using System;
using System.Windows.Forms;
using Tyuiu.MedvedevDP.Sprint7.Project.V8.Lib;

namespace Tyuiu.MedvedevDP.Sprint7.Project.V8
{
    public partial class FormMain : Form
    {
        private DriverManager driverManager;
        private CSVManager csvManager;

        public FormMain()
        {
            InitializeComponent();
            driverManager = new DriverManager();
            csvManager = new CSVManager();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Можно загружать данные при старте или оставить пустым
        }

        // Общий метод обновления таблицы
        private void UpdateDataGridView()
        {
            if (driverManager.Drivers != null)
            {
                dataGridViewDrivers_MDP.DataSource = null;
                dataGridViewDrivers_MDP.DataSource = driverManager.Drivers;
                dataGridViewDrivers_MDP.Refresh();
            }
        }

        private void buttonLoadDriver_MDP_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*",
                Title = "Загрузить CSV файл"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (csvManager != null)
                    {
                        var drivers = csvManager.LoadFromCSV(openFileDialog.FileName);
                        if (drivers != null)
                        {
                            driverManager.Drivers.Clear();
                            foreach (var driver in drivers)
                            {
                                driverManager.AddDriver(driver);
                            }
                            UpdateDataGridView();
                        }
                    }
                    else
                    {
                        MessageBox.Show("CSVManager не инициализирован.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSaveDriver_MDP_Click(object sender, EventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*",
                Title = "Сохранить CSV файл"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    csvManager.SaveToCSV(driverManager.Drivers, saveFileDialog.FileName);
                    MessageBox.Show("Файл успешно сохранен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonAddDriver_MDP_Click(object sender, EventArgs e)
        {
            FormInput formInput = new FormInput();
            if (formInput.ShowDialog() == DialogResult.OK)
            {
                driverManager.AddDriver(formInput.Driver);
                UpdateDataGridView();
            }
        }

        private void buttonEditDriver_MDP_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers_MDP.SelectedRows.Count > 0)
            {
                Driver selectedDriver = (Driver)dataGridViewDrivers_MDP.SelectedRows[0].DataBoundItem;
                FormInput editForm = new FormInput(selectedDriver);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    driverManager.EditDriver(editForm.Driver);
                    UpdateDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите водителя для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteDriver_MDP_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers_MDP.SelectedRows.Count > 0)
            {
                Driver selectedDriver = (Driver)dataGridViewDrivers_MDP.SelectedRows[0].DataBoundItem;
                driverManager.DeleteDriver(selectedDriver.TabNumber);
                UpdateDataGridView();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите водителя для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearchDriver_MDP_Click(object sender, EventArgs e)
        {
            string searchTerm = textBoxSearch_MDP.Text;
            var results = driverManager.SearchDrivers(searchTerm);
            dataGridViewDrivers_MDP.DataSource = results;
        }

        private void buttonSortDriver_MDP_Click(object sender, EventArgs e)
        {
            driverManager.SortDriversBySalary();
            UpdateDataGridView();
        }

        private void buttonFilterDriver_MDP_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxMinExperience_MDP.Text, out int minExperience) &&
                int.TryParse(textBoxMaxExperience_MDP.Text, out int maxExperience))
            {
                var filteredDrivers = driverManager.FilterDriversByExperience(minExperience, maxExperience);
                dataGridViewDrivers_MDP.DataSource = filteredDrivers;
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректные значения стажа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonStatistics_MDP_Click(object sender, EventArgs e)
        {
            var statistics = driverManager.GetStatistics();

            textBoxStatistics_MDP.Text =
                $"Всего водителей:       {statistics.Count}" + Environment.NewLine +
                $"Общая зарплата:        {statistics.TotalSalary:C2}" + Environment.NewLine +
                $"Средняя зарплата:      {statistics.AverageSalary:C2}" + Environment.NewLine +
                $"Минимальная зарплата:  {statistics.MinSalary:C2}" + Environment.NewLine +
                $"Максимальная зарплата: {statistics.MaxSalary:C2}";
        }


        private void buttonAbout_MDP_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void labelSearch_MDP_Click(object sender, EventArgs e) { }
        private void buttonOpenFile_MDP_Click(object sender, EventArgs e) { }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
    }
}
