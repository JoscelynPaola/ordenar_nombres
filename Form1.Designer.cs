namespace ordenar_nombres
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
            btnCrear = new Button();
            btnOrdenar = new Button();
            lstNombres = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnCrear
            // 
            btnCrear.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrear.Location = new Point(95, 87);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(147, 39);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "Crear Nombres";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnOrdenar
            // 
            btnOrdenar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrdenar.Location = new Point(45, 376);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(91, 35);
            btnOrdenar.TabIndex = 1;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = true;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // lstNombres
            // 
            lstNombres.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstNombres.FormattingEnabled = true;
            lstNombres.ItemHeight = 20;
            lstNombres.Location = new Point(45, 141);
            lstNombres.Name = "lstNombres";
            lstNombres.Size = new Size(230, 184);
            lstNombres.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(73, 9);
            label1.Name = "label1";
            label1.Size = new Size(202, 30);
            label1.TabIndex = 3;
            label1.Text = "Da click en el botón";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.MenuHighlight;
            label2.Location = new Point(23, 39);
            label2.Name = "label2";
            label2.Size = new Size(309, 30);
            label2.TabIndex = 4;
            label2.Text = " para crear la lista de nombres ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 449);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstNombres);
            Controls.Add(btnOrdenar);
            Controls.Add(btnCrear);
            Name = "Form1";
            Text = "Ordenar Nombres";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCrear;
        private Button btnOrdenar;
        private ListBox lstNombres;
        private Label label1;
        private Label label2;
    }
}
