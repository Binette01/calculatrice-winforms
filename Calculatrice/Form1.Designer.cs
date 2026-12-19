namespace Calculatrice
{
    public partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNombre1 = new System.Windows.Forms.TextBox();
            this.txtNombre2 = new System.Windows.Forms.TextBox();
            this.cmbOperateur = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCalculer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.lblResultatTitre = new System.Windows.Forms.Label();
            this.txtResultat = new System.Windows.Forms.TextBox();
            this.lblHistoriqueTitre = new System.Windows.Forms.Label();
            this.lstHistorique = new System.Windows.Forms.ListBox();

            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Wide Latin", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Calculatrice";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Wide Latin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(77, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Wide Latin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(77, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nombre2";
            // 
            // txtNombre1
            // 
            this.txtNombre1.Location = new System.Drawing.Point(262, 120);
            this.txtNombre1.Name = "txtNombre1";
            this.txtNombre1.Size = new System.Drawing.Size(119, 20);
            this.txtNombre1.TabIndex = 4;
            // 
            // txtNombre2
            // 
            this.txtNombre2.Location = new System.Drawing.Point(262, 183);
            this.txtNombre2.Name = "txtNombre2";
            this.txtNombre2.Size = new System.Drawing.Size(119, 20);
            this.txtNombre2.TabIndex = 5;
            // 
            // cmbOperateur
            // 
            this.cmbOperateur.FormattingEnabled = true;
            this.cmbOperateur.Items.AddRange(new object[] {
            "+",
            "-",
            "*",
            "/"});
            this.cmbOperateur.Location = new System.Drawing.Point(260, 224);
            this.cmbOperateur.Name = "cmbOperateur";
            this.cmbOperateur.Size = new System.Drawing.Size(121, 21);
            this.cmbOperateur.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Wide Latin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(77, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(155, 19);
            this.label5.TabIndex = 7;
            this.label5.Text = "Operateur";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // btnCalculer
            // 
            this.btnCalculer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnCalculer.Font = new System.Drawing.Font("Wide Latin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculer.Location = new System.Drawing.Point(84, 299);
            this.btnCalculer.Name = "btnCalculer";
            this.btnCalculer.Size = new System.Drawing.Size(148, 36);
            this.btnCalculer.TabIndex = 8;
            this.btnCalculer.Text = "Calculer";
            this.btnCalculer.UseVisualStyleBackColor = false;
            this.btnCalculer.Click += new System.EventHandler(this.bntCalculer_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.Red;
            this.btnAnnuler.Font = new System.Drawing.Font("Wide Latin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnuler.Location = new System.Drawing.Point(260, 299);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(148, 36);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            //
            //            // 
            // lblResultatTitre
            // 
            this.lblResultatTitre.AutoSize = true;
            this.lblResultatTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultatTitre.Location = new System.Drawing.Point(480, 45);
            this.lblResultatTitre.Name = "lblResultatTitre";
            this.lblResultatTitre.Size = new System.Drawing.Size(91, 24);
            this.lblResultatTitre.TabIndex = 20;
            this.lblResultatTitre.Text = "Resultat";
            // 
            // txtResultat
            // 
            this.txtResultat.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResultat.Location = new System.Drawing.Point(480, 85);
            this.txtResultat.Name = "txtResultat";
            this.txtResultat.ReadOnly = true;
            this.txtResultat.Size = new System.Drawing.Size(270, 29);
            this.txtResultat.TabIndex = 21;
            // 
            // lblHistoriqueTitre
            // 
            this.lblHistoriqueTitre.AutoSize = true;
            this.lblHistoriqueTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoriqueTitre.Location = new System.Drawing.Point(480, 165);
            this.lblHistoriqueTitre.Name = "lblHistoriqueTitre";
            this.lblHistoriqueTitre.Size = new System.Drawing.Size(111, 24);
            this.lblHistoriqueTitre.TabIndex = 22;
            this.lblHistoriqueTitre.Text = "Historique";
            // 
            // lstHistorique
            // 
            this.lstHistorique.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstHistorique.FormattingEnabled = true;
            this.lstHistorique.ItemHeight = 18;
            this.lstHistorique.Location = new System.Drawing.Point(480, 205);
            this.lstHistorique.Name = "lstHistorique";
            this.lstHistorique.Size = new System.Drawing.Size(270, 190);
            this.lstHistorique.TabIndex = 23;

            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnCalculer);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbOperateur);
            this.Controls.Add(this.txtNombre2);
            this.Controls.Add(this.txtNombre1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculatrice";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Controls.Add(this.lstHistorique);
            this.Controls.Add(this.lblHistoriqueTitre);
            this.Controls.Add(this.txtResultat);
            this.Controls.Add(this.lblResultatTitre);

            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNombre1;
        private System.Windows.Forms.TextBox txtNombre2;
        private System.Windows.Forms.ComboBox cmbOperateur;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnCalculer;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Label lblResultatTitre;
        private System.Windows.Forms.TextBox txtResultat;
        private System.Windows.Forms.Label lblHistoriqueTitre;
        private System.Windows.Forms.ListBox lstHistorique;

    }
}

