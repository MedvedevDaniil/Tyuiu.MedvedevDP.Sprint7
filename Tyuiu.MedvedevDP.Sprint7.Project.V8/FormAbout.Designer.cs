namespace Tyuiu.MedvedevDP.Sprint7.Project.V8
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            label1 = new Label();
            buttonOK_MDP = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.funny_klev_club_7kpn_p_smeshnie_kartinki_avatarki_net_1;
            pictureBox1.Location = new Point(12, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 190);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(176, 9);
            label1.MinimumSize = new Size(306, 135);
            label1.Name = "label1";
            label1.Size = new Size(306, 135);
            label1.TabIndex = 1;
            label1.Text = "Данный спринт делал Медведев Даниил Петрович \nГруппа: АСОиУб-25-1";
            // 
            // buttonOK_MDP
            // 
            buttonOK_MDP.Location = new Point(176, 163);
            buttonOK_MDP.MinimumSize = new Size(40, 27);
            buttonOK_MDP.Name = "buttonOK_MDP";
            buttonOK_MDP.Size = new Size(306, 27);
            buttonOK_MDP.TabIndex = 2;
            buttonOK_MDP.Text = "OK";
            buttonOK_MDP.UseVisualStyleBackColor = true;
            buttonOK_MDP.Click += buttonOK_MDP_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(494, 211);
            Controls.Add(buttonOK_MDP);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            Load += FormAbout_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Button buttonOK_MDP;
    }
}