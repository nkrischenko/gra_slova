namespace gra_slova
{
    partial class Form_result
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_result));
            this.button_finish = new System.Windows.Forms.Button();
            this.label_resultTime = new System.Windows.Forms.Label();
            this.label_hiddenWord = new System.Windows.Forms.Label();
            this.label_result = new System.Windows.Forms.TextBox();
            this.timer_animWin = new System.Windows.Forms.Timer(this.components);
            this.timer_animLose = new System.Windows.Forms.Timer(this.components);
            this.pictureBox_resultGame = new System.Windows.Forms.PictureBox();
            this.button_playAgain = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_resultGame)).BeginInit();
            this.SuspendLayout();
            // 
            // button_finish
            // 
            this.button_finish.AutoEllipsis = true;
            this.button_finish.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_finish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_finish.FlatAppearance.BorderColor = System.Drawing.SystemColors.Window;
            this.button_finish.FlatAppearance.BorderSize = 3;
            this.button_finish.FlatAppearance.CheckedBackColor = System.Drawing.SystemColors.Window;
            this.button_finish.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SteelBlue;
            this.button_finish.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            resources.ApplyResources(this.button_finish, "button_finish");
            this.button_finish.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button_finish.Name = "button_finish";
            this.button_finish.TabStop = false;
            this.button_finish.UseVisualStyleBackColor = false;
            this.button_finish.Click += new System.EventHandler(this.button_finish_Click);
            // 
            // label_resultTime
            // 
            resources.ApplyResources(this.label_resultTime, "label_resultTime");
            this.label_resultTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_resultTime.Name = "label_resultTime";
            // 
            // label_hiddenWord
            // 
            resources.ApplyResources(this.label_hiddenWord, "label_hiddenWord");
            this.label_hiddenWord.Name = "label_hiddenWord";
            // 
            // label_result
            // 
            this.label_result.BackColor = System.Drawing.Color.SteelBlue;
            this.label_result.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.label_result.Cursor = System.Windows.Forms.Cursors.PanNW;
            resources.ApplyResources(this.label_result, "label_result");
            this.label_result.Name = "label_result";
            this.label_result.ReadOnly = true;
            this.label_result.TabStop = false;
            // 
            // timer_animWin
            // 
            this.timer_animWin.Interval = 200;
            this.timer_animWin.Tick += new System.EventHandler(this.timer_animWin_Tick);
            // 
            // timer_animLose
            // 
            this.timer_animLose.Tick += new System.EventHandler(this.timer_animLose_Tick);
            // 
            // pictureBox_resultGame
            // 
            this.pictureBox_resultGame.BackColor = System.Drawing.SystemColors.ActiveCaption;
            resources.ApplyResources(this.pictureBox_resultGame, "pictureBox_resultGame");
            this.pictureBox_resultGame.Name = "pictureBox_resultGame";
            this.pictureBox_resultGame.TabStop = false;
            // 
            // button_playAgain
            // 
            this.button_playAgain.AutoEllipsis = true;
            this.button_playAgain.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_playAgain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_playAgain.FlatAppearance.BorderColor = System.Drawing.SystemColors.Window;
            this.button_playAgain.FlatAppearance.BorderSize = 3;
            this.button_playAgain.FlatAppearance.CheckedBackColor = System.Drawing.SystemColors.Window;
            this.button_playAgain.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SteelBlue;
            this.button_playAgain.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            resources.ApplyResources(this.button_playAgain, "button_playAgain");
            this.button_playAgain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button_playAgain.Name = "button_playAgain";
            this.button_playAgain.TabStop = false;
            this.button_playAgain.UseVisualStyleBackColor = false;
            this.button_playAgain.Click += new System.EventHandler(this.button_playAgain_Click);
            // 
            // Form_result
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Controls.Add(this.button_playAgain);
            this.Controls.Add(this.label_result);
            this.Controls.Add(this.label_hiddenWord);
            this.Controls.Add(this.label_resultTime);
            this.Controls.Add(this.button_finish);
            this.Controls.Add(this.pictureBox_resultGame);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_result";
            this.TransparencyKey = System.Drawing.Color.Transparent;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_resultGame)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_resultGame;
        private System.Windows.Forms.Button button_finish;
        private System.Windows.Forms.Label label_resultTime;
        private System.Windows.Forms.Label label_hiddenWord;
        private System.Windows.Forms.TextBox label_result;
        private System.Windows.Forms.Timer timer_animWin;
        private System.Windows.Forms.Timer timer_animLose;
        private System.Windows.Forms.Button button_playAgain;
    }
}