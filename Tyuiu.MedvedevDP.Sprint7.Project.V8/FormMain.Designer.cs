namespace Tyuiu.MedvedevDP.Sprint7.Project.V8
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelOther_MDP = new Panel();
            dataGridViewDrivers_MDP = new DataGridView();
            openFileDialog_MDP = new OpenFileDialog();
            buttonAbout_MDP = new Button();
            buttonAddDriver_MDP = new Button();
            buttonEditDriver_MDP = new Button();
            buttonDeleteDriver_MDP = new Button();
            buttonSortDriver_MDP = new Button();
            buttonSaveDriver_MDP = new Button();
            buttonLoadDriver_MDP = new Button();
            panelButtons_MDP = new Panel();
            groupBox4 = new GroupBox();
            textBoxStatistics_MDP = new TextBox();
            buttonStatistics_MDP = new Button();
            groupBox2 = new GroupBox();
            buttonSearchDriver_MDP = new Button();
            textBoxMaxExperience_MDP = new TextBox();
            labelSearch_MDP = new Label();
            textBoxSearch_MDP = new TextBox();
            textBoxMinExperience_MDP = new TextBox();
            label2 = new Label();
            label1 = new Label();
            buttonFilterDriver_MDP = new Button();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            saveFileDialog_MDP = new SaveFileDialog();
            toolTip_MDP = new ToolTip(components);
            panelOther_MDP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDrivers_MDP).BeginInit();
            panelButtons_MDP.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panelOther_MDP
            // 
            panelOther_MDP.Controls.Add(dataGridViewDrivers_MDP);
            panelOther_MDP.Dock = DockStyle.Fill;
            panelOther_MDP.Location = new Point(0, 180);
            panelOther_MDP.Name = "panelOther_MDP";
            panelOther_MDP.Size = new Size(1059, 353);
            panelOther_MDP.TabIndex = 1;
            // 
            // dataGridViewDrivers_MDP
            // 
            dataGridViewDrivers_MDP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDrivers_MDP.Dock = DockStyle.Fill;
            dataGridViewDrivers_MDP.Location = new Point(0, 0);
            dataGridViewDrivers_MDP.Name = "dataGridViewDrivers_MDP";
            dataGridViewDrivers_MDP.ReadOnly = true;
            dataGridViewDrivers_MDP.Size = new Size(1059, 353);
            dataGridViewDrivers_MDP.TabIndex = 0;
            // 
            // openFileDialog_MDP
            // 
            openFileDialog_MDP.FileName = "openFileDialog1";
            // 
            // buttonAbout_MDP
            // 
            buttonAbout_MDP.BackgroundImage = Properties.Resources.images;
            buttonAbout_MDP.BackgroundImageLayout = ImageLayout.Zoom;
            buttonAbout_MDP.Location = new Point(974, 47);
            buttonAbout_MDP.Name = "buttonAbout_MDP";
            buttonAbout_MDP.Size = new Size(73, 66);
            buttonAbout_MDP.TabIndex = 0;
            toolTip_MDP.SetToolTip(buttonAbout_MDP, "Информаиця");
            buttonAbout_MDP.UseVisualStyleBackColor = true;
            buttonAbout_MDP.Click += buttonAbout_MDP_Click;
            // 
            // buttonAddDriver_MDP
            // 
            buttonAddDriver_MDP.Location = new Point(6, 17);
            buttonAddDriver_MDP.Name = "buttonAddDriver_MDP";
            buttonAddDriver_MDP.Size = new Size(71, 37);
            buttonAddDriver_MDP.TabIndex = 1;
            buttonAddDriver_MDP.Text = "Добавить";
            toolTip_MDP.SetToolTip(buttonAddDriver_MDP, "Добавить данные о водителе");
            buttonAddDriver_MDP.UseVisualStyleBackColor = true;
            buttonAddDriver_MDP.Click += buttonAddDriver_MDP_Click;
            // 
            // buttonEditDriver_MDP
            // 
            buttonEditDriver_MDP.Location = new Point(83, 19);
            buttonEditDriver_MDP.Name = "buttonEditDriver_MDP";
            buttonEditDriver_MDP.Size = new Size(71, 35);
            buttonEditDriver_MDP.TabIndex = 2;
            buttonEditDriver_MDP.Text = "Изменить";
            toolTip_MDP.SetToolTip(buttonEditDriver_MDP, "Изменить данные о водителе");
            buttonEditDriver_MDP.UseVisualStyleBackColor = true;
            buttonEditDriver_MDP.Click += buttonEditDriver_MDP_Click;
            // 
            // buttonDeleteDriver_MDP
            // 
            buttonDeleteDriver_MDP.Location = new Point(6, 68);
            buttonDeleteDriver_MDP.Name = "buttonDeleteDriver_MDP";
            buttonDeleteDriver_MDP.Size = new Size(71, 34);
            buttonDeleteDriver_MDP.TabIndex = 3;
            buttonDeleteDriver_MDP.Text = "Удалить";
            toolTip_MDP.SetToolTip(buttonDeleteDriver_MDP, "Удалить данные о водителе");
            buttonDeleteDriver_MDP.UseVisualStyleBackColor = true;
            buttonDeleteDriver_MDP.Click += buttonDeleteDriver_MDP_Click;
            // 
            // buttonSortDriver_MDP
            // 
            buttonSortDriver_MDP.Location = new Point(83, 68);
            buttonSortDriver_MDP.Name = "buttonSortDriver_MDP";
            buttonSortDriver_MDP.Size = new Size(90, 34);
            buttonSortDriver_MDP.TabIndex = 5;
            buttonSortDriver_MDP.Text = "Сортировать ";
            toolTip_MDP.SetToolTip(buttonSortDriver_MDP, "Сортировка по окладу");
            buttonSortDriver_MDP.UseVisualStyleBackColor = true;
            buttonSortDriver_MDP.Click += buttonSortDriver_MDP_Click;
            // 
            // buttonSaveDriver_MDP
            // 
            buttonSaveDriver_MDP.BackgroundImage = Properties.Resources._25398;
            buttonSaveDriver_MDP.BackgroundImageLayout = ImageLayout.Zoom;
            buttonSaveDriver_MDP.Location = new Point(196, 24);
            buttonSaveDriver_MDP.Name = "buttonSaveDriver_MDP";
            buttonSaveDriver_MDP.Size = new Size(46, 42);
            buttonSaveDriver_MDP.TabIndex = 6;
            toolTip_MDP.SetToolTip(buttonSaveDriver_MDP, "Сохранить изменения в csv");
            buttonSaveDriver_MDP.UseVisualStyleBackColor = true;
            buttonSaveDriver_MDP.Click += buttonSaveDriver_MDP_Click;
            // 
            // buttonLoadDriver_MDP
            // 
            buttonLoadDriver_MDP.BackgroundImage = Properties.Resources._170289;
            buttonLoadDriver_MDP.BackgroundImageLayout = ImageLayout.Zoom;
            buttonLoadDriver_MDP.Location = new Point(274, 25);
            buttonLoadDriver_MDP.Name = "buttonLoadDriver_MDP";
            buttonLoadDriver_MDP.Size = new Size(48, 41);
            buttonLoadDriver_MDP.TabIndex = 7;
            toolTip_MDP.SetToolTip(buttonLoadDriver_MDP, "Открыть другой файл");
            buttonLoadDriver_MDP.UseVisualStyleBackColor = true;
            buttonLoadDriver_MDP.Click += buttonLoadDriver_MDP_Click;
            // 
            // panelButtons_MDP
            // 
            panelButtons_MDP.Controls.Add(buttonAbout_MDP);
            panelButtons_MDP.Controls.Add(groupBox4);
            panelButtons_MDP.Controls.Add(buttonStatistics_MDP);
            panelButtons_MDP.Controls.Add(groupBox2);
            panelButtons_MDP.Controls.Add(groupBox1);
            panelButtons_MDP.Dock = DockStyle.Top;
            panelButtons_MDP.Location = new Point(0, 0);
            panelButtons_MDP.Name = "panelButtons_MDP";
            panelButtons_MDP.Size = new Size(1059, 180);
            panelButtons_MDP.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(textBoxStatistics_MDP);
            groupBox4.Location = new Point(599, 16);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(359, 119);
            groupBox4.TabIndex = 16;
            groupBox4.TabStop = false;
            groupBox4.Text = "Статистика";
            // 
            // textBoxStatistics_MDP
            // 
            textBoxStatistics_MDP.BackColor = SystemColors.Menu;
            textBoxStatistics_MDP.BorderStyle = BorderStyle.None;
            textBoxStatistics_MDP.Dock = DockStyle.Fill;
            textBoxStatistics_MDP.Location = new Point(3, 19);
            textBoxStatistics_MDP.Multiline = true;
            textBoxStatistics_MDP.Name = "textBoxStatistics_MDP";
            textBoxStatistics_MDP.ReadOnly = true;
            textBoxStatistics_MDP.Size = new Size(353, 97);
            textBoxStatistics_MDP.TabIndex = 15;
            // 
            // buttonStatistics_MDP
            // 
            buttonStatistics_MDP.Location = new Point(634, 138);
            buttonStatistics_MDP.Name = "buttonStatistics_MDP";
            buttonStatistics_MDP.Size = new Size(294, 27);
            buttonStatistics_MDP.TabIndex = 14;
            buttonStatistics_MDP.Text = "Отобразить";
            toolTip_MDP.SetToolTip(buttonStatistics_MDP, "Статистика");
            buttonStatistics_MDP.UseVisualStyleBackColor = true;
            buttonStatistics_MDP.Click += buttonStatistics_MDP_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonSearchDriver_MDP);
            groupBox2.Controls.Add(textBoxMaxExperience_MDP);
            groupBox2.Controls.Add(labelSearch_MDP);
            groupBox2.Controls.Add(textBoxSearch_MDP);
            groupBox2.Controls.Add(textBoxMinExperience_MDP);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(buttonFilterDriver_MDP);
            groupBox2.Location = new Point(356, 16);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(237, 135);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Фильтрация ";
            // 
            // buttonSearchDriver_MDP
            // 
            buttonSearchDriver_MDP.Location = new Point(149, 82);
            buttonSearchDriver_MDP.Name = "buttonSearchDriver_MDP";
            buttonSearchDriver_MDP.Size = new Size(57, 22);
            buttonSearchDriver_MDP.TabIndex = 4;
            buttonSearchDriver_MDP.Text = "Найти";
            toolTip_MDP.SetToolTip(buttonSearchDriver_MDP, "Поиск по ФИО");
            buttonSearchDriver_MDP.UseVisualStyleBackColor = true;
            buttonSearchDriver_MDP.Click += buttonSearchDriver_MDP_Click;
            // 
            // textBoxMaxExperience_MDP
            // 
            textBoxMaxExperience_MDP.Location = new Point(79, 53);
            textBoxMaxExperience_MDP.Name = "textBoxMaxExperience_MDP";
            textBoxMaxExperience_MDP.Size = new Size(53, 23);
            textBoxMaxExperience_MDP.TabIndex = 15;
            // 
            // labelSearch_MDP
            // 
            labelSearch_MDP.AutoSize = true;
            labelSearch_MDP.Location = new Point(149, 0);
            labelSearch_MDP.Name = "labelSearch_MDP";
            labelSearch_MDP.Size = new Size(42, 15);
            labelSearch_MDP.TabIndex = 9;
            labelSearch_MDP.Text = "Поиск";
            labelSearch_MDP.Click += labelSearch_MDP_Click;
            // 
            // textBoxSearch_MDP
            // 
            textBoxSearch_MDP.Location = new Point(149, 23);
            textBoxSearch_MDP.Name = "textBoxSearch_MDP";
            textBoxSearch_MDP.Size = new Size(57, 23);
            textBoxSearch_MDP.TabIndex = 8;
            // 
            // textBoxMinExperience_MDP
            // 
            textBoxMinExperience_MDP.Location = new Point(79, 23);
            textBoxMinExperience_MDP.Name = "textBoxMinExperience_MDP";
            textBoxMinExperience_MDP.Size = new Size(53, 23);
            textBoxMinExperience_MDP.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 52);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 13;
            label2.Text = "Макс.стаж";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 26);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 12;
            label1.Text = "Мин.стаж";
            // 
            // buttonFilterDriver_MDP
            // 
            buttonFilterDriver_MDP.Location = new Point(55, 79);
            buttonFilterDriver_MDP.Name = "buttonFilterDriver_MDP";
            buttonFilterDriver_MDP.Size = new Size(77, 24);
            buttonFilterDriver_MDP.TabIndex = 11;
            buttonFilterDriver_MDP.Text = "Выполнить";
            toolTip_MDP.SetToolTip(buttonFilterDriver_MDP, "Фильтрация по стажу");
            buttonFilterDriver_MDP.UseVisualStyleBackColor = true;
            buttonFilterDriver_MDP.Click += buttonFilterDriver_MDP_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(buttonAddDriver_MDP);
            groupBox1.Controls.Add(buttonEditDriver_MDP);
            groupBox1.Controls.Add(buttonDeleteDriver_MDP);
            groupBox1.Controls.Add(buttonSortDriver_MDP);
            groupBox1.Controls.Add(buttonSaveDriver_MDP);
            groupBox1.Controls.Add(buttonLoadDriver_MDP);
            groupBox1.Location = new Point(9, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(341, 140);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Работа с файлом";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(274, 0);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 17;
            label4.Text = "Загрузить";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(185, 0);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 16;
            label3.Text = "Сохранить";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 533);
            Controls.Add(panelOther_MDP);
            Controls.Add(panelButtons_MDP);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MinimumSize = new Size(816, 489);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 7 | Вариант 8 | Медведев Д.П.";
            Load += FormMain_Load;
            panelOther_MDP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDrivers_MDP).EndInit();
            panelButtons_MDP.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelOther_MDP;
        private OpenFileDialog openFileDialog_MDP;
        private Button buttonAbout_MDP;
        private Button buttonAddDriver_MDP;
        private Button buttonEditDriver_MDP;
        private Button buttonDeleteDriver_MDP;
        private Button buttonSortDriver_MDP;
        private Button buttonSaveDriver_MDP;
        private Button buttonLoadDriver_MDP;
        private Panel panelButtons_MDP;
        private SaveFileDialog saveFileDialog_MDP;
        private DataGridView dataGridViewDrivers_MDP;
        private GroupBox groupBox1;
        private ToolTip toolTip_MDP;
        private Button buttonFilterDriver_MDP;
        private GroupBox groupBox2;
        private TextBox textBoxMaxExperience_MDP;
        private TextBox textBoxMinExperience_MDP;
        private Label label2;
        private Label label1;
        private Button buttonStatistics_MDP;
        private GroupBox groupBox4;
        private TextBox textBoxStatistics_MDP;
        private Button buttonSearchDriver_MDP;
        private Label labelSearch_MDP;
        private TextBox textBoxSearch_MDP;
        private Label label3;
        private Label label4;
    }
}