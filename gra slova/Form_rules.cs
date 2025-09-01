using System;                          // Базові типи
using System.Collections.Generic;      // Колекції (List, Dictionary тощо)
using System.ComponentModel;           // Компоненти форми
using System.Drawing;                  // Графічні об’єкти (Image, Color, Point)
using System.Windows.Forms;            // Контролери WinForms


namespace gra_slova
{
    // Клас `Form_rules` є спадкоємцем класу `Form` (вбудованого у WinForms)
    public partial class Form_rules : Form
    {
        // Лічильник кадрів анімації голуба
        int step = 0;
        // Індекс поточного слайда (правила гри)
        int currentSlide = 0;
        // Список зображень зі слайдами правил
        private List<Image> rulesImage = new List<Image>();
        // Посилання на головне меню для повернення після закриття форми
        Form_menu form_menu;

        // Конструктор форми, приймає головне меню як параметр
        public Form_rules(Form_menu menu)
        {
            InitializeComponent(); // Ініціалізація усіх контролів форми

            form_menu = menu; // Зберігаємо посилання на головну форму
            this.DoubleBuffered = true; // Включаємо подвійне буферування для плавної анімації
            this.TransparencyKey = Color.Empty; // Встановлення кольору прозорості

            // Налаштовуємо режим масштабування картинок (щоб вони розтягувались до PictureBox)
            pictureBox_rules.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox_golub.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        // Метод обробки натискання кнопки закриття (повернення до меню)
        private void button_close_Click(object sender, EventArgs e)
        {
            form_menu.Show(); // Показуємо головну форму
            this.Close();     // Закриваємо поточну форму
        }

        // Метод обробки кнопки "назад" (перехід до попереднього слайда)
        private void button_last_Click(object sender, EventArgs e)
        {
            if (currentSlide > 0) // Якщо це не перший слайд
            {
                currentSlide--;   // Зменшуємо індекс
                UpdateSlide();    // Оновлюємо зображення
            }
        }

        // Метод обробки кнопки "далі" (перехід до наступного слайда)
        private void button_next_Click(object sender, EventArgs e)
        {
            if (currentSlide < rulesImage.Count - 1) // Якщо не останній слайд
            {
                currentSlide++;   // Переходимо вперед
                UpdateSlide();    // Оновлюємо зображення
            }
        }

        // Обробка таймера — відповідає за анімацію голуба
        private void timer_anim_Tick(object sender, EventArgs e)
        {
            // Кожні кілька кроків змінюється кадр (всього 14 кадрів у циклі)
            switch (step % 14)
            {
                case 0:
                    pictureBox_golub.Image = Properties.Resources.golubRule2; // Кадр 1
                    break;

                case 1: case 3: case 5: case 7: case 9: case 11: case 13:
                    pictureBox_golub.Image = Properties.Resources.golubRule3; // Кадр 2
                    break;

                case 2: case 4: case 6: case 8: case 10: case 12:
                    pictureBox_golub.Image = Properties.Resources.golubRule1; // Кадр 3
                    break;
            }
            step++; // Переходимо до наступного кадру
        }

        // Метод обробки події завантаження форми
        private void Form_rules_Load(object sender, EventArgs e)
        {
            // Заповнюємо список зображень слайдів (з ресурсів проєкту)
            rulesImage = new List<Image>()
            {
                Properties.Resources.rules1,
                Properties.Resources.rules2,
                Properties.Resources.rules3,
                Properties.Resources.rules4,
                Properties.Resources.rules5,
                Properties.Resources.rules6,
                Properties.Resources.rules7
            };

            // Встановлюємо перший слайд
            currentSlide = 0;
            UpdateSlide(); // Оновлення вікна
        }

        // Метод, що оновлює відображення зображення правила
        private void UpdateSlide()
        {
            pictureBox_rules.Image = rulesImage[currentSlide]; // Завантажуємо відповідний слайд

            // Доступність кнопки "назад"
            button_last.Enabled = currentSlide > 0;

            // Доступність кнопки "вперед"
            button_next.Enabled = currentSlide < rulesImage.Count - 1;
        }
    }
}
