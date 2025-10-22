namespace JuegoFormula1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnl1;
        private System.Windows.Forms.Panel pnl2;
        private System.Windows.Forms.Panel pnl3;
        private System.Windows.Forms.Panel pnl4;
        private System.Windows.Forms.Panel pnl5;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRespond;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListBox lstRecords;
        private System.Windows.Forms.Label lblRecordsTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.pnl1 = new System.Windows.Forms.Panel();
            this.pnl2 = new System.Windows.Forms.Panel();
            this.pnl3 = new System.Windows.Forms.Panel();
            this.pnl4 = new System.Windows.Forms.Panel();
            this.pnl5 = new System.Windows.Forms.Panel();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnRespond = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lstRecords = new System.Windows.Forms.ListBox();
            this.lblRecordsTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnl1
            // 
            this.pnl1.BackColor = System.Drawing.Color.DarkRed;
            this.pnl1.Location = new System.Drawing.Point(20, 20);
            this.pnl1.Name = "pnl1";
            this.pnl1.Size = new System.Drawing.Size(60, 60);
            this.pnl1.TabIndex = 0;
            // 
            // pnl2
            // 
            this.pnl2.BackColor = System.Drawing.Color.DarkRed;
            this.pnl2.Location = new System.Drawing.Point(20, 90);
            this.pnl2.Name = "pnl2";
            this.pnl2.Size = new System.Drawing.Size(60, 60);
            this.pnl2.TabIndex = 1;
            // 
            // pnl3
            // 
            this.pnl3.BackColor = System.Drawing.Color.DarkRed;
            this.pnl3.Location = new System.Drawing.Point(20, 160);
            this.pnl3.Name = "pnl3";
            this.pnl3.Size = new System.Drawing.Size(60, 60);
            this.pnl3.TabIndex = 2;
            // 
            // pnl4
            // 
            this.pnl4.BackColor = System.Drawing.Color.DarkRed;
            this.pnl4.Location = new System.Drawing.Point(20, 230);
            this.pnl4.Name = "pnl4";
            this.pnl4.Size = new System.Drawing.Size(60, 60);
            this.pnl4.TabIndex = 3;
            // 
            // pnl5
            // 
            this.pnl5.BackColor = System.Drawing.Color.DarkRed;
            this.pnl5.Location = new System.Drawing.Point(20, 300);
            this.pnl5.Name = "pnl5";
            this.pnl5.Size = new System.Drawing.Size(60, 60);
            this.pnl5.TabIndex = 4;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(110, 30);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(140, 40);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnRespond
            // 
            this.btnRespond.Location = new System.Drawing.Point(110, 80);
            this.btnRespond.Name = "btnRespond";
            this.btnRespond.Size = new System.Drawing.Size(140, 40);
            this.btnRespond.TabIndex = 6;
            this.btnRespond.Text = "Responder (Space)";
            this.btnRespond.UseVisualStyleBackColor = true;
            this.btnRespond.Click += new System.EventHandler(this.btnRespond_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblResult.Location = new System.Drawing.Point(110, 170);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(118, 25);
            this.lblResult.TabIndex = 8;
            this.lblResult.Text = "Tiempo: -- s";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(110, 140);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 20);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Listo.";
            // 
            // lstRecords
            // 
            this.lstRecords.FormattingEnabled = true;
            this.lstRecords.ItemHeight = 20;
            this.lstRecords.Location = new System.Drawing.Point(110, 220);
            this.lstRecords.Name = "lstRecords";
            this.lstRecords.Size = new System.Drawing.Size(140, 144);
            this.lstRecords.TabIndex = 10;
            // 
            // lblRecordsTitle
            // 
            this.lblRecordsTitle.AutoSize = true;
            this.lblRecordsTitle.Location = new System.Drawing.Point(110, 200);
            this.lblRecordsTitle.Name = "lblRecordsTitle";
            this.lblRecordsTitle.Size = new System.Drawing.Size(79, 20);
            this.lblRecordsTitle.TabIndex = 9;
            this.lblRecordsTitle.Text = "Últimos 3:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(316, 380);
            this.Controls.Add(this.lstRecords);
            this.Controls.Add(this.lblRecordsTitle);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnRespond);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.pnl5);
            this.Controls.Add(this.pnl4);
            this.Controls.Add(this.pnl3);
            this.Controls.Add(this.pnl2);
            this.Controls.Add(this.pnl1);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Juego Formula 1 - Semáforo 5 luces";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}