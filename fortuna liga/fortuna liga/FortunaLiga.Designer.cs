namespace fortuna_liga
{
    partial class FortunaLiga
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnTymy = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTymy
            // 
            this.btnTymy.BackColor = System.Drawing.Color.White;
            this.btnTymy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTymy.Location = new System.Drawing.Point(471, 294);
            this.btnTymy.Name = "btnTymy";
            this.btnTymy.Size = new System.Drawing.Size(182, 47);
            this.btnTymy.TabIndex = 0;
            this.btnTymy.Tag = "btnTymy";
            this.btnTymy.Text = "Týmy";
            this.btnTymy.UseVisualStyleBackColor = false;
            this.btnTymy.Click += new System.EventHandler(this.btnclickTymy);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(471, 347);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(182, 47);
            this.button2.TabIndex = 1;
            this.button2.Tag = "btnHraci";
            this.button2.Text = "Hráči";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.btnclickHraci);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Location = new System.Drawing.Point(471, 400);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(182, 47);
            this.button3.TabIndex = 2;
            this.button3.Tag = "btnVysledky";
            this.button3.Text = "Výsledky";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.btnclickVysledky);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::fortuna_liga.Properties.Resources.flogo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1136, 483);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnTymy);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.ShowIcon = false;
            this.Text = "Fortuna Liga";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTymy;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}

