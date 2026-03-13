namespace Lab3_Inheritance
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
            txtLength = new TextBox();
            txtWidth = new TextBox();
            txtHeight = new TextBox();
            txtRadius = new TextBox();
            btnParallelepiped = new Button();
            btnBall = new Button();
            lblResultParallelepiped = new Label();
            lblResultBall = new Label();
            SuspendLayout();
            // 
            // txtLength
            // 
            txtLength.Location = new Point(82, 42);
            txtLength.Name = "txtLength";
            txtLength.Size = new Size(125, 27);
            txtLength.TabIndex = 0;
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(280, 42);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(125, 27);
            txtWidth.TabIndex = 1;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(510, 42);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(125, 27);
            txtHeight.TabIndex = 2;
            // 
            // txtRadius
            // 
            txtRadius.Location = new Point(82, 117);
            txtRadius.Name = "txtRadius";
            txtRadius.Size = new Size(125, 27);
            txtRadius.TabIndex = 3;
            // 
            // btnParallelepiped
            // 
            btnParallelepiped.Location = new Point(84, 165);
            btnParallelepiped.Name = "btnParallelepiped";
            btnParallelepiped.Size = new Size(212, 29);
            btnParallelepiped.TabIndex = 4;
            btnParallelepiped.Text = "Обчислити паралелепіпед";
            btnParallelepiped.UseVisualStyleBackColor = true;
            btnParallelepiped.Click += btnParallelepiped_Click;
            // 
            // btnBall
            // 
            btnBall.Location = new Point(82, 225);
            btnBall.Name = "btnBall";
            btnBall.Size = new Size(167, 29);
            btnBall.TabIndex = 5;
            btnBall.Text = "Обчислити кулю";
            btnBall.UseVisualStyleBackColor = true;
            btnBall.Click += btnBall_Click;
            // 
            // lblResultParallelepiped
            // 
            lblResultParallelepiped.AutoSize = true;
            lblResultParallelepiped.Location = new Point(84, 315);
            lblResultParallelepiped.Name = "lblResultParallelepiped";
            lblResultParallelepiped.Size = new Size(0, 20);
            lblResultParallelepiped.TabIndex = 6;
            // 
            // lblResultBall
            // 
            lblResultBall.AutoSize = true;
            lblResultBall.Location = new Point(84, 363);
            lblResultBall.Name = "lblResultBall";
            lblResultBall.Size = new Size(0, 20);
            lblResultBall.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 485);
            Controls.Add(lblResultBall);
            Controls.Add(lblResultParallelepiped);
            Controls.Add(btnBall);
            Controls.Add(btnParallelepiped);
            Controls.Add(txtRadius);
            Controls.Add(txtHeight);
            Controls.Add(txtWidth);
            Controls.Add(txtLength);
            Name = "Form1";
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtLength;
        private TextBox txtWidth;
        private TextBox txtHeight;
        private TextBox txtRadius;
        private Button btnParallelepiped;
        private Button btnBall;
        private Label lblResultParallelepiped;
        private Label lblResultBall;
    }
}
