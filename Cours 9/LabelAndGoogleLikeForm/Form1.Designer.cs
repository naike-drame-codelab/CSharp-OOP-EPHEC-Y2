namespace LabelAndGoogleLikeForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            l_message = new Label();
            lst_montant = new ComboBox();
            l_comment = new Label();
            b_confirmer = new Button();
            l_remerciement = new Label();
            SuspendLayout();
            // 
            // l_message
            // 
            l_message.AutoSize = true;
            l_message.Location = new Point(49, 71);
            l_message.Name = "l_message";
            l_message.Size = new Size(230, 25);
            l_message.TabIndex = 1;
            l_message.Text = "Choisissez un montant (€) : ";
            // 
            // lst_montant
            // 
            lst_montant.FormattingEnabled = true;
            lst_montant.Items.AddRange(new object[] { "1", "10", "100", "1000" });
            lst_montant.Location = new Point(285, 68);
            lst_montant.Name = "lst_montant";
            lst_montant.Size = new Size(182, 33);
            lst_montant.TabIndex = 2;
            lst_montant.Click += lst_montant_SelectedIndexChanged;
            // 
            // l_comment
            // 
            l_comment.AutoSize = true;
            l_comment.Location = new Point(285, 40);
            l_comment.Name = "l_comment";
            l_comment.Size = new Size(16, 25);
            l_comment.TabIndex = 3;
            l_comment.Text = ".";
            // 
            // b_confirmer
            // 
            b_confirmer.Location = new Point(507, 67);
            b_confirmer.Name = "b_confirmer";
            b_confirmer.Size = new Size(112, 34);
            b_confirmer.TabIndex = 4;
            b_confirmer.Text = "Confirmer";
            b_confirmer.UseVisualStyleBackColor = true;
            b_confirmer.Click += b_confirmer_Click;
            // 
            // l_remerciement
            // 
            l_remerciement.AutoSize = true;
            l_remerciement.Location = new Point(244, 131);
            l_remerciement.Name = "l_remerciement";
            l_remerciement.Size = new Size(16, 25);
            l_remerciement.TabIndex = 5;
            l_remerciement.Text = ".";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(l_remerciement);
            Controls.Add(b_confirmer);
            Controls.Add(l_comment);
            Controls.Add(lst_montant);
            Controls.Add(l_message);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label l_message;
        private ComboBox lst_montant;
        private Label l_comment;
        private Button b_confirmer;
        private Label l_remerciement;
    }
}
