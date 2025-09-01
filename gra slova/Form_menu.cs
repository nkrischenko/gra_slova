using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Media;

namespace gra_slova
{
    public partial class Form_menu : Form
    {
        // Початкові координати голуба на екрані.
        int x = 10;
        int y = 650;

        // Напрямок руху анімації — праворуч або ліворуч.
        bool goToRight = true;

        // Лічильник кроків для зміни кадру голуба.
        int steps = 0;

        // Змінна для слайдів wordle (анімація в PictureBox).
        int slide = 0;

        public Form_menu()
        {
            InitializeComponent();  // Ініціалізую компоненти форми.
            this.DoubleBuffered = true;  // Увімкнено подвійне буферування для плавної анімації.

            // Встановлюю початкову позицію голуба.
            pictureBox_golub.Location = new Point(x, y);
            pictureBox_golub.SizeMode = PictureBoxSizeMode.StretchImage;

            // Запускаю таймер для анімації голуба.
            timer_anim.Start();

            // Анімація wordle (слайди) — теж запуск.
            pictureBox_wordle.SizeMode = PictureBoxSizeMode.StretchImage;
            timer_animWordle.Start();
        }

        // Вихід з програми
        private void button_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Перемикання музики при натисканні кнопки
        private void button_sound_Click(object sender, EventArgs e)
        {
            MusicPlayer.Toggle();  // Змінює стан відтворення

            // Змінюю значок на кнопці в залежності від стану музики
            if (MusicPlayer.IsPlaying())
            {
                button_sound.Text = "📢";
            }
            else
            {
                button_sound.Text = "🔇";
            }
        }

        // Перехід до форми з правилами
        private void button_rules_Click(object sender, EventArgs e)
        {
            Form_rules form_rules = new Form_rules(this);
            form_rules.Show();
            this.Hide();  // Ховаю головне меню
        }

        // Перехід до гри з 4-літерним словом
        private void button_4ltr_Click(object sender, EventArgs e)
        {
            Form_words form_words = new Form_words(4, this);
            form_words.Show();
            this.Hide();
        }
        // Перехід до гри з 5-літерним словом
        private void button_5ltr_Click(object sender, EventArgs e)
        {
            Form_words form_words = new Form_words(5, this);
            form_words.Show();
            this.Hide();
        }
        // Перехід до гри з 6-літерним словом
        private void button_6ltr_Click(object sender, EventArgs e)
        {
            Form_words form_words = new Form_words(6, this);
            form_words.Show();
            this.Hide();
        }

        // Таймер анімації голуба (рух вліво/вправо)
        private void timer_anim_Tick(object sender, EventArgs e)
        {
            if (goToRight)
            {
                AnimateRight();  // Показую кадр анімації руху праворуч
                x += 2;
                if (x >= 490)
                {
                    goToRight = false;
                    steps = 0;
                }
            }
            else
            {
                AnimateLeft();  // Показую кадр анімації руху ліворуч
                x -= 2;
                if (x <= 10)
                {
                    goToRight = true;
                    steps = 0;
                }
            }
            pictureBox_golub.Location = new Point(x, y);  // Задаю нову позицію голуба
        }
        // Анімація руху голуба вправо
        void AnimateRight()
        {
            switch (steps)
            {
                case 0: case 2: case 4: case 6: case 8:
                    pictureBox_golub.Image = Properties.Resources.GOLUB1;
                    break;
                case 1: case 3: case 5: case 7:
                    pictureBox_golub.Image = Properties.Resources.GOLUB2;
                    break;
                case 9:
                    pictureBox_golub.Image = Properties.Resources.GOLUB3;
                    break;
            }
            steps++;
            if (steps > 9) steps = 0;  // Повертаюсь до першого кадру
        }
        // Анімація руху голуба вліво
        void AnimateLeft()
        {
            switch (steps)
            {
                case 0: case 2: case 4: case 6: case 8:
                    pictureBox_golub.Image = Properties.Resources.GOLUB4;
                    break;
                case 1: case 3: case 5: case 7:
                    pictureBox_golub.Image = Properties.Resources.GOLUB5;
                    break;
                case 9:
                    pictureBox_golub.Image = Properties.Resources.GOLUB6;
                    break;
            }
            steps++;
            if (steps > 9) steps = 0;  // Кадри по колу
        }

        // Завантаження форми: встановлюю іконку звуку
        private void Form_menu_Load(object sender, EventArgs e)
        {
            if (MusicPlayer.IsPlaying())
                button_sound.Text = "📢";
            else
                button_sound.Text = "🔇";
        }

        // Таймер для анімації wordle-картинки в pictureBox
        private void timer_animWordle_Tick(object sender, EventArgs e)
        {
            switch (slide % 5)  // Через кожні 5 тік — змінюю картинку
            {
                case 1:
                    pictureBox_wordle.Image = Properties.Resources.wordle1;
                    break;
                case 2:
                    pictureBox_wordle.Image = Properties.Resources.wordle2;
                    break;
                    // можна додати ще wordle3, wordle4, якщо є
            }
            slide++;
        }
    }
}