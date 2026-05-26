namespace Calculator
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.калькуляторToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.валютаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.длинаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.массаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(456, 55);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.калькуляторToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(13, -2);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(217, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // калькуляторToolStripMenuItem
            // 
            this.калькуляторToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.валютаToolStripMenuItem,
            this.длинаToolStripMenuItem,
            this.массаToolStripMenuItem});
            this.калькуляторToolStripMenuItem.Name = "калькуляторToolStripMenuItem";
            this.калькуляторToolStripMenuItem.Size = new System.Drawing.Size(89, 20);
            this.калькуляторToolStripMenuItem.Text = "Калькулятор";
            // 
            // валютаToolStripMenuItem
            // 
            this.валютаToolStripMenuItem.Name = "валютаToolStripMenuItem";
            this.валютаToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.валютаToolStripMenuItem.Text = "Температура";
            this.валютаToolStripMenuItem.Click += new System.EventHandler(this.валютаToolStripMenuItem_Click);
            // 
            // длинаToolStripMenuItem
            // 
            this.длинаToolStripMenuItem.Name = "длинаToolStripMenuItem";
            this.длинаToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.длинаToolStripMenuItem.Text = "Длина ";
            this.длинаToolStripMenuItem.Click += new System.EventHandler(this.длинаToolStripMenuItem_Click);
            // 
            // массаToolStripMenuItem
            // 
            this.массаToolStripMenuItem.Name = "массаToolStripMenuItem";
            this.массаToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.массаToolStripMenuItem.Text = "Масса";
            this.массаToolStripMenuItem.Click += new System.EventHandler(this.массаToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Calculator";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem калькуляторToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem валютаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem длинаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem массаToolStripMenuItem;
    }
}

