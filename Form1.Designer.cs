namespace WinFormsApp3
{
    partial class frmElectro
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
            txtPrev = new TextBox();
            txtCurrent = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTariff = new TextBox();
            lblPay = new Label();
            label6 = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 19);
            label1.Name = "label1";
            label1.Size = new Size(166, 21);
            label1.TabIndex = 0;
            label1.Text = "Попередні показники";
            // 
            // txtPrev
            // 
            txtPrev.Location = new Point(198, 11);
            txtPrev.Name = "txtPrev";
            txtPrev.Size = new Size(262, 29);
            txtPrev.TabIndex = 1;
            // 
            // txtCurrent
            // 
            txtCurrent.Location = new Point(198, 46);
            txtCurrent.Name = "txtCurrent";
            txtCurrent.Size = new Size(262, 29);
            txtCurrent.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 54);
            label2.Name = "label2";
            label2.Size = new Size(148, 21);
            label2.TabIndex = 3;
            label2.Text = "Поточні показники";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 94);
            label3.Name = "label3";
            label3.Size = new Size(43, 21);
            label3.TabIndex = 4;
            label3.Text = "Ціна";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(75, 94);
            label4.Name = "label4";
            label4.Size = new Size(157, 21);
            label4.TabIndex = 5;
            label4.Text = "тарифа (грн/кВт·год)";
            // 
            // txtTariff
            // 
            txtTariff.Location = new Point(238, 86);
            txtTariff.Name = "txtTariff";
            txtTariff.Size = new Size(222, 29);
            txtTariff.TabIndex = 6;
            txtTariff.Text = "0,90";
            // 
            // lblPay
            // 
            lblPay.AutoSize = true;
            lblPay.Location = new Point(238, 136);
            lblPay.Name = "lblPay";
            lblPay.Size = new Size(52, 21);
            lblPay.TabIndex = 7;
            lblPay.Text = "label5";
            lblPay.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 136);
            label6.Name = "label6";
            label6.Size = new Size(82, 21);
            label6.TabIndex = 8;
            label6.Text = "До сплати";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(33, 192);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(115, 32);
            btnCalc.TabIndex = 9;
            btnCalc.Text = "Розрахунок";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(454, 192);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(115, 32);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmElectro
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(581, 236);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(label6);
            Controls.Add(lblPay);
            Controls.Add(txtTariff);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtCurrent);
            Controls.Add(txtPrev);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmElectro";
            Text = "Електроенергія";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPrev;
        private TextBox txtCurrent;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTariff;
        private Label lblPay;
        private Label label6;
        private Button btnCalc;
        private Button btnExit;
    }
}
