using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.MedvedevDP.Sprint7.Project.V8.Lib;

namespace Tyuiu.MedvedevDP.Sprint7.Project.V8
{
    public partial class FormInput : Form
    {
        public Driver Driver { get; private set; }

        public FormInput(Driver driver = null)
        {
            InitializeComponent();
            Driver = driver ?? new Driver();

            if (driver != null)
            {
                textBoxTabNumber_MDP.Text = driver.TabNumber;
                textBoxLastName_MDP.Text = driver.LastName;
                textBoxFirstName_MDP.Text = driver.FirstName;
                textBoxMiddleName_MDP.Text = driver.MiddleName;
                dateTimePickerBirthDate_MDP.Value = driver.BirthDate;
                textBoxExperience_MDP.Text = driver.Experience.ToString();
                textBoxSalary_MDP.Text = driver.Salary.ToString();
            }
        }

        private void buttonSave_PII_Click(object sender, EventArgs e)
        {
            Driver.TabNumber = textBoxTabNumber_MDP.Text;
            Driver.LastName = textBoxLastName_MDP.Text;
            Driver.FirstName = textBoxFirstName_MDP.Text;
            Driver.MiddleName = textBoxMiddleName_MDP.Text;
            Driver.BirthDate = dateTimePickerBirthDate_MDP.Value;
            Driver.Experience = int.Parse(textBoxExperience_MDP.Text);
            Driver.Salary = decimal.Parse(textBoxSalary_MDP.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_MDP_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSave_MDP_Click(object sender, EventArgs e)
        {
            Driver.TabNumber = textBoxTabNumber_MDP.Text;
            Driver.LastName = textBoxLastName_MDP.Text;
            Driver.FirstName = textBoxFirstName_MDP.Text;
            Driver.MiddleName = textBoxMiddleName_MDP.Text;
            Driver.BirthDate = dateTimePickerBirthDate_MDP.Value;
            Driver.Experience = int.Parse(textBoxExperience_MDP.Text);
            Driver.Salary = decimal.Parse(textBoxSalary_MDP.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}