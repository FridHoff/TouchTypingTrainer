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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            ButtWriteMode = new Button();
            ButtClickMode = new Button();
            ButtOptions = new Button();
            ButtExit = new Button();
            ButtStart = new Button();
            textBox1 = new TextBox();
            TextPrinted = new Label();
            TextToPrint = new Label();
            SuspendLayout();
            // 
            // ButtWriteMode
            // 
            ButtWriteMode.AutoSize = true;
            ButtWriteMode.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ButtWriteMode.Dock = DockStyle.Top;
            ButtWriteMode.Location = new Point(0, 0);
            ButtWriteMode.Name = "ButtWriteMode";
            ButtWriteMode.RightToLeft = RightToLeft.No;
            ButtWriteMode.Size = new Size(403, 27);
            ButtWriteMode.TabIndex = 0;
            ButtWriteMode.Text = "Write Mode";
            ButtWriteMode.UseVisualStyleBackColor = true;
            ButtWriteMode.Click += button1_Click;
            // 
            // ButtClickMode
            // 
            ButtClickMode.Dock = DockStyle.Top;
            ButtClickMode.Location = new Point(0, 27);
            ButtClickMode.Name = "ButtClickMode";
            ButtClickMode.Size = new Size(403, 24);
            ButtClickMode.TabIndex = 1;
            ButtClickMode.Text = "Click Mode";
            ButtClickMode.UseVisualStyleBackColor = true;
            // 
            // ButtOptions
            // 
            ButtOptions.Dock = DockStyle.Top;
            ButtOptions.Location = new Point(0, 51);
            ButtOptions.Name = "ButtOptions";
            ButtOptions.Size = new Size(403, 24);
            ButtOptions.TabIndex = 2;
            ButtOptions.Text = "Options";
            ButtOptions.UseVisualStyleBackColor = true;
            // 
            // ButtExit
            // 
            ButtExit.Dock = DockStyle.Top;
            ButtExit.Location = new Point(0, 75);
            ButtExit.Name = "ButtExit";
            ButtExit.Size = new Size(403, 24);
            ButtExit.TabIndex = 3;
            ButtExit.Text = "Exit";
            ButtExit.UseVisualStyleBackColor = true;
            ButtExit.Click += Exit_Click;
            // 
            // ButtStart
            // 
            ButtStart.Dock = DockStyle.Bottom;
            ButtStart.Location = new Point(0, 354);
            ButtStart.Name = "ButtStart";
            ButtStart.Size = new Size(403, 24);
            ButtStart.TabIndex = 4;
            ButtStart.Text = "Start";
            ButtStart.UseVisualStyleBackColor = true;
            ButtStart.Visible = false;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Bottom;
            textBox1.Location = new Point(0, 329);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(403, 25);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // TextPrinted
            // 
            TextPrinted.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TextPrinted.AutoSize = true;
            TextPrinted.ForeColor = SystemColors.AppWorkspace;
            TextPrinted.Location = new Point(0, 166);
            TextPrinted.Name = "TextPrinted";
            TextPrinted.Size = new Size(12849, 17);
            TextPrinted.TabIndex = 6;
            TextPrinted.Text = resources.GetString("TextPrinted.Text");
            TextPrinted.TextAlign = ContentAlignment.MiddleRight;
            // 
            // TextToPrint
            // 
            TextToPrint.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TextToPrint.AutoSize = true;
            TextToPrint.ForeColor = SystemColors.ControlText;
            TextToPrint.Location = new Point(196, 166);
            TextToPrint.Name = "TextToPrint";
            TextToPrint.Size = new Size(12657, 17);
            TextToPrint.TabIndex = 7;
            TextToPrint.Text = resources.GetString("TextToPrint.Text");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 378);
            Controls.Add(TextToPrint);
            Controls.Add(TextPrinted);
            Controls.Add(textBox1);
            Controls.Add(ButtStart);
            Controls.Add(ButtExit);
            Controls.Add(ButtOptions);
            Controls.Add(ButtClickMode);
            Controls.Add(ButtWriteMode);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ButtWriteMode;
        private Button ButtClickMode;
        private Button ButtOptions;
        private Button ButtExit;
        private Button ButtStart;
        private TextBox textBox1;
        private Label TextPrinted;
        private Label TextToPrint;
    }
}
