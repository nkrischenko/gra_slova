using System;                         // Основні типи та події .NET
using System.ComponentModel;          // Для підтримки WinForms компонентів
using System.Drawing;                 // Для роботи з кольорами та зображеннями
using System.Windows.Forms;           // Основний простір імен для роботи з формами Windows


namespace gra_slova
{
    // Клас повідомлення про помилкове слово.
    public partial class Form_WrongWord : Form
    {
        // Лічильник кроків для анімації
        int erorAnimStep = 0;

        // Конструктор форми
        public Form_WrongWord()
        {
            InitializeComponent(); // Ініціалізація всіх компонентів форми
            this.DoubleBuffered = true; // Увімкнено подвійне буферування для уникнення мерехтіння
            this.TransparencyKey = Color.Empty; // Немає прозорого кольору 
            pictureBox_WW.SizeMode = PictureBoxSizeMode.Zoom; // Масштабування картинки в межах PictureBox
        }

        // Обробник події кнопки "Закрити" — закриває форму
        private void button_close_Click(object sender, EventArgs e)
        {
            this.Close(); // Закриває вікно повідомлення
        }

        // Обробник події таймера — відповідає за зміну картинки (анімація)
        private void timer_anim_Tick(object sender, EventArgs e)
        {
            // Через кожні 10 тік перемикає зображення
            switch (erorAnimStep % 10)
            {
                case 1:
                    pictureBox_WW.Image = Properties.Resources.golubNono2; // Одне з зображень для анімації
                    break;
                case 2:
                    pictureBox_WW.Image = Properties.Resources.golubNono1; // Інше зображення для анімації
                    break;
            }
            erorAnimStep++; // Збільшити лічильник кадрів
        }
    }
}
