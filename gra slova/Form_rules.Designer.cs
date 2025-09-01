namespace gra_slova
{
    partial class Form_rules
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
            this.button_next = new System.Windows.Forms.Button();
            this.button_last = new System.Windows.Forms.Button();
            this.button_close = new System.Windows.Forms.Button();
            this.pictureBox_rules = new System.Windows.Forms.PictureBox();
            this.pictureBox_golub = new System.Windows.Forms.PictureBox();
            this.timer_anim = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_rules)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_golub)).BeginInit();
            this.SuspendLayout();
            // 
            // button_next
            // 
            this.button_next.AutoEllipsis = true;
            this.button_next.BackColor = System.Drawing.SystemColors.Window;
            this.button_next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_next.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SteelBlue;
            this.button_next.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.button_next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_next.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_next.Location = new System.Drawing.Point(320, 730);
            this.button_next.Margin = new System.Windows.Forms.Padding(6);
            this.button_next.Name = "button_next";
            this.button_next.Size = new System.Drawing.Size(80, 40);
            this.button_next.TabIndex = 6;
            this.button_next.TabStop = false;
            this.button_next.Text = "▶️▶️";
            this.button_next.UseVisualStyleBackColor = false;
            this.button_next.Click += new System.EventHandler(this.button_next_Click);
            // 
            // button_last
            // 
            this.button_last.AutoEllipsis = true;
            this.button_last.BackColor = System.Drawing.SystemColors.Window;
            this.button_last.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_last.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SteelBlue;
            this.button_last.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.button_last.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_last.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_last.Location = new System.Drawing.Point(200, 730);
            this.button_last.Margin = new System.Windows.Forms.Padding(6);
            this.button_last.Name = "button_last";
            this.button_last.Size = new System.Drawing.Size(80, 40);
            this.button_last.TabIndex = 7;
            this.button_last.TabStop = false;
            this.button_last.Text = "◀️◀️";
            this.button_last.UseVisualStyleBackColor = false;
            this.button_last.Click += new System.EventHandler(this.button_last_Click);
            // 
            // button_close
            // 
            this.button_close.AutoEllipsis = true;
            this.button_close.BackColor = System.Drawing.SystemColors.Window;
            this.button_close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_close.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SteelBlue;
            this.button_close.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.button_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_close.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_close.Location = new System.Drawing.Point(505, 15);
            this.button_close.Margin = new System.Windows.Forms.Padding(6);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(80, 40);
            this.button_close.TabIndex = 0;
            this.button_close.Text = "❌";
            this.button_close.UseVisualStyleBackColor = false;
            this.button_close.Click += new System.EventHandler(this.button_close_Click);
            // 
            // pictureBox_rules
            // 
            this.pictureBox_rules.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox_rules.Image = global::gra_slova.Properties.Resources.rules1;
            this.pictureBox_rules.Location = new System.Drawing.Point(100, 120);
            this.pictureBox_rules.Name = "pictureBox_rules";
            this.pictureBox_rules.Size = new System.Drawing.Size(400, 600);
            this.pictureBox_rules.TabIndex = 9;
            this.pictureBox_rules.TabStop = false;
            // 
            // pictureBox_golub
            // 
            this.pictureBox_golub.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_golub.BackgroundImage = global::gra_slova.Properties.Resources.golubRule1;
            this.pictureBox_golub.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox_golub.Location = new System.Drawing.Point(100, 21);
            this.pictureBox_golub.Name = "pictureBox_golub";
            this.pictureBox_golub.Size = new System.Drawing.Size(100, 100);
            this.pictureBox_golub.TabIndex = 10;
            this.pictureBox_golub.TabStop = false;
            // 
            // timer_anim
            // 
            this.timer_anim.Enabled = true;
            this.timer_anim.Interval = 1000;
            this.timer_anim.Tick += new System.EventHandler(this.timer_anim_Tick);
            // 
            // Form_rules
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.WindowText;
            this.BackgroundImage = global::gra_slova.Properties.Resources.правила_фон;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 800);
            this.Controls.Add(this.pictureBox_rules);
            this.Controls.Add(this.button_close);
            this.Controls.Add(this.button_last);
            this.Controls.Add(this.button_next);
            this.Controls.Add(this.pictureBox_golub);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_rules";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form_rules_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_rules)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_golub)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button_next;
        private System.Windows.Forms.Button button_last;
        private System.Windows.Forms.Button button_close;
        private System.Windows.Forms.PictureBox pictureBox_rules;
        private System.Windows.Forms.PictureBox pictureBox_golub;
        private System.Windows.Forms.Timer timer_anim;
    }
}