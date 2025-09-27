namespace DreamDictionaryUI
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
            cbo = new ComboBox();
            Rtb = new RichTextBox();
            btnLoad = new Button();
            SuspendLayout();
            // 
            // cbo
            // 
            cbo.FormattingEnabled = true;
            cbo.Location = new Point(23, 22);
            cbo.Name = "cbo";
            cbo.Size = new Size(210, 28);
            cbo.TabIndex = 0;
            cbo.SelectedIndexChanged += cbo_SelectedIndexChanged;
            // 
            // Rtb
            // 
            Rtb.Location = new Point(239, 4);
            Rtb.Name = "Rtb";
            Rtb.ReadOnly = true;
            Rtb.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
            Rtb.Size = new Size(560, 434);
            Rtb.TabIndex = 1;
            Rtb.Text = "";
            Rtb.TextChanged += Rtb_TextChanged;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(158, 76);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoad);
            Controls.Add(Rtb);
            Controls.Add(cbo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cbo;
        private RichTextBox Rtb;
        private Button btnLoad;
    }
}
