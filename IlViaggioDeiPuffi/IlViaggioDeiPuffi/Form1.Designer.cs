namespace IlViaggioDeiPuffi
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlAreaGioco = new System.Windows.Forms.Panel();
            this.pnlCassetta = new System.Windows.Forms.Panel();
            this.pnlPuffo = new System.Windows.Forms.Panel();
            this.pnlPunteggio = new System.Windows.Forms.Panel();
            this.lblPunteggio = new System.Windows.Forms.Label();
            this.pnlAreaGioco.SuspendLayout();
            this.pnlPunteggio.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAreaGioco
            // 
            this.pnlAreaGioco.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.pnlAreaGioco.Controls.Add(this.pnlCassetta);
            this.pnlAreaGioco.Controls.Add(this.pnlPuffo);
            this.pnlAreaGioco.Location = new System.Drawing.Point(12, 12);
            this.pnlAreaGioco.Name = "pnlAreaGioco";
            this.pnlAreaGioco.Size = new System.Drawing.Size(644, 409);
            this.pnlAreaGioco.TabIndex = 0;
            // 
            // pnlCassetta
            // 
            this.pnlCassetta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlCassetta.Location = new System.Drawing.Point(517, 69);
            this.pnlCassetta.Name = "pnlCassetta";
            this.pnlCassetta.Size = new System.Drawing.Size(77, 75);
            this.pnlCassetta.TabIndex = 1;
            // 
            // pnlPuffo
            // 
            this.pnlPuffo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.pnlPuffo.Location = new System.Drawing.Point(55, 69);
            this.pnlPuffo.Name = "pnlPuffo";
            this.pnlPuffo.Size = new System.Drawing.Size(65, 62);
            this.pnlPuffo.TabIndex = 0;
            // 
            // pnlPunteggio
            // 
            this.pnlPunteggio.Controls.Add(this.lblPunteggio);
            this.pnlPunteggio.Location = new System.Drawing.Point(662, 12);
            this.pnlPunteggio.Name = "pnlPunteggio";
            this.pnlPunteggio.Size = new System.Drawing.Size(131, 409);
            this.pnlPunteggio.TabIndex = 2;
            // 
            // lblPunteggio
            // 
            this.lblPunteggio.AutoSize = true;
            this.lblPunteggio.Location = new System.Drawing.Point(3, 12);
            this.lblPunteggio.Name = "lblPunteggio";
            this.lblPunteggio.Size = new System.Drawing.Size(74, 16);
            this.lblPunteggio.TabIndex = 0;
            this.lblPunteggio.Text = "Punteggio: ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlPunteggio);
            this.Controls.Add(this.pnlAreaGioco);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlAreaGioco.ResumeLayout(false);
            this.pnlPunteggio.ResumeLayout(false);
            this.pnlPunteggio.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlAreaGioco;
        private System.Windows.Forms.Panel pnlCassetta;
        private System.Windows.Forms.Panel pnlPuffo;
        private System.Windows.Forms.Panel pnlPunteggio;
        private System.Windows.Forms.Label lblPunteggio;
    }
}

