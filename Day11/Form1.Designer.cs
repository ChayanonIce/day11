namespace day11
{
    partial class Form1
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
            button1 = new Button();
            showresult = new TextBox();
            showlist = new ComboBox();
            button2 = new Button();
            showlist2 = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(40, 41);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "ค้นหา";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // showresult
            // 
            showresult.Location = new Point(40, 69);
            showresult.Multiline = true;
            showresult.Name = "showresult";
            showresult.Size = new Size(622, 372);
            showresult.TabIndex = 2;
            // 
            // showlist
            // 
            showlist.FormattingEnabled = true;
            showlist.Items.AddRange(new object[] { "Name", "Surname", "Email", "Province", "Major" });
            showlist.Location = new Point(40, 12);
            showlist.Name = "showlist";
            showlist.Size = new Size(121, 23);
            showlist.TabIndex = 3;
            showlist.Text = "Name";
            // 
            // button2
            // 
            button2.Location = new Point(557, 40);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 4;
            button2.Text = "All";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // showlist2
            // 
            showlist2.FormattingEnabled = true;
            showlist2.Items.AddRange(new object[] { "Name", "Surname", "Email", "Province", "Major" });
            showlist2.Location = new Point(167, 12);
            showlist2.Name = "showlist2";
            showlist2.Size = new Size(121, 23);
            showlist2.TabIndex = 5;
            showlist2.Text = "All";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(showlist2);
            Controls.Add(button2);
            Controls.Add(showlist);
            Controls.Add(showresult);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private TextBox showresult;
        private ComboBox showlist;
        private Button button2;
        private ComboBox showlist2;
    }
}
