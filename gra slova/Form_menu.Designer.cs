namespace gra_slova
{
    partial class Form_menu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_menu));
            this.button_sound = new System.Windows.Forms.Button();
            this.button_5ltr = new System.Windows.Forms.Button();
            this.button_4ltr = new System.Windows.Forms.Button();
            this.button_6ltr = new System.Windows.Forms.Button();
            this.button_rules = new System.Windows.Forms.Button();
            this.button_exit = new System.Windows.Forms.Button();
            this.timer_anim = new System.Windows.Forms.Timer(this.components);
            this.pictureBox_golub = new System.Windows.Forms.PictureBox();
            this.pictureBox_wordle = new System.Windows.Forms.PictureBox();
            this.timer_animWordle = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_golub)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_wordle)).BeginInit();
            this.SuspendLayout();
            // 
            // button_sound
            // 
            this.button_sound.BackColor = System.Drawing.SystemColors.Window;
            this.button_sound.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_sound.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Brown;
            this.button_sound.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RosyBrown;
            this.button_sound.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_sound.Location = new System.Drawing.Point(15, 15);
            this.button_sound.Margin = new System.Windows.Forms.Padding(6);
            this.button_sound.Name = "button_sound";
            this.button_sound.Size = new System.Drawing.Size(40, 40);
            this.button_sound.TabIndex = 0;
            this.button_sound.TabStop = false;
            this.button_sound.Text = "📢";
            this.button_sound.UseVisualStyleBackColor = false;
            this.button_sound.Click += new System.EventHandler(this.button_sound_Click);
            // 
            // button_5ltr
            // 
            this.button_5ltr.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.button_5ltr.BackColor = System.Drawing.SystemColors.Window;
            this.button_5ltr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_5ltr.FlatAppearance.BorderSize = 0;
            this.button_5ltr.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Tan;
            this.button_5ltr.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PapayaWhip;
            this.button_5ltr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_5ltr.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_5ltr.Location = new System.Drawing.Point(210, 397);
            this.button_5ltr.Margin = new System.Windows.Forms.Padding(6);
            this.button_5ltr.Name = "button_5ltr";
            this.button_5ltr.Size = new System.Drawing.Size(180, 60);
            this.button_5ltr.TabIndex = 1;
            this.button_5ltr.TabStop = false;
            this.button_5ltr.Text = "5 БУКВИ";
            this.button_5ltr.UseVisualStyleBackColor = false;
            this.button_5ltr.Click += new System.EventHandler(this.button_5ltr_Click);
            // 
            // button_4ltr
            // 
            this.button_4ltr.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.button_4ltr.BackColor = System.Drawing.SystemColors.Window;
            this.button_4ltr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button_4ltr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_4ltr.FlatAppearance.BorderSize = 0;
            this.button_4ltr.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Tan;
            this.button_4ltr.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PapayaWhip;
            this.button_4ltr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_4ltr.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_4ltr.Location = new System.Drawing.Point(210, 332);
            this.button_4ltr.Margin = new System.Windows.Forms.Padding(6);
            this.button_4ltr.Name = "button_4ltr";
            this.button_4ltr.Size = new System.Drawing.Size(180, 60);
            this.button_4ltr.TabIndex = 2;
            this.button_4ltr.TabStop = false;
            this.button_4ltr.Text = "4 БУКВИ";
            this.button_4ltr.UseVisualStyleBackColor = false;
            this.button_4ltr.Click += new System.EventHandler(this.button_4ltr_Click);
            // 
            // button_6ltr
            // 
            this.button_6ltr.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.button_6ltr.BackColor = System.Drawing.SystemColors.Window;
            this.button_6ltr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_6ltr.FlatAppearance.BorderSize = 0;
            this.button_6ltr.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Tan;
            this.button_6ltr.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PapayaWhip;
            this.button_6ltr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_6ltr.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_6ltr.Location = new System.Drawing.Point(210, 462);
            this.button_6ltr.Margin = new System.Windows.Forms.Padding(6);
            this.button_6ltr.Name = "button_6ltr";
            this.button_6ltr.Size = new System.Drawing.Size(180, 60);
            this.button_6ltr.TabIndex = 3;
            this.button_6ltr.TabStop = false;
            this.button_6ltr.Text = "6 БУКВИ";
            this.button_6ltr.UseVisualStyleBackColor = false;
            this.button_6ltr.Click += new System.EventHandler(this.button_6ltr_Click);
            // 
            // button_rules
            // 
            this.button_rules.BackColor = System.Drawing.SystemColors.Window;
            this.button_rules.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_rules.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Brown;
            this.button_rules.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RosyBrown;
            this.button_rules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_rules.Location = new System.Drawing.Point(58, 15);
            this.button_rules.Margin = new System.Windows.Forms.Padding(6);
            this.button_rules.Name = "button_rules";
            this.button_rules.Size = new System.Drawing.Size(40, 40);
            this.button_rules.TabIndex = 4;
            this.button_rules.TabStop = false;
            this.button_rules.Text = "❓";
            this.button_rules.UseVisualStyleBackColor = false;
            this.button_rules.Click += new System.EventHandler(this.button_rules_Click);
            // 
            // button_exit
            // 
            this.button_exit.BackColor = System.Drawing.SystemColors.Window;
            this.button_exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_exit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SteelBlue;
            this.button_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PowderBlue;
            this.button_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_exit.Location = new System.Drawing.Point(505, 15);
            this.button_exit.Margin = new System.Windows.Forms.Padding(6);
            this.button_exit.Name = "button_exit";
            this.button_exit.Size = new System.Drawing.Size(80, 40);
            this.button_exit.TabIndex = 5;
            this.button_exit.TabStop = false;
            this.button_exit.Text = "exit➡️";
            this.button_exit.UseVisualStyleBackColor = false;
            this.button_exit.Click += new System.EventHandler(this.button_exit_Click);
            // 
            // timer_anim
            // 
            this.timer_anim.Tick += new System.EventHandler(this.timer_anim_Tick);
            // 
            // pictureBox_golub
            // 
            this.pictureBox_golub.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_golub.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox_golub.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.pictureBox_golub.ErrorImage = null;
            this.pictureBox_golub.InitialImage = null;
            this.pictureBox_golub.Location = new System.Drawing.Point(10, 600);
            this.pictureBox_golub.Name = "pictureBox_golub";
            this.pictureBox_golub.Size = new System.Drawing.Size(100, 100);
            this.pictureBox_golub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_golub.TabIndex = 6;
            this.pictureBox_golub.TabStop = false;
            // 
            // pictureBox_wordle
            // 
            this.pictureBox_wordle.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_wordle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox_wordle.Image = global::gra_slova.Properties.Resources.wordle1;
            this.pictureBox_wordle.Location = new System.Drawing.Point(100, 200);
            this.pictureBox_wordle.Name = "pictureBox_wordle";
            this.pictureBox_wordle.Size = new System.Drawing.Size(400, 100);
            this.pictureBox_wordle.TabIndex = 7;
            this.pictureBox_wordle.TabStop = false;
            // 
            // timer_animWordle
            // 
            this.timer_animWordle.Enabled = true;
            this.timer_animWordle.Tick += new System.EventHandler(this.timer_animWordle_Tick);
            // 
            // Form_menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowText;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 800);
            this.Controls.Add(this.pictureBox_wordle);
            this.Controls.Add(this.pictureBox_golub);
            this.Controls.Add(this.button_exit);
            this.Controls.Add(this.button_rules);
            this.Controls.Add(this.button_6ltr);
            this.Controls.Add(this.button_4ltr);
            this.Controls.Add(this.button_5ltr);
            this.Controls.Add(this.button_sound);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Form_menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form_menu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_golub)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_wordle)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button_sound;
        private System.Windows.Forms.Button button_5ltr;
        private System.Windows.Forms.Button button_4ltr;
        private System.Windows.Forms.Button button_6ltr;
        private System.Windows.Forms.Button button_rules;
        private System.Windows.Forms.Button button_exit;
        private System.Windows.Forms.Timer timer_anim;
        private System.Windows.Forms.PictureBox pictureBox_golub;
        private System.Windows.Forms.PictureBox pictureBox_wordle;
        private System.Windows.Forms.Timer timer_animWordle;
    }
}

