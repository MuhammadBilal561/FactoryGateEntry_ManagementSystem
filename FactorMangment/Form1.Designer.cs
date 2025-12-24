namespace FactorMangment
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
            this.label1 = new System.Windows.Forms.Label();
            this.personbutton = new System.Windows.Forms.Button();
            this.vehiclebutton = new System.Windows.Forms.Button();
            this.entrybutton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(172, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(532, 65);
            this.label1.TabIndex = 0;
            this.label1.Text = "BH  ZARRI  FACTORY";
            // 
            // personbutton
            // 
            this.personbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.personbutton.Location = new System.Drawing.Point(648, 227);
            this.personbutton.Name = "personbutton";
            this.personbutton.Size = new System.Drawing.Size(279, 126);
            this.personbutton.TabIndex = 55;
            this.personbutton.Text = "PERSON MANAGMENT";
            this.personbutton.UseVisualStyleBackColor = true;
            this.personbutton.Click += new System.EventHandler(this.personbutton_Click);
            // 
            // vehiclebutton
            // 
            this.vehiclebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vehiclebutton.Location = new System.Drawing.Point(360, 227);
            this.vehiclebutton.Name = "vehiclebutton";
            this.vehiclebutton.Size = new System.Drawing.Size(257, 126);
            this.vehiclebutton.TabIndex = 54;
            this.vehiclebutton.Text = "VEHICLE MANAGMENT";
            this.vehiclebutton.UseVisualStyleBackColor = true;
            this.vehiclebutton.Click += new System.EventHandler(this.vehiclebutton_Click);
            // 
            // entrybutton
            // 
            this.entrybutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.entrybutton.Location = new System.Drawing.Point(76, 227);
            this.entrybutton.Name = "entrybutton";
            this.entrybutton.Size = new System.Drawing.Size(250, 126);
            this.entrybutton.TabIndex = 53;
            this.entrybutton.Text = "GATE ENTRY";
            this.entrybutton.UseVisualStyleBackColor = true;
            this.entrybutton.Click += new System.EventHandler(this.entrybutton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(471, 673);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(515, 32);
            this.label2.TabIndex = 56;
            this.label2.Text = "CREATED BY MUZAMMIL RAJPOOT";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(998, 760);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.personbutton);
            this.Controls.Add(this.vehiclebutton);
            this.Controls.Add(this.entrybutton);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button personbutton;
        private System.Windows.Forms.Button vehiclebutton;
        private System.Windows.Forms.Button entrybutton;
        private System.Windows.Forms.Label label2;
    }
}

