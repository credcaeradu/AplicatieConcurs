namespace aplicatie_concurs
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            meniuToolStripMenuItem = new ToolStripMenuItem();
            stergeGrafulToolStripMenuItem = new ToolStripMenuItem();
            schimbaTipulDeGrafToolStripMenuItem = new ToolStripMenuItem();
            falFrumosToolStripMenuItem = new ToolStripMenuItem();
            forceDirectedLayoutToolStripMenuItem = new ToolStripMenuItem();
            tipArboreToolStripMenuItem = new ToolStripMenuItem();
            circularToolStripMenuItem = new ToolStripMenuItem();
            grafAutogeneratToolStripMenuItem = new ToolStripMenuItem();
            cicluToolStripMenuItem = new ToolStripMenuItem();
            arboreToolStripMenuItem = new ToolStripMenuItem();
            completToolStripMenuItem = new ToolStripMenuItem();
            selectareAlgoritmToolStripMenuItem = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            timer1 = new System.Windows.Forms.Timer(components);
            label3 = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { meniuToolStripMenuItem });
            menuStrip1.Location = new Point(9, 9);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(96, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // meniuToolStripMenuItem
            // 
            meniuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { stergeGrafulToolStripMenuItem, schimbaTipulDeGrafToolStripMenuItem, falFrumosToolStripMenuItem, grafAutogeneratToolStripMenuItem, selectareAlgoritmToolStripMenuItem });
            meniuToolStripMenuItem.Name = "meniuToolStripMenuItem";
            meniuToolStripMenuItem.Size = new Size(88, 32);
            meniuToolStripMenuItem.Text = "Meniu";
            // 
            // stergeGrafulToolStripMenuItem
            // 
            stergeGrafulToolStripMenuItem.Name = "stergeGrafulToolStripMenuItem";
            stergeGrafulToolStripMenuItem.Size = new Size(318, 36);
            stergeGrafulToolStripMenuItem.Text = "Sterge graful";
            stergeGrafulToolStripMenuItem.Click += stergeGrafulToolStripMenuItem_Click;
            // 
            // schimbaTipulDeGrafToolStripMenuItem
            // 
            schimbaTipulDeGrafToolStripMenuItem.Name = "schimbaTipulDeGrafToolStripMenuItem";
            schimbaTipulDeGrafToolStripMenuItem.Size = new Size(318, 36);
            schimbaTipulDeGrafToolStripMenuItem.Text = "Schimba tipul de graf";
            schimbaTipulDeGrafToolStripMenuItem.Click += schimbaTipulDeGrafToolStripMenuItem_Click;
            // 
            // falFrumosToolStripMenuItem
            // 
            falFrumosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { forceDirectedLayoutToolStripMenuItem, tipArboreToolStripMenuItem, circularToolStripMenuItem });
            falFrumosToolStripMenuItem.Name = "falFrumosToolStripMenuItem";
            falFrumosToolStripMenuItem.Size = new Size(318, 36);
            falFrumosToolStripMenuItem.Text = "Rearanjare";
            falFrumosToolStripMenuItem.Click += falFrumosToolStripMenuItem_Click;
            // 
            // forceDirectedLayoutToolStripMenuItem
            // 
            forceDirectedLayoutToolStripMenuItem.Name = "forceDirectedLayoutToolStripMenuItem";
            forceDirectedLayoutToolStripMenuItem.Size = new Size(322, 36);
            forceDirectedLayoutToolStripMenuItem.Text = "Force Directed Layout";
            forceDirectedLayoutToolStripMenuItem.Click += forceDirectedLayoutToolStripMenuItem_Click;
            // 
            // tipArboreToolStripMenuItem
            // 
            tipArboreToolStripMenuItem.Name = "tipArboreToolStripMenuItem";
            tipArboreToolStripMenuItem.Size = new Size(322, 36);
            tipArboreToolStripMenuItem.Text = "BFS Layout";
            tipArboreToolStripMenuItem.Click += tipArboreToolStripMenuItem_Click;
            // 
            // circularToolStripMenuItem
            // 
            circularToolStripMenuItem.Name = "circularToolStripMenuItem";
            circularToolStripMenuItem.Size = new Size(322, 36);
            circularToolStripMenuItem.Text = "Circular";
            circularToolStripMenuItem.Click += circularToolStripMenuItem_Click;
            // 
            // grafAutogeneratToolStripMenuItem
            // 
            grafAutogeneratToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cicluToolStripMenuItem, arboreToolStripMenuItem, completToolStripMenuItem });
            grafAutogeneratToolStripMenuItem.Name = "grafAutogeneratToolStripMenuItem";
            grafAutogeneratToolStripMenuItem.Size = new Size(318, 36);
            grafAutogeneratToolStripMenuItem.Text = "Graf autogenerat";
            // 
            // cicluToolStripMenuItem
            // 
            cicluToolStripMenuItem.Name = "cicluToolStripMenuItem";
            cicluToolStripMenuItem.Size = new Size(193, 36);
            cicluToolStripMenuItem.Text = "Ciclu";
            cicluToolStripMenuItem.Click += cicluToolStripMenuItem_Click;
            // 
            // arboreToolStripMenuItem
            // 
            arboreToolStripMenuItem.Name = "arboreToolStripMenuItem";
            arboreToolStripMenuItem.Size = new Size(193, 36);
            arboreToolStripMenuItem.Text = "Arbore";
            arboreToolStripMenuItem.Click += arboreToolStripMenuItem_Click;
            // 
            // completToolStripMenuItem
            // 
            completToolStripMenuItem.Name = "completToolStripMenuItem";
            completToolStripMenuItem.Size = new Size(193, 36);
            completToolStripMenuItem.Text = "Complet";
            completToolStripMenuItem.Click += completToolStripMenuItem_Click;
            // 
            // selectareAlgoritmToolStripMenuItem
            // 
            selectareAlgoritmToolStripMenuItem.Name = "selectareAlgoritmToolStripMenuItem";
            selectareAlgoritmToolStripMenuItem.Size = new Size(318, 36);
            selectareAlgoritmToolStripMenuItem.Text = "Selectare algoritm";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(644, 99);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(880, 637);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(644, 20);
            label1.Name = "label1";
            label1.Size = new Size(335, 28);
            label1.TabIndex = 2;
            label1.Text = "Deseneaza in chenarul de mai jos!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(1167, 20);
            label2.Name = "label2";
            label2.Size = new Size(70, 28);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 386);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(626, 350);
            dataGridView1.TabIndex = 4;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(279, 57);
            label3.Name = "label3";
            label3.Size = new Size(1254, 28);
            label3.TabIndex = 5;
            label3.Text = "Clcik stanga pentru adaugare nod, click dreapta pentru stergere nod, \"drag&drop\" de pe un nod pe alt nod pentru adaugare muchie!";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1536, 748);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem meniuToolStripMenuItem;
        private ToolStripMenuItem falFrumosToolStripMenuItem;
        private ToolStripMenuItem schimbaTipulDeGrafToolStripMenuItem;
        private ToolStripMenuItem grafAutogeneratToolStripMenuItem;
        private ToolStripMenuItem selectareAlgoritmToolStripMenuItem;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private DataGridView dataGridView1;
        private ToolStripMenuItem cicluToolStripMenuItem;
        private ToolStripMenuItem arboreToolStripMenuItem;
        private ToolStripMenuItem completToolStripMenuItem;
        private ToolStripMenuItem forceDirectedLayoutToolStripMenuItem;
        private ToolStripMenuItem tipArboreToolStripMenuItem;
        private ToolStripMenuItem circularToolStripMenuItem;
        private ToolStripMenuItem stergeGrafulToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private Label label3;
    }
}