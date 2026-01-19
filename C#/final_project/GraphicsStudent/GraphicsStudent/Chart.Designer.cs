namespace GraphicsStudent
{
    partial class Chart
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            pictureBox6 = new PictureBox();
            label3 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            rjButton5 = new CustomControls.RJControls.RJButton();
            panel5 = new Panel();
            panel4 = new Panel();
            chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel2 = new Panel();
            label15 = new Label();
            pictureBox7 = new PictureBox();
            pictureBox5 = new PictureBox();
            rjButton3 = new CustomControls.RJControls.RJButton();
            pictureBox4 = new PictureBox();
            rjButton2 = new CustomControls.RJControls.RJButton();
            pictureBox3 = new PictureBox();
            rjButton1 = new CustomControls.RJControls.RJButton();
            panel3 = new Panel();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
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
            label3.Size = new Size(129, 18);
            label3.TabIndex = 3;
            label3.Text = "STUDENTS LIST";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-7, -11);
            panel1.Name = "panel1";
            panel1.Size = new Size(836, 54);
            panel1.TabIndex = 4;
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
            // rjButton5
            // 
            rjButton5.BackColor = Color.LimeGreen;
            rjButton5.BackgroundColor = Color.LimeGreen;
            rjButton5.BorderColor = Color.PaleVioletRed;
            rjButton5.BorderRadius = 8;
            rjButton5.BorderSize = 0;
            rjButton5.FlatAppearance.BorderSize = 0;
            rjButton5.FlatStyle = FlatStyle.Flat;
            rjButton5.Font = new Font("Perpetua Titling MT", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton5.ForeColor = Color.White;
            rjButton5.Location = new Point(509, 47);
            rjButton5.Name = "rjButton5";
            rjButton5.Size = new Size(113, 28);
            rjButton5.TabIndex = 3;
            rjButton5.Text = "REFRESH";
            rjButton5.TextColor = Color.White;
            rjButton5.UseVisualStyleBackColor = false;
            rjButton5.Click += rjButton5_Click;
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
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(chart2);
            panel4.Controls.Add(chart1);
            panel4.Controls.Add(rjButton5);
            panel4.Controls.Add(panel5);
            panel4.Location = new Point(176, 60);
            panel4.Name = "panel4";
            panel4.Size = new Size(640, 435);
            panel4.TabIndex = 7;
            // 
            // chart2
            // 
            chartArea1.Name = "ChartArea1";
            chart2.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart2.Legends.Add(legend1);
            chart2.Location = new Point(315, 103);
            chart2.Name = "chart2";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart2.Series.Add(series1);
            chart2.Size = new Size(251, 240);
            chart2.TabIndex = 5;
            chart2.Text = "chart2";
            chart2.Click += chart2_Click;
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(25, 103);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(251, 240);
            chart1.TabIndex = 4;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(64, 64, 64);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(pictureBox7);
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
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Perpetua Titling MT", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.White;
            label15.Location = new Point(42, 17);
            label15.Name = "label15";
            label15.Size = new Size(112, 13);
            label15.TabIndex = 11;
            label15.Text = "ADMINISTRATOR";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.school;
            pictureBox7.Location = new Point(3, 0);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(55, 52);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 12;
            pictureBox7.TabStop = false;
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
            rjButton3.Click += rjButton3_Click;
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
            rjButton2.Click += rjButton2_Click;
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
            rjButton1.Click += rjButton1_Click;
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
            // Chart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 519);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Name = "Chart";
            Text = "Chart";
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart2).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox6;
        private Label label3;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private CustomControls.RJControls.RJButton rjButton5;
        private Panel panel5;
        private Panel panel4;
        private Panel panel2;
        private PictureBox pictureBox5;
        private CustomControls.RJControls.RJButton rjButton3;
        private PictureBox pictureBox4;
        private CustomControls.RJControls.RJButton rjButton2;
        private PictureBox pictureBox3;
        private CustomControls.RJControls.RJButton rjButton1;
        private Panel panel3;
        private Label label2;
        private PictureBox pictureBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label label15;
        private PictureBox pictureBox7;
    }
}