namespace PROYECTOBETA001
{
    partial class ProcProductivida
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
            this.promenuregre = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // promenuregre
            // 
            this.promenuregre.Location = new System.Drawing.Point(13, 415);
            this.promenuregre.Name = "promenuregre";
            this.promenuregre.Size = new System.Drawing.Size(89, 23);
            this.promenuregre.TabIndex = 0;
            this.promenuregre.Text = "Regresar";
            this.promenuregre.UseVisualStyleBackColor = true;
            this.promenuregre.Click += new System.EventHandler(this.promenuregre_Click);
            // 
            // ProcProductivida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Khaki;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.promenuregre);
            this.Name = "ProcProductivida";
            this.Text = "ProcProductivida";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button promenuregre;
    }
}