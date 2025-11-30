namespace Eduard_ReadTochSensor_FeedBack
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.TochValueBar = new System.Windows.Forms.TrackBar();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.PortDomain = new System.Windows.Forms.DomainUpDown();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.TochValueBar)).BeginInit();
            this.SuspendLayout();
            // 
            // TochValueBar
            // 
            this.TochValueBar.Location = new System.Drawing.Point(12, 106);
            this.TochValueBar.Maximum = 36;
            this.TochValueBar.Name = "TochValueBar";
            this.TochValueBar.Size = new System.Drawing.Size(749, 45);
            this.TochValueBar.TabIndex = 0;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(5, 12);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(124, 37);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "Status:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(135, 12);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(181, 37);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Untouched";
            // 
            // serialPort1
            // 
            this.serialPort1.PortName = "COM5";
            // 
            // PortDomain
            // 
            this.PortDomain.Location = new System.Drawing.Point(556, 15);
            this.PortDomain.Name = "PortDomain";
            this.PortDomain.Size = new System.Drawing.Size(120, 20);
            this.PortDomain.TabIndex = 5;
            this.PortDomain.Text = "Ports";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(698, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(800, 163);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.PortDomain);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.TochValueBar);
            this.Name = "Form1";
            this.Text = "Feed Back";
            ((System.ComponentModel.ISupportInitialize)(this.TochValueBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TrackBar TochValueBar;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblStatus;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.DomainUpDown PortDomain;
        private System.Windows.Forms.Button btnRefresh;
    }
}

