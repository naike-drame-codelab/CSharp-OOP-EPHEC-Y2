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
            textBox1 = new TextBox();
            b_ajouter = new Button();
            SuspendLayout();
            // 
            // b_afficher
            // 
            b_afficher.Location = new Point(39, 132);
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
            l_message.Location = new Point(39, 33);
            l_message.Name = "l_message";
            l_message.Size = new Size(128, 25);
            l_message.TabIndex = 1;
            l_message.Text = "Entrez un texte";
            // 
            // t_saisie
            // 
            t_saisie.Location = new Point(193, 33);
            t_saisie.Name = "t_saisie";
            t_saisie.Size = new Size(251, 31);
            t_saisie.TabIndex = 2;
            t_saisie.TextChanged += t_saisie_TextChanged;
            // 
            // l_resultat
            // 
            l_resultat.AutoSize = true;
            l_resultat.Location = new Point(193, 137);
            l_resultat.Name = "l_resultat";
            l_resultat.Size = new Size(76, 25);
            l_resultat.TabIndex = 3;
            l_resultat.Text = "********";
            // 
            // b_effacer
            // 
            b_effacer.Location = new Point(482, 33);
            b_effacer.Name = "b_effacer";
            b_effacer.Size = new Size(112, 34);
            b_effacer.TabIndex = 4;
            b_effacer.Text = "Effacer";
            b_effacer.UseVisualStyleBackColor = true;
            b_effacer.Click += b_effacer_Click;
            // 
            // b_messageBox
            // 
            b_messageBox.Location = new Point(661, 393);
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
            l_controle.Location = new Point(87, 80);
            l_controle.Name = "l_controle";
            l_controle.Size = new Size(80, 25);
            l_controle.TabIndex = 6;
            l_controle.Text = "Contrôle";
            l_controle.Click += l_controle_Click;
            // 
            // l_saisieEnCours
            // 
            l_saisieEnCours.AutoSize = true;
            l_saisieEnCours.Location = new Point(193, 80);
            l_saisieEnCours.Name = "l_saisieEnCours";
            l_saisieEnCours.Size = new Size(24, 25);
            l_saisieEnCours.TabIndex = 7;
            l_saisieEnCours.Text = "...";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(469, 103);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(288, 259);
            textBox1.TabIndex = 8;
            // 
            // b_ajouter
            // 
            b_ajouter.BackColor = SystemColors.GradientActiveCaption;
            b_ajouter.Location = new Point(622, 31);
            b_ajouter.Name = "b_ajouter";
            b_ajouter.Size = new Size(151, 38);
            b_ajouter.TabIndex = 9;
            b_ajouter.Text = "Ajouter";
            b_ajouter.UseVisualStyleBackColor = false;
            b_ajouter.Click += b_ajouter_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(b_ajouter);
            Controls.Add(textBox1);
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
            FormClosing += Form1_FormClosing;
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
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
        private TextBox textBox1;
        private Button b_ajouter;
    }
}
