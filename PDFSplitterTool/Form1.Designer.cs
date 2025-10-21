namespace PDFSplitterTool
{
    partial class FormPdfSplit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPdfSplit));
            this.btnSelezionaFile = new System.Windows.Forms.Button();
            this.lblPercorsoFile = new System.Windows.Forms.Label();
            this.btnDividiPDF = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lblIntervallo = new System.Windows.Forms.Label();
            this.txtIntervalli = new System.Windows.Forms.TextBox();
            this.SpecInterval = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSelezionaFile
            // 
            this.btnSelezionaFile.Location = new System.Drawing.Point(50, 25);
            this.btnSelezionaFile.Name = "btnSelezionaFile";
            this.btnSelezionaFile.Size = new System.Drawing.Size(200, 50);
            this.btnSelezionaFile.TabIndex = 0;
            this.btnSelezionaFile.Text = "Scegli PDF";
            this.btnSelezionaFile.UseVisualStyleBackColor = true;
            this.btnSelezionaFile.Click += new System.EventHandler(this.btnSelezionaFile_Click);
            // 
            // lblPercorsoFile
            // 
            this.lblPercorsoFile.AutoSize = true;
            this.lblPercorsoFile.Location = new System.Drawing.Point(50, 80);
            this.lblPercorsoFile.Name = "lblPercorsoFile";
            this.lblPercorsoFile.Size = new System.Drawing.Size(145, 16);
            this.lblPercorsoFile.TabIndex = 1;
            this.lblPercorsoFile.Text = "Nessun file selezionato";
            // 
            // btnDividiPDF
            // 
            this.btnDividiPDF.Location = new System.Drawing.Point(50, 220);
            this.btnDividiPDF.Name = "btnDividiPDF";
            this.btnDividiPDF.Size = new System.Drawing.Size(200, 50);
            this.btnDividiPDF.TabIndex = 2;
            this.btnDividiPDF.Text = "Dividi PDF 📂";
            this.btnDividiPDF.UseVisualStyleBackColor = true;
            this.btnDividiPDF.Click += new System.EventHandler(this.btnDividiPDF_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(50, 281);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(380, 160);
            this.txtLog.TabIndex = 3;
            // 
            // lblIntervallo
            // 
            this.lblIntervallo.AutoSize = true;
            this.lblIntervallo.Location = new System.Drawing.Point(53, 195);
            this.lblIntervallo.Name = "lblIntervallo";
            this.lblIntervallo.Size = new System.Drawing.Size(160, 16);
            this.lblIntervallo.TabIndex = 4;
            this.lblIntervallo.Text = "Intervalli (es. 1-4, 8, 14-20):";
            // 
            // txtIntervalli
            // 
            this.txtIntervalli.AccessibleDescription = "es. 1-4, 8, 14-20";
            this.txtIntervalli.Location = new System.Drawing.Point(50, 160);
            this.txtIntervalli.Name = "txtIntervalli";
            this.txtIntervalli.Size = new System.Drawing.Size(200, 22);
            this.txtIntervalli.TabIndex = 5;
            // 
            // SpecInterval
            // 
            this.SpecInterval.AutoSize = true;
            this.SpecInterval.Location = new System.Drawing.Point(50, 140);
            this.SpecInterval.Name = "SpecInterval";
            this.SpecInterval.Size = new System.Drawing.Size(139, 16);
            this.SpecInterval.TabIndex = 6;
            this.SpecInterval.Text = "Specifica Intervalli qui:";
            // 
            // FormPdfSplit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 453);
            this.Controls.Add(this.SpecInterval);
            this.Controls.Add(this.txtIntervalli);
            this.Controls.Add(this.lblIntervallo);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnDividiPDF);
            this.Controls.Add(this.lblPercorsoFile);
            this.Controls.Add(this.btnSelezionaFile);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPdfSplit";
            this.Text = "PDF Splitting Tool";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelezionaFile;
        private System.Windows.Forms.Label lblPercorsoFile;
        private System.Windows.Forms.Button btnDividiPDF;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label lblIntervallo;
        private System.Windows.Forms.TextBox txtIntervalli;
        private System.Windows.Forms.Label SpecInterval;
    }
}

