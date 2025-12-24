namespace WinForms.KeyboardAndMouseEvent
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
            label1 = new Label();
            btnTest = new Button();
            txtSource = new TextBox();
            lblTarget = new Label();
            btnMove = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(109, 46);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // btnTest
            // 
            btnTest.Location = new Point(12, 87);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(216, 72);
            btnTest.TabIndex = 1;
            btnTest.Text = "button1";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.MouseEnter += btnTest_MouseEnter;
            btnTest.MouseLeave += btnTest_MouseLeave;
            // 
            // txtSource
            // 
            txtSource.Location = new Point(21, 251);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(271, 27);
            txtSource.TabIndex = 2;
            txtSource.MouseDown += txtSource_MouseDown;
            // 
            // lblTarget
            // 
            lblTarget.AllowDrop = true;
            lblTarget.AutoSize = true;
            lblTarget.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTarget.Location = new Point(315, 251);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(103, 31);
            lblTarget.TabIndex = 3;
            lblTarget.Text = "lblTarget";
            lblTarget.DragDrop += lblTarget_DragDrop;
            lblTarget.DragEnter += lblTarget_DragEnter;
            // 
            // btnMove
            // 
            btnMove.Location = new Point(21, 326);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(146, 93);
            btnMove.TabIndex = 4;
            btnMove.Text = "button1";
            btnMove.UseVisualStyleBackColor = true;
            btnMove.MouseDown += btnMove_MouseDown;
            btnMove.MouseMove += btnMove_MouseMove;
            btnMove.MouseUp += btnMove_MouseUp;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMove);
            Controls.Add(lblTarget);
            Controls.Add(txtSource);
            Controls.Add(btnTest);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Mouse";
            MouseClick += Form2_MouseClick;
            MouseMove += Form2_MouseMove;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnTest;
        private TextBox txtSource;
        private Label lblTarget;
        private Button btnMove;
    }
}