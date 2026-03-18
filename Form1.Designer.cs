namespace wf324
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
            this.txtMass = new System.Windows.Forms.TextBox();
            this.trackBarHeight = new System.Windows.Forms.TrackBar();
            this.lblHeight = new System.Windows.Forms.Label();
            this.lblMass = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblPotentialEnergy = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMass
            // 
            this.txtMass.Location = new System.Drawing.Point(12, 29);
            this.txtMass.Name = "txtMass";
            this.txtMass.Size = new System.Drawing.Size(100, 20);
            this.txtMass.TabIndex = 0;
            // 
            // trackBarHeight
            // 
            this.trackBarHeight.Location = new System.Drawing.Point(12, 76);
            this.trackBarHeight.Maximum = 100;
            this.trackBarHeight.Name = "trackBarHeight";
            this.trackBarHeight.Size = new System.Drawing.Size(260, 45);
            this.trackBarHeight.TabIndex = 1;
            this.trackBarHeight.TickFrequency = 10;
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Location = new System.Drawing.Point(12, 57);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(41, 13);
            this.lblHeight.TabIndex = 2;
            this.lblHeight.Text = "Высота:";
            // 
            // lblMass
            // 
            this.lblMass.AutoSize = true;
            this.lblMass.Location = new System.Drawing.Point(12, 13);
            this.lblMass.Name = "lblMass";
            this.lblMass.Size = new System.Drawing.Size(33, 13);
            this.lblMass.TabIndex = 3;
            this.lblMass.Text = "Масса:";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(12, 127);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(75, 23);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Расчитать";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblPotentialEnergy
            // 
            this.lblPotentialEnergy.AutoSize = true;
            this.lblPotentialEnergy.Location = new System.Drawing.Point(12, 164);
            this.lblPotentialEnergy.Name = "lblPotentialEnergy";
            this.lblPotentialEnergy.Size = new System.Drawing.Size(95, 13);
            this.lblPotentialEnergy.TabIndex = 5;
            this.lblPotentialEnergy.Text = "Потенциальная энергия: ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 196);
            this.Controls.Add(this.lblPotentialEnergy);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.lblMass);
            this.Controls.Add(this.lblHeight);
            this.Controls.Add(this.trackBarHeight);
            this.Controls.Add(this.txtMass);
            this.Name = "Form1";
            this.Text = "Расчет потенциальной энергии";
            ((System.ComponentModel.ISupportInitialize)(this.trackBarHeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMass;
        private System.Windows.Forms.TrackBar trackBarHeight;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.Label lblMass;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblPotentialEnergy;
    }
}