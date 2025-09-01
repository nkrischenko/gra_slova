namespace gra_slova
{
    partial class Form_exit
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_exit));
            this.button_no = new System.Windows.Forms.Button();
            this.button_yes = new System.Windows.Forms.Button();
            this.timer_anim = new System.Windows.Forms.Timer(this.components);
            this.label_endGame = new System.Windows.Forms.Label();
            this.pictureBox_golub = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_golub)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button_no
            // 
            this.button_no.AutoEllipsis = true;
            this.button_no.BackColor = System.Drawing.Color.CadetBlue;
            this.button_no.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_no.DialogResult = System.Windows.Forms.DialogResult.No;
            this.button_no.FlatAppearance.BorderSize = 3;
            this.button_no.FlatAppearance.MouseDownBackColor = System.Drawing.Color.CadetBlue;
            this.button_no.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PowderBlue;
            this.button_no.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_no.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_no.ForeColor = System.Drawing.SystemColors.Window;
            this.button_no.Location = new System.Drawing.Point(290, 228);
            this.button_no.Margin = new System.Windows.Forms.Padding(6);
            this.button_no.Name = "button_no";
            this.button_no.Size = new System.Drawing.Size(60, 40);
            this.button_no.TabIndex = 0;
            this.button_no.Text = "❌";
            this.button_no.UseVisualStyleBackColor = false;
            this.button_no.Click += new System.EventHandler(this.button_no_Click);
            // 
            // button_yes
            // 
            this.button_yes.AutoEllipsis = true;
            this.button_yes.BackColor = System.Drawing.Color.CadetBlue;
            this.button_yes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_yes.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.button_yes.FlatAppearance.BorderSize = 3;
            this.button_yes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.CadetBlue;
            this.button_yes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PowderBlue;
            this.button_yes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_yes.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_yes.ForeColor = System.Drawing.SystemColors.Window;
            this.button_yes.Location = new System.Drawing.Point(372, 228);
            this.button_yes.Margin = new System.Windows.Forms.Padding(6);
            this.button_yes.Name = "button_yes";
            this.button_yes.Size = new System.Drawing.Size(60, 40);
            this.button_yes.TabIndex = 10;
            this.button_yes.TabStop = false;
            this.button_yes.Text = "☑️";
            this.button_yes.UseVisualStyleBackColor = false;
            this.button_yes.Click += new System.EventHandler(this.button_yes_Click);
            // 
            // timer_anim
            // 
            this.timer_anim.Enabled = true;
            this.timer_anim.Tick += new System.EventHandler(this.timer_anim_Tick);
            // 
            // label_endGame
            // 
            this.label_endGame.AutoSize = true;
            this.label_endGame.BackColor = System.Drawing.Color.White;
            this.label_endGame.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.label_endGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_endGame.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_endGame.Location = new System.Drawing.Point(239, 112);
            this.label_endGame.Name = "label_endGame";
            this.label_endGame.Size = new System.Drawing.Size(233, 39);
            this.label_endGame.TabIndex = 12;
            this.label_endGame.Text = "завершити гру?";
            this.label_endGame.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox_golub
            // 
            this.pictureBox_golub.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_golub.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox_golub.Location = new System.Drawing.Point(12, 112);
            this.pictureBox_golub.Name = "pictureBox_golub";
            this.pictureBox_golub.Size = new System.Drawing.Size(200, 180);
            this.pictureBox_golub.TabIndex = 11;
            this.pictureBox_golub.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::gra_slova.Properties.Resources.закрити;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(200, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(321, 207);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(304, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 39);
            this.label1.TabIndex = 13;
            this.label1.Text = "Хочеш";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form_exit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label_endGame);
            this.Controls.Add(this.pictureBox_golub);
            this.Controls.Add(this.button_yes);
            this.Controls.Add(this.button_no);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_exit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "exit";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_golub)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button_no;
        private System.Windows.Forms.Button button_yes;
        private System.Windows.Forms.PictureBox pictureBox_golub;
        private System.Windows.Forms.Timer timer_anim;
        private System.Windows.Forms.Label label_endGame;
        private System.Windows.Forms.Label label1;
    }
}