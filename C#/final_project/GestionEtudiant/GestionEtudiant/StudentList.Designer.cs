namespace GestionEtudiant
{
    partial class StudentList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentList));
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mENUToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aDDSTUDENTSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lISTOFSTUDENTSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mONEYToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tRANSACTIONSLISTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oTHERSOPTIONSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button2 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(356, 80);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(95, 21);
            this.comboBox1.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(457, 80);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(97, 22);
            this.textBox1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(562, 80);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 26);
            this.button1.TabIndex = 2;
            this.button1.Text = "SEARCH";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // listView1
            // 
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(75, 127);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(598, 288);
            this.listView1.TabIndex = 3;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Perpetua Titling MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(71, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 23);
            this.label1.TabIndex = 4;
            this.label1.Text = "LIST OF STUDENTS";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.Font = new System.Drawing.Font("Perpetua Titling MT", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mENUToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1023, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // mENUToolStripMenuItem
            // 
            this.mENUToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDDSTUDENTSToolStripMenuItem,
            this.lISTOFSTUDENTSToolStripMenuItem,
            this.mONEYToolStripMenuItem,
            this.tRANSACTIONSLISTToolStripMenuItem,
            this.oTHERSOPTIONSToolStripMenuItem});
            this.mENUToolStripMenuItem.Name = "mENUToolStripMenuItem";
            this.mENUToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.mENUToolStripMenuItem.Text = "MENU";
            this.mENUToolStripMenuItem.Click += new System.EventHandler(this.mENUToolStripMenuItem_Click);
            // 
            // aDDSTUDENTSToolStripMenuItem
            // 
            this.aDDSTUDENTSToolStripMenuItem.Name = "aDDSTUDENTSToolStripMenuItem";
            this.aDDSTUDENTSToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.aDDSTUDENTSToolStripMenuItem.Text = "ADD STUDENTS";
            this.aDDSTUDENTSToolStripMenuItem.Click += new System.EventHandler(this.aDDSTUDENTSToolStripMenuItem_Click);
            // 
            // lISTOFSTUDENTSToolStripMenuItem
            // 
            this.lISTOFSTUDENTSToolStripMenuItem.Name = "lISTOFSTUDENTSToolStripMenuItem";
            this.lISTOFSTUDENTSToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.lISTOFSTUDENTSToolStripMenuItem.Text = "LIST OF STUDENTS";
            this.lISTOFSTUDENTSToolStripMenuItem.Click += new System.EventHandler(this.lISTOFSTUDENTSToolStripMenuItem_Click);
            // 
            // mONEYToolStripMenuItem
            // 
            this.mONEYToolStripMenuItem.Name = "mONEYToolStripMenuItem";
            this.mONEYToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.mONEYToolStripMenuItem.Text = "MONEY";
            this.mONEYToolStripMenuItem.Click += new System.EventHandler(this.mONEYToolStripMenuItem_Click);
            // 
            // tRANSACTIONSLISTToolStripMenuItem
            // 
            this.tRANSACTIONSLISTToolStripMenuItem.Name = "tRANSACTIONSLISTToolStripMenuItem";
            this.tRANSACTIONSLISTToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.tRANSACTIONSLISTToolStripMenuItem.Text = "TRANSACTIONS LIST";
            this.tRANSACTIONSLISTToolStripMenuItem.Click += new System.EventHandler(this.tRANSACTIONSLISTToolStripMenuItem_Click);
            // 
            // oTHERSOPTIONSToolStripMenuItem
            // 
            this.oTHERSOPTIONSToolStripMenuItem.Name = "oTHERSOPTIONSToolStripMenuItem";
            this.oTHERSOPTIONSToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.oTHERSOPTIONSToolStripMenuItem.Text = "OTHERS OPTIONS";
            this.oTHERSOPTIONSToolStripMenuItem.Click += new System.EventHandler(this.oTHERSOPTIONSToolStripMenuItem_Click);
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(692, 127);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(313, 287);
            this.chart1.TabIndex = 6;
            this.chart1.Text = "chart1";
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(894, 76);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(111, 26);
            this.button2.TabIndex = 7;
            this.button2.Text = "REFRESH";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // StudentList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::GestionEtudiant.Properties.Resources.datachef_gradation__3_;
            this.ClientSize = new System.Drawing.Size(1023, 442);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "StudentList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StudentList";
            this.Load += new System.EventHandler(this.StudentList_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mENUToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aDDSTUDENTSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lISTOFSTUDENTSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mONEYToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tRANSACTIONSLISTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem oTHERSOPTIONSToolStripMenuItem;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button button2;
    }
}