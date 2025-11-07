namespace calculater
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblFirst = new Label();
            txtFirst = new TextBox();
            lblOperation = new Label();
            cmbOperation = new ComboBox();
            lblSecond = new Label();
            txtSecond = new TextBox();
            lblEqual = new Label();
            txtResult = new TextBox();
            btnEqual = new Button();
            btnAdd1 = new Button();
            btnAdd5 = new Button();
            btnAdd10 = new Button();
            btnSub1 = new Button();
            btnSub5 = new Button();
            btnSub10 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(140, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(214, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Simple Calculator";
            // 
            // lblFirst
            // 
            lblFirst.AutoSize = true;
            lblFirst.Location = new Point(28, 66);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(91, 20);
            lblFirst.TabIndex = 1;
            lblFirst.Text = "First number";
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(30, 100);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(80, 27);
            txtFirst.TabIndex = 2;
            // 
            // lblOperation
            // 
            lblOperation.AutoSize = true;
            lblOperation.Location = new Point(125, 66);
            lblOperation.Name = "lblOperation";
            lblOperation.Size = new Size(76, 20);
            lblOperation.TabIndex = 3;
            lblOperation.Text = "Operation";
            // 
            // cmbOperation
            // 
            cmbOperation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOperation.FormattingEnabled = true;
            cmbOperation.Location = new Point(130, 100);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(60, 28);
            cmbOperation.TabIndex = 4;
            // 
            // lblSecond
            // 
            lblSecond.AutoSize = true;
            lblSecond.Location = new Point(207, 66);
            lblSecond.Name = "lblSecond";
            lblSecond.Size = new Size(113, 20);
            lblSecond.TabIndex = 5;
            lblSecond.Text = "Second number";
            // 
            // txtSecond
            // 
            txtSecond.Location = new Point(210, 100);
            txtSecond.Name = "txtSecond";
            txtSecond.Size = new Size(80, 27);
            txtSecond.TabIndex = 6;
            // 
            // lblEqual
            // 
            lblEqual.AutoSize = true;
            lblEqual.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEqual.Location = new Point(300, 100);
            lblEqual.Name = "lblEqual";
            lblEqual.Size = new Size(25, 25);
            lblEqual.TabIndex = 7;
            lblEqual.Text = "=";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(330, 100);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(80, 27);
            txtResult.TabIndex = 8;
            // 
            // btnEqual
            // 
            btnEqual.Location = new Point(420, 100);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(40, 23);
            btnEqual.TabIndex = 9;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = true;
            btnEqual.Click += btnEqual_Click;
            // 
            // btnAdd1
            // 
            btnAdd1.BackColor = Color.LightBlue;
            btnAdd1.Location = new Point(50, 160);
            btnAdd1.Name = "btnAdd1";
            btnAdd1.Size = new Size(60, 30);
            btnAdd1.TabIndex = 10;
            btnAdd1.Text = "+1";
            btnAdd1.UseVisualStyleBackColor = false;
            btnAdd1.Click += btnAdd1_Click;
            // 
            // btnAdd5
            // 
            btnAdd5.BackColor = Color.LightBlue;
            btnAdd5.Location = new Point(120, 160);
            btnAdd5.Name = "btnAdd5";
            btnAdd5.Size = new Size(60, 30);
            btnAdd5.TabIndex = 11;
            btnAdd5.Text = "+5";
            btnAdd5.UseVisualStyleBackColor = false;
            btnAdd5.Click += btnAdd5_Click;
            // 
            // btnAdd10
            // 
            btnAdd10.BackColor = Color.LightBlue;
            btnAdd10.Location = new Point(190, 160);
            btnAdd10.Name = "btnAdd10";
            btnAdd10.Size = new Size(60, 30);
            btnAdd10.TabIndex = 12;
            btnAdd10.Text = "+10";
            btnAdd10.UseVisualStyleBackColor = false;
            btnAdd10.Click += btnAdd10_Click;
            // 
            // btnSub1
            // 
            btnSub1.BackColor = Color.MistyRose;
            btnSub1.Location = new Point(260, 160);
            btnSub1.Name = "btnSub1";
            btnSub1.Size = new Size(60, 30);
            btnSub1.TabIndex = 13;
            btnSub1.Text = "-1";
            btnSub1.UseVisualStyleBackColor = false;
            btnSub1.Click += btnSub1_Click;
            // 
            // btnSub5
            // 
            btnSub5.BackColor = Color.MistyRose;
            btnSub5.Location = new Point(330, 160);
            btnSub5.Name = "btnSub5";
            btnSub5.Size = new Size(60, 30);
            btnSub5.TabIndex = 14;
            btnSub5.Text = "-5";
            btnSub5.UseVisualStyleBackColor = false;
            btnSub5.Click += btnSub5_Click;
            // 
            // btnSub10
            // 
            btnSub10.BackColor = Color.MistyRose;
            btnSub10.Location = new Point(400, 160);
            btnSub10.Name = "btnSub10";
            btnSub10.Size = new Size(60, 30);
            btnSub10.TabIndex = 15;
            btnSub10.Text = "-10";
            btnSub10.UseVisualStyleBackColor = false;
            btnSub10.Click += btnSub10_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(330, 66);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 16;
            label1.Text = "Result";
            // 
            // Form1
            // 
            ClientSize = new Size(503, 279);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(lblFirst);
            Controls.Add(txtFirst);
            Controls.Add(lblOperation);
            Controls.Add(cmbOperation);
            Controls.Add(lblSecond);
            Controls.Add(txtSecond);
            Controls.Add(lblEqual);
            Controls.Add(txtResult);
            Controls.Add(btnEqual);
            Controls.Add(btnAdd1);
            Controls.Add(btnAdd5);
            Controls.Add(btnAdd10);
            Controls.Add(btnSub1);
            Controls.Add(btnSub5);
            Controls.Add(btnSub10);
            Name = "Form1";
            Text = "Simple Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.TextBox txtFirst;
        private System.Windows.Forms.Label lblOperation;
        private System.Windows.Forms.ComboBox cmbOperation;
        private System.Windows.Forms.Label lblSecond;
        private System.Windows.Forms.TextBox txtSecond;
        private System.Windows.Forms.Label lblEqual;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnEqual;
        private System.Windows.Forms.Button btnAdd1;
        private System.Windows.Forms.Button btnAdd5;
        private System.Windows.Forms.Button btnAdd10;
        private System.Windows.Forms.Button btnSub1;
        private System.Windows.Forms.Button btnSub5;
        private System.Windows.Forms.Button btnSub10;
        private Label label1;
    }
}
