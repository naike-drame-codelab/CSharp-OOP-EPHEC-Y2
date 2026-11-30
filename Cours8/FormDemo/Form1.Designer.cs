namespace FormDemo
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
            b_afficher = new Button();
            l_message = new Label();
            t_saisie = new TextBox();
            l_resultat = new Label();
            b_effacer = new Button();
            b_messageBox = new Button();
            l_controle = new Label();
            l_saisieEnCours = new Label();
            SuspendLayout();
            // 
            // b_afficher
            // 
            b_afficher.Location = new Point(150, 240);
            b_afficher.Name = "b_afficher";
            b_afficher.Size = new Size(112, 34);
            b_afficher.TabIndex = 0;
            b_afficher.Text = "Afficher";
            b_afficher.UseVisualStyleBackColor = true;
            b_afficher.Click += b_afficher_Click;
            // 
            // l_message
            // 
            l_message.AutoSize = true;
            l_message.Location = new Point(75, 143);
            l_message.Name = "l_message";
            l_message.Size = new Size(128, 25);
            l_message.TabIndex = 1;
            l_message.Text = "Entrez un texte";
            // 
            // t_saisie
            // 
            t_saisie.Location = new Point(230, 143);
            t_saisie.Name = "t_saisie";
            t_saisie.Size = new Size(251, 31);
            t_saisie.TabIndex = 2;
            t_saisie.TextChanged += t_saisie_TextChanged;
            // 
            // l_resultat
            // 
            l_resultat.AutoSize = true;
            l_resultat.Location = new Point(290, 245);
            l_resultat.Name = "l_resultat";
            l_resultat.Size = new Size(76, 25);
            l_resultat.TabIndex = 3;
            l_resultat.Text = "********";
            // 
            // b_effacer
            // 
            b_effacer.Location = new Point(507, 143);
            b_effacer.Name = "b_effacer";
            b_effacer.Size = new Size(112, 34);
            b_effacer.TabIndex = 4;
            b_effacer.Text = "Effacer";
            b_effacer.UseVisualStyleBackColor = true;
            b_effacer.Click += b_effacer_Click;
            // 
            // b_messageBox
            // 
            b_messageBox.Location = new Point(222, 328);
            b_messageBox.Name = "b_messageBox";
            b_messageBox.Size = new Size(112, 34);
            b_messageBox.TabIndex = 5;
            b_messageBox.Text = "Valider";
            b_messageBox.UseVisualStyleBackColor = true;
            b_messageBox.Click += b_messageBox_Click;
            // 
            // l_controle
            // 
            l_controle.AutoSize = true;
            l_controle.Location = new Point(231, 189);
            l_controle.Name = "l_controle";
            l_controle.Size = new Size(80, 25);
            l_controle.TabIndex = 6;
            l_controle.Text = "Contrôle";
            l_controle.Click += l_controle_Click;
            // 
            // l_saisieEnCours
            // 
            l_saisieEnCours.AutoSize = true;
            l_saisieEnCours.Location = new Point(325, 189);
            l_saisieEnCours.Name = "l_saisieEnCours";
            l_saisieEnCours.Size = new Size(24, 25);
            l_saisieEnCours.TabIndex = 7;
            l_saisieEnCours.Text = "...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(l_saisieEnCours);
            Controls.Add(l_controle);
            Controls.Add(b_messageBox);
            Controls.Add(b_effacer);
            Controls.Add(l_resultat);
            Controls.Add(t_saisie);
            Controls.Add(l_message);
            Controls.Add(b_afficher);
            Name = "Form1";
            Text = "Première application";            
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button b_afficher;
        private Label l_message;
        private TextBox t_saisie;
        private Label l_resultat;
        private Button b_effacer;
        private Button b_messageBox;
        private Label l_controle;
        private Label l_saisieEnCours;
    }
}
