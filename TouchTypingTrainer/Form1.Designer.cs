namespace TouchTypingTrainer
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
            WriteMode = new Button();
            ClickMode = new Button();
            Options = new Button();
            Exit = new Button();
            SuspendLayout();
            // 
            // WriteMode
            // 
            WriteMode.Location = new Point(353, 25);
            WriteMode.Name = "WriteMode";
            WriteMode.Size = new Size(79, 24);
            WriteMode.TabIndex = 0;
            WriteMode.Text = "button1";
            WriteMode.UseVisualStyleBackColor = true;
            WriteMode.Click += button1_Click;
            // 
            // ClickMode
            // 
            ClickMode.Location = new Point(353, 103);
            ClickMode.Name = "ClickMode";
            ClickMode.Size = new Size(79, 24);
            ClickMode.TabIndex = 1;
            ClickMode.Text = "button2";
            ClickMode.UseVisualStyleBackColor = true;
            // 
            // Options
            // 
            Options.Location = new Point(353, 162);
            Options.Name = "Options";
            Options.Size = new Size(79, 24);
            Options.TabIndex = 2;
            Options.Text = "button3";
            Options.UseVisualStyleBackColor = true;
            // 
            // Exit
            // 
            Exit.Location = new Point(353, 230);
            Exit.Name = "Exit";
            Exit.Size = new Size(79, 24);
            Exit.TabIndex = 3;
            Exit.Text = "button4";
            Exit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(851, 468);
            Controls.Add(Exit);
            Controls.Add(Options);
            Controls.Add(ClickMode);
            Controls.Add(WriteMode);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button WriteMode;
        private Button ClickMode;
        private Button Options;
        private Button Exit;
    }
}
