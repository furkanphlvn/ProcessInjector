namespace Injector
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
            this.cmbProcesses = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lstDlls = new System.Windows.Forms.ListBox();
            this.btnAddDll = new System.Windows.Forms.Button();
            this.btnInject = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbProcesses
            // 
            this.cmbProcesses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProcesses.FormattingEnabled = true;
            this.cmbProcesses.Location = new System.Drawing.Point(12, 32);
            this.cmbProcesses.Name = "cmbProcesses";
            this.cmbProcesses.Size = new System.Drawing.Size(260, 21);
            this.cmbProcesses.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(278, 30);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lstDlls
            // 
            this.lstDlls.FormattingEnabled = true;
            this.lstDlls.Location = new System.Drawing.Point(12, 85);
            this.lstDlls.Name = "lstDlls";
            this.lstDlls.Size = new System.Drawing.Size(341, 95);
            this.lstDlls.TabIndex = 2;
            // 
            // btnAddDll
            // 
            this.btnAddDll.Location = new System.Drawing.Point(12, 186);
            this.btnAddDll.Name = "btnAddDll";
            this.btnAddDll.Size = new System.Drawing.Size(75, 23);
            this.btnAddDll.TabIndex = 3;
            this.btnAddDll.Text = "DLL Ekle";
            this.btnAddDll.UseVisualStyleBackColor = true;
            this.btnAddDll.Click += new System.EventHandler(this.btnAddDll_Click);
            // 
            // btnInject
            // 
            this.btnInject.BackColor = System.Drawing.Color.PaleGreen;
            this.btnInject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInject.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInject.Location = new System.Drawing.Point(12, 226);
            this.btnInject.Name = "btnInject";
            this.btnInject.Size = new System.Drawing.Size(341, 40);
            this.btnInject.TabIndex = 4;
            this.btnInject.Text = "INJECT ET";
            this.btnInject.UseVisualStyleBackColor = false;
            this.btnInject.Click += new System.EventHandler(this.btnInject_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "İşlem Seçiniz:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "DLL Listesi:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 278);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnInject);
            this.Controls.Add(this.btnAddDll);
            this.Controls.Add(this.lstDlls);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cmbProcesses);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Balbazar Internal Injector";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbProcesses;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ListBox lstDlls;
        private System.Windows.Forms.Button btnAddDll;
        private System.Windows.Forms.Button btnInject;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}