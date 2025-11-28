namespace daire_alan_cevre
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
            this.btnKareHesapla = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDikHesapla = new System.Windows.Forms.Button();
            this.txtKareKenar = new System.Windows.Forms.TextBox();
            this.txtKareCevre = new System.Windows.Forms.TextBox();
            this.txtKareAlan = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtDikAlan = new System.Windows.Forms.TextBox();
            this.txtDikCevre = new System.Windows.Forms.TextBox();
            this.txtUzun = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtKisa = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnKareHesapla
            // 
            this.btnKareHesapla.Location = new System.Drawing.Point(138, 188);
            this.btnKareHesapla.Name = "btnKareHesapla";
            this.btnKareHesapla.Size = new System.Drawing.Size(99, 53);
            this.btnKareHesapla.TabIndex = 0;
            this.btnKareHesapla.Text = "hesapla";
            this.btnKareHesapla.UseVisualStyleBackColor = true;
            this.btnKareHesapla.Click += new System.EventHandler(this.btnKareHesapla_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtKareAlan);
            this.groupBox1.Controls.Add(this.txtKareCevre);
            this.groupBox1.Controls.Add(this.txtKareKenar);
            this.groupBox1.Controls.Add(this.btnKareHesapla);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(22, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(269, 329);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "KARA ÇEVRE/ALAN";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.pictureBox2);
            this.groupBox2.Controls.Add(this.txtKisa);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.btnDikHesapla);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtUzun);
            this.groupBox2.Controls.Add(this.txtDikAlan);
            this.groupBox2.Controls.Add(this.txtDikCevre);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.Location = new System.Drawing.Point(330, 52);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(263, 329);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "DİKDÖRTGEN ÇEVRE/ALAN";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // btnDikHesapla
            // 
            this.btnDikHesapla.Location = new System.Drawing.Point(138, 254);
            this.btnDikHesapla.Name = "btnDikHesapla";
            this.btnDikHesapla.Size = new System.Drawing.Size(99, 53);
            this.btnDikHesapla.TabIndex = 1;
            this.btnDikHesapla.Text = "hesapla";
            this.btnDikHesapla.UseVisualStyleBackColor = true;
            this.btnDikHesapla.Click += new System.EventHandler(this.btnDikHesapla_Click);
            // 
            // txtKareKenar
            // 
            this.txtKareKenar.Location = new System.Drawing.Point(138, 47);
            this.txtKareKenar.Name = "txtKareKenar";
            this.txtKareKenar.Size = new System.Drawing.Size(100, 26);
            this.txtKareKenar.TabIndex = 1;
            this.txtKareKenar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKareKenar_KeyPress);
            // 
            // txtKareCevre
            // 
            this.txtKareCevre.Location = new System.Drawing.Point(138, 116);
            this.txtKareCevre.Name = "txtKareCevre";
            this.txtKareCevre.ReadOnly = true;
            this.txtKareCevre.Size = new System.Drawing.Size(100, 26);
            this.txtKareCevre.TabIndex = 2;
            // 
            // txtKareAlan
            // 
            this.txtKareAlan.Location = new System.Drawing.Point(138, 151);
            this.txtKareAlan.Name = "txtKareAlan";
            this.txtKareAlan.ReadOnly = true;
            this.txtKareAlan.Size = new System.Drawing.Size(100, 26);
            this.txtKareAlan.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Karenin Kenarı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Çevre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Alan";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(60, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Alan";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(60, 166);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Çevre";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(60, 56);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 20);
            this.label9.TabIndex = 10;
            this.label9.Text = "Uzun ";
            // 
            // txtDikAlan
            // 
            this.txtDikAlan.Location = new System.Drawing.Point(138, 201);
            this.txtDikAlan.Name = "txtDikAlan";
            this.txtDikAlan.ReadOnly = true;
            this.txtDikAlan.Size = new System.Drawing.Size(100, 26);
            this.txtDikAlan.TabIndex = 7;
            // 
            // txtDikCevre
            // 
            this.txtDikCevre.Location = new System.Drawing.Point(138, 166);
            this.txtDikCevre.Name = "txtDikCevre";
            this.txtDikCevre.ReadOnly = true;
            this.txtDikCevre.Size = new System.Drawing.Size(100, 26);
            this.txtDikCevre.TabIndex = 6;
            // 
            // txtUzun
            // 
            this.txtUzun.Location = new System.Drawing.Point(138, 53);
            this.txtUzun.Name = "txtUzun";
            this.txtUzun.Size = new System.Drawing.Size(100, 26);
            this.txtUzun.TabIndex = 5;
            this.txtUzun.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUzun_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(60, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "Kısa";
            // 
            // txtKisa
            // 
            this.txtKisa.Location = new System.Drawing.Point(138, 92);
            this.txtKisa.Name = "txtKisa";
            this.txtKisa.Size = new System.Drawing.Size(100, 26);
            this.txtKisa.TabIndex = 12;
            this.txtKisa.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKisa_KeyPress);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::daire_alan_cevre.Properties.Resources.images;
            this.pictureBox2.Location = new System.Drawing.Point(6, 224);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(126, 104);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 13;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::daire_alan_cevre.Properties.Resources.indir;
            this.pictureBox1.Location = new System.Drawing.Point(23, 254);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(214, 69);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.ClientSize = new System.Drawing.Size(605, 436);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "DİKDÖRTGEN VE KARA HESAPLAMA";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnKareHesapla;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKareAlan;
        private System.Windows.Forms.TextBox txtKareCevre;
        private System.Windows.Forms.TextBox txtKareKenar;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDikHesapla;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtUzun;
        private System.Windows.Forms.TextBox txtDikAlan;
        private System.Windows.Forms.TextBox txtDikCevre;
        private System.Windows.Forms.TextBox txtKisa;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

