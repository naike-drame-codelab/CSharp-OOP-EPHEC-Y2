namespace RadioAndCheckBoxForm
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
            g_selectionPlat = new GroupBox();
            rb_item3 = new RadioButton();
            rb_item2 = new RadioButton();
            rb_item1 = new RadioButton();
            g_selectionDouceur = new GroupBox();
            cb_dessert = new CheckBox();
            cb_cafe = new CheckBox();
            l_messageChoix = new Label();
            label1 = new Label();
            l_messageLog = new Label();
            l_logItems = new Label();
            g_selectionPlat.SuspendLayout();
            g_selectionDouceur.SuspendLayout();
            SuspendLayout();
            // 
            // g_selectionPlat
            // 
            g_selectionPlat.Controls.Add(rb_item3);
            g_selectionPlat.Controls.Add(rb_item2);
            g_selectionPlat.Controls.Add(rb_item1);
            g_selectionPlat.Location = new Point(122, 59);
            g_selectionPlat.Name = "g_selectionPlat";
            g_selectionPlat.Size = new Size(298, 270);
            g_selectionPlat.TabIndex = 0;
            g_selectionPlat.TabStop = false;
            g_selectionPlat.Text = "Que désirez-vous manger ?";
            g_selectionPlat.Enter += g_selectionPlat_OnCheckedChanged;
            // 
            // rb_item3
            // 
            rb_item3.AutoSize = true;
            rb_item3.Location = new Point(27, 164);
            rb_item3.Name = "rb_item3";
            rb_item3.Size = new Size(87, 29);
            rb_item3.TabIndex = 2;
            rb_item3.TabStop = true;
            rb_item3.Text = "Sushis";
            rb_item3.TextAlign = ContentAlignment.MiddleCenter;
            rb_item3.UseVisualStyleBackColor = true;
            // 
            // rb_item2
            // 
            rb_item2.AutoSize = true;
            rb_item2.Location = new Point(27, 120);
            rb_item2.Name = "rb_item2";
            rb_item2.Size = new Size(137, 29);
            rb_item2.TabIndex = 1;
            rb_item2.TabStop = true;
            rb_item2.Text = "Salade César";
            rb_item2.UseVisualStyleBackColor = true;
            // 
            // rb_item1
            // 
            rb_item1.AutoSize = true;
            rb_item1.Location = new Point(25, 70);
            rb_item1.Name = "rb_item1";
            rb_item1.Size = new Size(162, 29);
            rb_item1.TabIndex = 0;
            rb_item1.TabStop = true;
            rb_item1.Text = "Boeuf en daube";
            rb_item1.UseVisualStyleBackColor = true;
            // 
            // g_selectionDouceur
            // 
            g_selectionDouceur.Controls.Add(cb_dessert);
            g_selectionDouceur.Controls.Add(cb_cafe);
            g_selectionDouceur.Location = new Point(121, 377);
            g_selectionDouceur.Name = "g_selectionDouceur";
            g_selectionDouceur.Size = new Size(300, 231);
            g_selectionDouceur.TabIndex = 1;
            g_selectionDouceur.TabStop = false;
            g_selectionDouceur.Text = "Douceurs";
            // 
            // cb_dessert
            // 
            cb_dessert.AutoSize = true;
            cb_dessert.Location = new Point(26, 107);
            cb_dessert.Name = "cb_dessert";
            cb_dessert.Size = new Size(97, 29);
            cb_dessert.TabIndex = 1;
            cb_dessert.Text = "Dessert";
            cb_dessert.UseVisualStyleBackColor = true;
            // 
            // cb_cafe
            // 
            cb_cafe.AutoSize = true;
            cb_cafe.Location = new Point(26, 63);
            cb_cafe.Name = "cb_cafe";
            cb_cafe.Size = new Size(73, 29);
            cb_cafe.TabIndex = 0;
            cb_cafe.Text = "Café";
            cb_cafe.UseVisualStyleBackColor = true;
            // 
            // l_messageChoix
            // 
            l_messageChoix.AutoSize = true;
            l_messageChoix.Location = new Point(602, 59);
            l_messageChoix.Name = "l_messageChoix";
            l_messageChoix.Size = new Size(109, 25);
            l_messageChoix.TabIndex = 2;
            l_messageChoix.Text = "Votre choix :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(607, 96);
            label1.Name = "label1";
            label1.Size = new Size(16, 25);
            label1.TabIndex = 3;
            label1.Text = ".";
            // 
            // l_messageLog
            // 
            l_messageLog.AutoSize = true;
            l_messageLog.Location = new Point(605, 185);
            l_messageLog.Name = "l_messageLog";
            l_messageLog.Size = new Size(42, 25);
            l_messageLog.TabIndex = 4;
            l_messageLog.Text = "Log";
            // 
            // l_logItems
            // 
            l_logItems.AutoSize = true;
            l_logItems.Location = new Point(607, 231);
            l_logItems.Name = "l_logItems";
            l_logItems.Size = new Size(16, 25);
            l_logItems.TabIndex = 5;
            l_logItems.Text = ".";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 688);
            Controls.Add(l_logItems);
            Controls.Add(l_messageLog);
            Controls.Add(label1);
            Controls.Add(l_messageChoix);
            Controls.Add(g_selectionDouceur);
            Controls.Add(g_selectionPlat);
            Name = "Form1";
            Text = "Form1";
            g_selectionPlat.ResumeLayout(false);
            g_selectionPlat.PerformLayout();
            g_selectionDouceur.ResumeLayout(false);
            g_selectionDouceur.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox g_selectionPlat;
        private RadioButton rb_item1;
        private RadioButton rb_item3;
        private RadioButton rb_item2;
        private GroupBox g_selectionDouceur;
        private CheckBox cb_cafe;
        private CheckBox cb_dessert;
        private Label l_messageChoix;
        private Label label1;
        private Label l_messageLog;
        private Label l_logItems;
    }
}
