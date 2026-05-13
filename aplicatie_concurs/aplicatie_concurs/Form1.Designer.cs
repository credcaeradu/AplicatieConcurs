namespace aplicatie_concurs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            select = new Button();
            neorientat = new RadioButton();
            orientat = new RadioButton();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(293, 9);
            label1.Name = "label1";
            label1.Size = new Size(269, 54);
            label1.TabIndex = 0;
            label1.Text = "Bine ai venit!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(249, 324);
            label2.Name = "label2";
            label2.Size = new Size(369, 45);
            label2.TabIndex = 1;
            label2.Text = "Selecteaza tipul de graf";
            // 
            // select
            // 
            select.BackColor = Color.Transparent;
            select.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            select.Location = new Point(119, 486);
            select.Name = "select";
            select.Size = new Size(599, 42);
            select.TabIndex = 2;
            select.Text = "Continua";
            select.UseVisualStyleBackColor = false;
            select.Click += select_Click;
            // 
            // neorientat
            // 
            neorientat.AutoSize = true;
            neorientat.BackColor = Color.Transparent;
            neorientat.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            neorientat.ForeColor = Color.Black;
            neorientat.Location = new Point(119, 427);
            neorientat.Name = "neorientat";
            neorientat.Size = new Size(140, 32);
            neorientat.TabIndex = 3;
            neorientat.TabStop = true;
            neorientat.Text = "Neorientat";
            neorientat.UseVisualStyleBackColor = false;
            // 
            // orientat
            // 
            orientat.AutoSize = true;
            orientat.BackColor = Color.Transparent;
            orientat.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            orientat.ForeColor = Color.Black;
            orientat.Location = new Point(602, 427);
            orientat.Name = "orientat";
            orientat.Size = new Size(116, 32);
            orientat.TabIndex = 4;
            orientat.TabStop = true;
            orientat.Text = "Orientat";
            orientat.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(856, 577);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(856, 577);
            Controls.Add(label1);
            Controls.Add(orientat);
            Controls.Add(neorientat);
            Controls.Add(select);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button select;
        private RadioButton neorientat;
        private RadioButton orientat;
        private PictureBox pictureBox1;
    }
}
