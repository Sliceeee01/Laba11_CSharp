namespace Domashkaa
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
            this.labelSlova = new System.Windows.Forms.Label();
            this.labelStata = new System.Windows.Forms.Label();
            this.textBox = new System.Windows.Forms.TextBox();
            this.labelInstruction = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelSlova
            // 
            this.labelSlova.AutoSize = true;
            this.labelSlova.Location = new System.Drawing.Point(161, 108);
            this.labelSlova.Name = "labelSlova";
            this.labelSlova.Size = new System.Drawing.Size(38, 13);
            this.labelSlova.TabIndex = 0;
            this.labelSlova.Text = "Слова";
            this.labelSlova.Click += new System.EventHandler(this.labelSlova_Click);
            // 
            // labelStata
            // 
            this.labelStata.AutoSize = true;
            this.labelStata.Location = new System.Drawing.Point(12, 24);
            this.labelStata.Name = "labelStata";
            this.labelStata.Size = new System.Drawing.Size(241, 13);
            this.labelStata.TabIndex = 0;
            this.labelStata.Text = "Правильных слов:            Неправельных слов:";
            // 
            // textBox
            // 
            this.textBox.Location = new System.Drawing.Point(104, 146);
            this.textBox.Name = "textBox";
            this.textBox.Size = new System.Drawing.Size(186, 20);
            this.textBox.TabIndex = 1;
            this.textBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox_KeyDown);
            // 
            // labelInstruction
            // 
            this.labelInstruction.AutoSize = true;
            this.labelInstruction.Location = new System.Drawing.Point(104, 202);
            this.labelInstruction.Name = "labelInstruction";
            this.labelInstruction.Size = new System.Drawing.Size(186, 13);
            this.labelInstruction.TabIndex = 2;
            this.labelInstruction.Text = "Нажмите Enter чтобы ввести слово";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(449, 613);
            this.Controls.Add(this.labelInstruction);
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.labelStata);
            this.Controls.Add(this.labelSlova);
            this.Name = "Form1";
            this.Text = "Слова тренажер";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelSlova;
        private System.Windows.Forms.Label labelStata;
        private System.Windows.Forms.TextBox textBox;
        private System.Windows.Forms.Label labelInstruction;
    }
}

