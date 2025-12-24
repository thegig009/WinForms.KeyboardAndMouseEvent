namespace WinForms.KeyboardAndMouseEvent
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
            label1 = new Label();
            txtInput = new TextBox();
            txtcode = new TextBox();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 67);
            label1.Name = "label1";
            label1.Size = new Size(97, 41);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(12, 173);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(311, 27);
            txtInput.TabIndex = 1;
            txtInput.KeyPress += txtInput_KeyPress;
            // 
            // txtcode
            // 
            txtcode.Location = new Point(12, 230);
            txtcode.Name = "txtcode";
            txtcode.Size = new Size(311, 27);
            txtcode.TabIndex = 2;
            txtcode.KeyPress += txtcode_KeyPress;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 292);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(311, 27);
            textBox1.TabIndex = 3;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(943, 625);
            Controls.Add(textBox1);
            Controls.Add(txtcode);
            Controls.Add(txtInput);
            Controls.Add(label1);
            KeyPreview = true;
            Name = "Form1";
            Text = "KeyboardAndMouseEvent";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtInput;
        private TextBox txtcode;
        private TextBox textBox1;
    }
}
