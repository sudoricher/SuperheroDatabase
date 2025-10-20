namespace SuperheroDatabase
{
    partial class MainForm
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
            this.H_ID = new System.Windows.Forms.TextBox();
            this.H_Name = new System.Windows.Forms.TextBox();
            this.H_Age = new System.Windows.Forms.TextBox();
            this.H_SuperPower = new System.Windows.Forms.TextBox();
            this.H_ExamScore = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // H_ID
            // 
            this.H_ID.Location = new System.Drawing.Point(53, 50);
            this.H_ID.Margin = new System.Windows.Forms.Padding(2);
            this.H_ID.Name = "H_ID";
            this.H_ID.Size = new System.Drawing.Size(90, 20);
            this.H_ID.TabIndex = 0;
            // 
            // H_Name
            // 
            this.H_Name.Location = new System.Drawing.Point(53, 100);
            this.H_Name.Margin = new System.Windows.Forms.Padding(2);
            this.H_Name.Name = "H_Name";
            this.H_Name.Size = new System.Drawing.Size(90, 20);
            this.H_Name.TabIndex = 0;
            // 
            // H_Age
            // 
            this.H_Age.Location = new System.Drawing.Point(53, 150);
            this.H_Age.Margin = new System.Windows.Forms.Padding(2);
            this.H_Age.Name = "H_Age";
            this.H_Age.Size = new System.Drawing.Size(90, 20);
            this.H_Age.TabIndex = 2;
            // 
            // H_SuperPower
            // 
            this.H_SuperPower.Location = new System.Drawing.Point(53, 200);
            this.H_SuperPower.Margin = new System.Windows.Forms.Padding(2);
            this.H_SuperPower.Name = "H_SuperPower";
            this.H_SuperPower.Size = new System.Drawing.Size(90, 20);
            this.H_SuperPower.TabIndex = 3;
            // 
            // H_ExamScore
            // 
            this.H_ExamScore.Location = new System.Drawing.Point(53, 248);
            this.H_ExamScore.Margin = new System.Windows.Forms.Padding(2);
            this.H_ExamScore.Name = "H_ExamScore";
            this.H_ExamScore.Size = new System.Drawing.Size(90, 20);
            this.H_ExamScore.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Hero ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 89);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 141);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Age:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(55, 192);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Superpower:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(55, 239);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Exam Score:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(241, 80);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 21);
            this.button1.TabIndex = 10;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.AddBtn);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(241, 120);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 21);
            this.button2.TabIndex = 11;
            this.button2.Text = "Update";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.UpdateBtn);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(241, 160);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(90, 21);
            this.button3.TabIndex = 12;
            this.button3.Text = "View";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.ViewAllBtn);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(241, 200);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(90, 21);
            this.button4.TabIndex = 13;
            this.button4.Text = "Delete";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.DeleteBtn);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(606, 290);
            this.button5.Margin = new System.Windows.Forms.Padding(2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(153, 21);
            this.button5.TabIndex = 14;
            this.button5.Text = "Generate Summary";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.GenerateSummaryBtn);
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(376, 48);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.Height = 24;
            this.dgv.Size = new System.Drawing.Size(380, 240);
            this.dgv.TabIndex = 15;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(814, 320);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.H_ExamScore);
            this.Controls.Add(this.H_SuperPower);
            this.Controls.Add(this.H_Age);
            this.Controls.Add(this.H_Name);
            this.Controls.Add(this.H_ID);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox H_ID;
        private System.Windows.Forms.TextBox H_Name;
        private System.Windows.Forms.TextBox H_Age;
        private System.Windows.Forms.TextBox H_SuperPower;
        private System.Windows.Forms.TextBox H_ExamScore;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dgv;
    }
}

