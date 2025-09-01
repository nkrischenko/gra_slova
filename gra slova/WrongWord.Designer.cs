namespace gra_slova
{
    partial class Form_WrongWord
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
            this.button_close = new System.Windows.Forms.Button();
            this.pictureBox_WW = new System.Windows.Forms.PictureBox();
            this.label_result = new System.Windows.Forms.TextBox();
            this.timer_anim = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_WW)).BeginInit();
            this.SuspendLayout();
            // 
            // button_close
            // 
            this.button_close.AutoEllipsis = true;
            this.button_close.BackColor = System.Drawing.SystemColors.Window;
            this.button_close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_close.FlatAppearance.MouseDownBackColor = System.Drawing.Color.RosyBrown;
            this.button_close.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MistyRose;
            this.button_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_close.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_close.ForeColor = System.Drawing.Color.Black;
            this.button_close.Location = new System.Drawing.Point(405, 52);
            this.button_close.Margin = new System.Windows.Forms.Padding(6);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(80, 40);
            this.button_close.TabIndex = 0;
            this.button_close.Text = "❌";
            this.button_close.UseVisualStyleBackColor = false;
            this.button_close.Click += new System.EventHandler(this.button_close_Click);
            // 
            // pictureBox_WW
            // 
            this.pictureBox_WW.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox_WW.Image = global::gra_slova.Properties.Resources.golubNono1;
            this.pictureBox_WW.Location = new System.Drawing.Point(81, 28);
            this.pictureBox_WW.Name = "pictureBox_WW";
            this.pictureBox_WW.Size = new System.Drawing.Size(363, 276);
            this.pictureBox_WW.TabIndex = 10;
            this.pictureBox_WW.TabStop = false;
            // 
            // label_result
            // 
            this.label_result.BackColor = System.Drawing.Color.MediumVioletRed;
            this.label_result.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.label_result.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.label_result.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold);
            this.label_result.Location = new System.Drawing.Point(-9, 3);
            this.label_result.Name = "label_result";
            this.label_result.ReadOnly = true;
            this.label_result.Size = new System.Drawing.Size(510, 40);
            this.label_result.TabIndex = 13;
            this.label_result.TabStop = false;
            this.label_result.Text = "слово коротке або його не існує!!";
            this.label_result.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // timer_anim
            // 
            this.timer_anim.Enabled = true;
            this.timer_anim.Interval = 300;
            this.timer_anim.Tick += new System.EventHandler(this.timer_anim_Tick);
            // 
            // Form_WrongWord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Plum;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.label_result);
            this.Controls.Add(this.button_close);
            this.Controls.Add(this.pictureBox_WW);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.ForeColor = System.Drawing.Color.Maroon;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_WrongWord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WrongWord";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_WW)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_close;
        private System.Windows.Forms.PictureBox pictureBox_WW;
        private System.Windows.Forms.TextBox label_result;
        private System.Windows.Forms.Timer timer_anim;
    }
}