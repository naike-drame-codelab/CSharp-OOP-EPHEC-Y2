namespace InterfaceDemo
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
            boutonSaisie = new Button();
            SuspendLayout();
            // 
            // boutonSaisie
            // 
            boutonSaisie.Location = new Point(259, 180);
            boutonSaisie.Name = "boutonSaisie";
            boutonSaisie.Size = new Size(112, 34);
            boutonSaisie.TabIndex = 0;
            boutonSaisie.Text = "Hello";
            boutonSaisie.UseVisualStyleBackColor = true;
            boutonSaisie.Click += boutonSaisie_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(boutonSaisie);
            Name = "Form1";
            Text = "Form1";
            Click += boutonSaisie_Click;
            ResumeLayout(false);
        }

        #endregion

        private Button boutonSaisie;
    }
}
