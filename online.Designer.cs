namespace BLACKJACK_FORMS
{
    partial class online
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
            button1 = new Button();
            button2 = new Button();
            txtEndereco = new TextBox();
            btnProcurar = new Button();
            SuspendLayout();
            //
            // label1
            //
            label1.Font = new Font("Press Start 2P", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(49, 204);
            label1.Name = "label1";
            label1.Size = new Size(600, 25);
            label1.TabIndex = 0;
            label1.Text = "Jogar online";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // button1
            //
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Press Start 2P", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(199, 236);
            button1.Name = "button1";
            button1.Size = new Size(140, 64);
            button1.TabIndex = 2;
            button1.Text = "+ Comprar";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            button1.Click += button1_Click;
            //
            // button2
            //
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Press Start 2P", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Location = new Point(359, 236);
            button2.Name = "button2";
            button2.Size = new Size(140, 64);
            button2.TabIndex = 3;
            button2.Text = "Parar Agora";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;
            button2.Click += button2_Click;
            //
            // txtEndereco
            //
            txtEndereco.Location = new Point(149, 238);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(400, 23);
            txtEndereco.TabIndex = 4;
            txtEndereco.TextAlign = HorizontalAlignment.Center;
            //
            // btnProcurar
            //
            btnProcurar.FlatAppearance.BorderSize = 0;
            btnProcurar.FlatStyle = FlatStyle.Flat;
            btnProcurar.Font = new Font("Press Start 2P", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProcurar.ForeColor = SystemColors.ButtonHighlight;
            btnProcurar.Location = new Point(199, 272);
            btnProcurar.Name = "btnProcurar";
            btnProcurar.Size = new Size(300, 40);
            btnProcurar.TabIndex = 5;
            btnProcurar.Text = "Procurar partida";
            btnProcurar.UseVisualStyleBackColor = true;
            btnProcurar.Click += btnProcurar_Click;
            //
            // online
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(698, 520);
            Controls.Add(btnProcurar);
            Controls.Add(txtEndereco);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "online";
            Text = "online";
            FormClosed += online_FormClosed;
            Load += online_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private TextBox txtEndereco;
        private Button btnProcurar;
    }
}
