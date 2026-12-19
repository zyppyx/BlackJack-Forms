namespace BLACKJACK_FORMS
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
            local = new Button();
            online = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Press Start 2P", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(10, 9);
            label1.Name = "label1";
            label1.Size = new Size(270, 29);
            label1.TabIndex = 0;
            label1.Text = " ** BLACK JACK FORMS **";
            label1.Click += label1_Click;
            // 
            // local
            // 
            local.FlatAppearance.BorderSize = 0;
            local.FlatStyle = FlatStyle.Flat;
            local.Font = new Font("Press Start 2P", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            local.ForeColor = SystemColors.Control;
            local.Location = new Point(38, 41);
            local.Name = "local";
            local.Size = new Size(204, 30);
            local.TabIndex = 1;
            local.Text = "> PLAY LOCAL";
            local.UseVisualStyleBackColor = true;
            local.Click += button1_Click;
            // 
            // online
            // 
            online.FlatAppearance.BorderSize = 0;
            online.FlatStyle = FlatStyle.Flat;
            online.Font = new Font("Press Start 2P", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            online.ForeColor = SystemColors.Control;
            online.Location = new Point(38, 77);
            online.Name = "online";
            online.Size = new Size(204, 27);
            online.TabIndex = 2;
            online.Text = "> GO ONLINE";
            online.UseVisualStyleBackColor = true;
            online.Click += online_Click;
            // 
            // label2
            // 
            label2.Font = new Font("Press Start 2P", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(38, 394);
            label2.Name = "label2";
            label2.Size = new Size(230, 47);
            label2.TabIndex = 3;
            label2.Text = "Copyight 2026 Danilo Tavares - All rights reserved.";
            // 
            // pictureBox1
            // 
            
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(292, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(online);
            Controls.Add(local);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button local;
        private Button online;
        private Label label2;
        private PictureBox pictureBox1;
    }
}
