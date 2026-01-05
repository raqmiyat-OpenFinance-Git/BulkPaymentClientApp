namespace BulkPaymentClientApp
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
            label1 = new Label();
            txtNoOfPayments = new TextBox();
            txtCsvPath = new TextBox();
            label2 = new Label();
            btnStart = new Button();
            txtLog = new RichTextBox();
            btnBrowseCsv = new Button();
            txtSeqNbr = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 52);
            label1.Name = "label1";
            label1.Size = new Size(98, 15);
            label1.TabIndex = 0;
            label1.Text = "No. of Payments:";
            // 
            // txtNoOfPayments
            // 
            txtNoOfPayments.Location = new Point(208, 50);
            txtNoOfPayments.Margin = new Padding(3, 2, 3, 2);
            txtNoOfPayments.Name = "txtNoOfPayments";
            txtNoOfPayments.Size = new Size(89, 23);
            txtNoOfPayments.TabIndex = 1;
            // 
            // txtCsvPath
            // 
            txtCsvPath.Location = new Point(208, 87);
            txtCsvPath.Margin = new Padding(3, 2, 3, 2);
            txtCsvPath.Name = "txtCsvPath";
            txtCsvPath.Size = new Size(432, 23);
            txtCsvPath.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(84, 87);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 2;
            label2.Text = "Csv File Path:";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(123, 160);
            btnStart.Margin = new Padding(3, 2, 3, 2);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(82, 22);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(85, 222);
            txtLog.Margin = new Padding(3, 2, 3, 2);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(520, 91);
            txtLog.TabIndex = 5;
            txtLog.Text = "";
            // 
            // btnBrowseCsv
            // 
            btnBrowseCsv.Location = new Point(309, 158);
            btnBrowseCsv.Margin = new Padding(3, 2, 3, 2);
            btnBrowseCsv.Name = "btnBrowseCsv";
            btnBrowseCsv.Size = new Size(110, 22);
            btnBrowseCsv.TabIndex = 6;
            btnBrowseCsv.Text = "Browse Csv File";
            btnBrowseCsv.UseVisualStyleBackColor = true;
            btnBrowseCsv.Click += btnBrowseCsv_Click;
            // 
            // txtSeqNbr
            // 
            txtSeqNbr.Location = new Point(432, 52);
            txtSeqNbr.Margin = new Padding(3, 2, 3, 2);
            txtSeqNbr.Name = "txtSeqNbr";
            txtSeqNbr.Size = new Size(89, 23);
            txtSeqNbr.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(308, 54);
            label3.Name = "label3";
            label3.Size = new Size(108, 15);
            label3.TabIndex = 7;
            label3.Text = "Sequence Number:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(txtSeqNbr);
            Controls.Add(label3);
            Controls.Add(btnBrowseCsv);
            Controls.Add(txtLog);
            Controls.Add(btnStart);
            Controls.Add(txtCsvPath);
            Controls.Add(label2);
            Controls.Add(txtNoOfPayments);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNoOfPayments;
        private TextBox txtCsvPath;
        private Label label2;
        private Button btnStart;
        private RichTextBox txtLog;
        private Button btnBrowseCsv;
        private TextBox txtSeqNbr;
        private Label label3;
    }
}
