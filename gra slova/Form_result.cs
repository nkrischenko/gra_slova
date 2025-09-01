using System;                        // Базові типи, події та інше
using System.Collections.Generic;    // Списки, колекції
using System.ComponentModel;         // Для підтримки компонентів у WinForms
using System.Drawing;                // Робота з графікою (картинки, кольори)
using System.Linq;                   // Для LINQ-операцій (використовується в Except())
using System.Windows.Forms;          // Основна бібліотека для створення WinForms UI
using System.IO;                     // Для роботи з файлами (читаємо словники)

namespace gra_slova
{
    // Клас форми результату гри — наслідує стандартний клас форми
    public partial class Form_result : Form
    {
        int winAnimStep = 0;            // Лічильник кадрів переможної анімації
        int loseAnimStep = 0;           // Лічильник для анімації поразки
        int loseImageIndex = 0;         // Індекс поточного кадру анімації поразки

        // Список зображень для поразки, чергуються для створення анімації
        List<Image> loseImages = new List<Image>()
        {
            Properties.Resources.golubClip2,
            Properties.Resources.golubClip1
        };

        // Статичний список слів, які вже були використані
        private static List<string> useWords = new List<string>();

        private int wordLength = 4;      // Довжина поточного слова
        Form_words closingForm;         // Посилання на закриту форму гри

        // Конструктор форми результату
        public Form_result(Form_words closingForm)
        {
            InitializeComponent();           // Ініціалізація компонентів форми
            this.DoubleBuffered = true;      // Уникає мерехтіння при анімації
            this.closingForm = closingForm;  // Зберігаємо посилання на попередню форму
            this.TransparencyKey = Color.Empty; // якщо використовувалася прозорість
            pictureBox_resultGame.SizeMode = PictureBoxSizeMode.StretchImage; // Зображення тягнеться на PictureBox

        }

        // Обробник кнопки "Завершити" — повертає в головне меню
        private void button_finish_Click(object sender, EventArgs e)
        {
            closingForm.GetForm_Menu().Show(); // Показуємо меню
            this.Close();                      // Закриваємо цю форму
        }

        // Метод для налаштування результату (викликається після гри)
        public void SetResult(bool won, string word, string timeSpent, int level)
        {
            wordLength = level;                    // Зберігаємо рівень (довжина слова)
            label_resultTime.Text = timeSpent;     // Показуємо час на екрані

            // Якщо слово ще не використовувалося — додаємо в список
            if (!useWords.Contains(word.ToLower()))
            {
                useWords.Add(word.ToLower());
            }

            if (won) // Перемога
            {
                winAnimStep = 0;

                label_hiddenWord.Visible = true;                        // Показати слово
                pictureBox_resultGame.Image = Properties.Resources.golubWin1; // Початкова картинка
                label_result.Text = "ПЕРЕМОГААА!!✌🏻🥳";               // Текст перемоги
                label_hiddenWord.Text = $"слово було:\n{word}";        // Яке слово було

                timer_animWin.Start();                                 // Стартуємо анімацію
            }
            else // Поразка
            {
                label_hiddenWord.Visible = true;
                label_result.Text = $"ВИ ПРОГРАЛИ!!😿";
                label_hiddenWord.Text = $"слово було:\n{word}";

                loseAnimStep = 10;
                loseImageIndex = 0;
                timer_animLose.Start();                                // Анімація програшу
            }
        }

        // Метод для заміни прозорості на білий фон
        private Image RemoveTransparency(Image original)
        {
            Bitmap newBmp = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(newBmp))
            {
                g.Clear(Color.White);          // Білий фон
                g.DrawImage(original, 0, 0);   // Малюємо поверх
            }
            return newBmp; ;
        }

        // Таймер анімації перемоги
        private void timer_animWin_Tick(object sender, EventArgs e)
        {
            switch (winAnimStep % 15)
            {
                case 0:
                    pictureBox_resultGame.Image = Properties.Resources.golubWin3;
                    break;
                case 1: case 3: case 5: case 7: case 9:  case 11:  case 13:
                    pictureBox_resultGame.Image = Properties.Resources.golubWin2;
                    break;
                case 2: case 4:  case 6:  case 8:  case 10:  case 12:
                    pictureBox_resultGame.Image = Properties.Resources.golubWin1;
                    break;
            }
            winAnimStep++; // Зміна кадру
        }

        // Таймер анімації поразки
        private void timer_animLose_Tick(object sender, EventArgs e)
        {
            loseAnimStep++;

            if (loseAnimStep > 10)
            {
                loseAnimStep = 0;
                loseImageIndex++;
                // Повернення до початку, якщо кадри скінчились
                if (loseImageIndex >= loseImages.Count)
                {
                    loseImageIndex = 0;
                }
                pictureBox_resultGame.Image = loseImages[loseImageIndex]; // Встановлення картинки
            }
        }

        // Кнопка "Зіграти ще раз"
        private void button_playAgain_Click(object sender, EventArgs e)
        {
            Form_words newGame = null;
            bool foundWord = false;

            for (int trys = 0; trys < 5; trys++) // Спроба до 5 разів знайти невикористане слово
            {
                var dictionaryFile = $"dictionary_{wordLength}.txt";

                if (File.Exists(dictionaryFile))
                {
                    var allWords = File.ReadAllLines(dictionaryFile).Select(x => x.Trim()).ToList(); // всі слова
                    var unsedWords = allWords.Except(useWords).ToList(); // ті, що ще не використовувались

                    if (unsedWords.Count > 0)
                    {
                        // Створюємо нову гру
                        newGame = new Form_words(wordLength, closingForm.GetForm_Menu());
                        closingForm.Close();
                        foundWord = true;
                        break;
                    }
                }
            }

            // Якщо не знайдено — обнулити список і почати з початку
            if (!foundWord)
            {
                MessageBox.Show("Слова закінчилися!!");
                useWords.Clear(); // Очистити список використаних слів
                newGame = new Form_words(wordLength, closingForm.GetForm_Menu());
                closingForm.Close();
            }

            newGame.Show();  // Запуск нової гри
            this.Close();    // Закриття форми результату
        }
    }
}
