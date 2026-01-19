namespace GraphicsStudent
{
    partial class MoneyList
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
            pictureBox6 = new PictureBox();
            label3 = new Label();
            comboBox1 = new ComboBox();
            rjButton7 = new CustomControls.RJControls.RJButton();
            textBox1 = new TextBox();
            panel3 = new Panel();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            panel5 = new Panel();
            panel2 = new Panel();
            pictureBox5 = new PictureBox();
            rjButton3 = new CustomControls.RJControls.RJButton();
            pictureBox4 = new PictureBox();
            rjButton2 = new CustomControls.RJControls.RJButton();
            pictureBox3 = new PictureBox();
            rjButton1 = new CustomControls.RJControls.RJButton();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel4 = new Panel();
            rjButton4 = new CustomControls.RJControls.RJButton();
            listView1 = new ListView();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.student;
            pictureBox6.Location = new Point(3, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(40, 29);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 1;
            pictureBox6.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Perpetua Titling MT", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(49, 3);
            label3.Name = "label3";
            label3.Size = new Size(133, 18);
            label3.TabIndex = 3;
            label3.Text = "FINANCIAL LIST";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(269, 113);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 8;
            // 
            // rjButton7
            // 
            rjButton7.BackColor = Color.FromArgb(255, 192, 128);
            rjButton7.BackgroundColor = Color.FromArgb(255, 192, 128);
            rjButton7.BorderColor = Color.PaleVioletRed;
            rjButton7.BorderRadius = 8;
            rjButton7.BorderSize = 0;
            rjButton7.FlatAppearance.BorderSize = 0;
            rjButton7.FlatStyle = FlatStyle.Flat;
            rjButton7.Font = new Font("Perpetua Titling MT", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton7.ForeColor = Color.White;
            rjButton7.Location = new Point(509, 109);
            rjButton7.Name = "rjButton7";
            rjButton7.Size = new Size(96, 28);
            rjButton7.TabIndex = 7;
            rjButton7.Text = "SEARCH";
            rjButton7.TextColor = Color.White;
            rjButton7.UseVisualStyleBackColor = false;
            rjButton7.Click += rjButton7_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(396, 113);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DimGray;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(pictureBox2);
            panel3.Location = new Point(5, 43);
            panel3.Name = "panel3";
            panel3.Size = new Size(154, 52);
            panel3.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Perpetua Titling MT", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(39, 17);
            label2.Name = "label2";
            label2.Size = new Size(112, 13);
            label2.TabIndex = 3;
            label2.Text = "ADMINISTRATOR";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.school;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(55, 52);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // panel5
            // 
            panel5.BackColor = Color.DimGray;
            panel5.Controls.Add(label3);
            panel5.Controls.Add(pictureBox6);
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(640, 35);
            panel5.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(64, 64, 64);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(rjButton3);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(rjButton2);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(rjButton1);
            panel2.Location = new Point(-7, 43);
            panel2.Name = "panel2";
            panel2.Size = new Size(166, 486);
            panel2.TabIndex = 5;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.chart;
            pictureBox5.Location = new Point(16, 181);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(42, 40);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 8;
            pictureBox5.TabStop = false;
            // 
            // rjButton3
            // 
            rjButton3.BackColor = Color.FromArgb(64, 64, 64);
            rjButton3.BackgroundColor = Color.FromArgb(64, 64, 64);
            rjButton3.BorderColor = Color.PaleVioletRed;
            rjButton3.BorderRadius = 0;
            rjButton3.BorderSize = 0;
            rjButton3.FlatAppearance.BorderSize = 0;
            rjButton3.FlatStyle = FlatStyle.Flat;
            rjButton3.Font = new Font("Perpetua Titling MT", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton3.ForeColor = Color.White;
            rjButton3.Location = new Point(16, 181);
            rjButton3.Name = "rjButton3";
            rjButton3.Size = new Size(124, 40);
            rjButton3.TabIndex = 7;
            rjButton3.Text = "CHART";
            rjButton3.TextAlign = ContentAlignment.MiddleRight;
            rjButton3.TextColor = Color.White;
            rjButton3.UseVisualStyleBackColor = false;
            rjButton3.Click += rjButton3_Click_1;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_bag;
            pictureBox4.Location = new Point(16, 120);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(42, 40);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // rjButton2
            // 
            rjButton2.BackColor = Color.FromArgb(64, 64, 64);
            rjButton2.BackgroundColor = Color.FromArgb(64, 64, 64);
            rjButton2.BorderColor = Color.PaleVioletRed;
            rjButton2.BorderRadius = 0;
            rjButton2.BorderSize = 0;
            rjButton2.FlatAppearance.BorderSize = 0;
            rjButton2.FlatStyle = FlatStyle.Flat;
            rjButton2.Font = new Font("Perpetua Titling MT", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton2.ForeColor = Color.White;
            rjButton2.Location = new Point(16, 120);
            rjButton2.Name = "rjButton2";
            rjButton2.Size = new Size(124, 40);
            rjButton2.TabIndex = 5;
            rjButton2.Text = "MONEY";
            rjButton2.TextAlign = ContentAlignment.MiddleRight;
            rjButton2.TextColor = Color.White;
            rjButton2.UseVisualStyleBackColor = false;
            rjButton2.Click += rjButton2_Click_1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.read;
            pictureBox3.Location = new Point(16, 58);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(42, 40);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // rjButton1
            // 
            rjButton1.BackColor = Color.FromArgb(64, 64, 64);
            rjButton1.BackgroundColor = Color.FromArgb(64, 64, 64);
            rjButton1.BorderColor = Color.PaleVioletRed;
            rjButton1.BorderRadius = 0;
            rjButton1.BorderSize = 0;
            rjButton1.FlatAppearance.BorderSize = 0;
            rjButton1.FlatStyle = FlatStyle.Flat;
            rjButton1.Font = new Font("Perpetua Titling MT", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton1.ForeColor = Color.White;
            rjButton1.Location = new Point(16, 58);
            rjButton1.Name = "rjButton1";
            rjButton1.Size = new Size(124, 40);
            rjButton1.TabIndex = 3;
            rjButton1.Text = "STUDENTS";
            rjButton1.TextAlign = ContentAlignment.MiddleRight;
            rjButton1.TextColor = Color.White;
            rjButton1.UseVisualStyleBackColor = false;
            rjButton1.Click += rjButton1_Click_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(6, -11);
            panel1.Name = "panel1";
            panel1.Size = new Size(823, 54);
            panel1.TabIndex = 4;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.menu;
            pictureBox1.Location = new Point(229, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(29, 23);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Perpetua Titling MT", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 17);
            label1.Name = "label1";
            label1.Size = new Size(146, 23);
            label1.TabIndex = 2;
            label1.Text = "PALGSCHOOL";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(rjButton4);
            panel4.Controls.Add(listView1);
            panel4.Controls.Add(comboBox1);
            panel4.Controls.Add(rjButton7);
            panel4.Controls.Add(textBox1);
            panel4.Controls.Add(panel5);
            panel4.Location = new Point(176, 60);
            panel4.Name = "panel4";
            panel4.Size = new Size(640, 435);
            panel4.TabIndex = 7;
            panel4.Paint += panel4_Paint;
            // 
            // rjButton4
            // 
            rjButton4.BackColor = Color.Blue;
            rjButton4.BackgroundColor = Color.Blue;
            rjButton4.BorderColor = Color.PaleVioletRed;
            rjButton4.BorderRadius = 8;
            rjButton4.BorderSize = 0;
            rjButton4.FlatAppearance.BorderSize = 0;
            rjButton4.FlatStyle = FlatStyle.Flat;
            rjButton4.Font = new Font("Perpetua Titling MT", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton4.ForeColor = Color.White;
            rjButton4.Location = new Point(38, 109);
            rjButton4.Name = "rjButton4";
            rjButton4.Size = new Size(159, 28);
            rjButton4.TabIndex = 10;
            rjButton4.Text = "MAKE A PAYMENT";
            rjButton4.TextColor = Color.White;
            rjButton4.UseVisualStyleBackColor = false;
            rjButton4.Click += rjButton4_Click;
            // 
            // listView1
            // 
            listView1.Font = new Font("Perpetua Titling MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(38, 149);
            listView1.Name = "listView1";
            listView1.Size = new Size(563, 269);
            listView1.TabIndex = 9;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // MoneyList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 519);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Name = "MoneyList";
            Text = "List of Transactions";
            Load += MoneyList_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox6;
        private Label label3;
        private ComboBox comboBox1;
        private CustomControls.RJControls.RJButton rjButton7;
        private TextBox textBox1;
        private Panel panel3;
        private Label label2;
        private PictureBox pictureBox2;
        private Panel panel5;
        private Panel panel2;
        private PictureBox pictureBox5;
        private CustomControls.RJControls.RJButton rjButton3;
        private PictureBox pictureBox4;
        private CustomControls.RJControls.RJButton rjButton2;
        private PictureBox pictureBox3;
        private CustomControls.RJControls.RJButton rjButton1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel4;
        private ListView listView1;
        private CustomControls.RJControls.RJButton rjButton4;
    }
}