using System;                         // Базові типи і події
using System.Collections.Generic;     // Для List<T>
using System.ComponentModel;          // Для роботи з компонентами форми
using System.Drawing;                 // Для роботи з графікою (Image, Point, Color)
using System.Windows.Forms;           // Для елементів управління WinForms
namespace gra_slova
{
    // Клас вікна підтвердження виходу.
    public partial class Form_exit : Form
    {
        // Кадровий крок анімації голуба
        int exitAnimStep = 0;
        // Індекс картинки анімації
        int exitImageIndex = 0;
        // Список зображень голуба, що використовуються в анімації
        List<Image> loseImages = new List<Image>()
        {
            Properties.Resources.golubExit1, // перше зображення
            Properties.Resources.golubExit2  // друге зображення
        };

        // Посилання на форму, яку потрібно закрити
        Form_words closingForm;

        // Конструктор форми приймає посилання на форму гри
        public Form_exit(Form_words closingForm)
        {
            InitializeComponent(); // Ініціалізація елементів форми
            this.DoubleBuffered = true; // Зменшення мерехтіння при анімації
            this.closingForm = closingForm; // Зберігаємо посилання на форму гри
            // Початкові значення анімації
            exitAnimStep = 10;
            exitImageIndex = 0;
            timer_anim.Start(); // Запускаємо таймер анімації
            pictureBox_golub.SizeMode = PictureBoxSizeMode.StretchImage; // Масштабування зображення голуба
        }

        // Кнопка "Так" — закриває гру та повертає до меню
        private void button_yes_Click(object sender, EventArgs e)
        {
            closingForm.GetForm_Menu().Show(); // Показуємо головне меню
            closingForm.Close();               // Закриваємо форму гри
        }

        // Кнопка "Ні" — просто закриває це діалогове вікно
        private void button_no_Click(object sender, EventArgs e)
        {
            this.Close(); // Закриваємо діалог
        }

        // Обробник таймера — змінює зображення голуба кожні 10 тік
        private void timer_anim_Tick(object sender, EventArgs e)
        {
            exitAnimStep++; // Збільшуємо лічильник кадру

            if (exitAnimStep > 10)
            {
                exitAnimStep = 0;       // Скидаємо лічильник
                exitImageIndex++;       // Переходимо до наступної картинки

                if (exitImageIndex >= loseImages.Count)
                {
                    exitImageIndex = 0; // Починаємо з початку (анімація по колу)
                }

                pictureBox_golub.Image = loseImages[exitImageIndex]; // Встановлюємо нове зображення
            }
        }
    }
}
