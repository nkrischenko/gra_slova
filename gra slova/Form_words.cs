using System;                        // Базові типи і класи (наприклад, String, Exception, DateTime тощо)
using System.Collections.Generic;    // Колекції: List, Dictionary тощо
using System.ComponentModel;         // Інструменти для розширення дизайну WinForms
using System.Drawing;                // Графічні об'єкти: Color, Point, Size
using System.Linq;                   // Запити LINQ до колекцій
using System.Windows.Forms;          // Компоненти форми WinForms
using System.IO;                     // Робота з файлами

namespace gra_slova
{
    // Клас, що представляє форму гри. Наслідується від базового класу Form — принцип наслідування.
    public partial class Form_words : Form
    {
        // Поля, що відповідають за анімацію голуба
        int steps = 0;                     // Лічильник кроків анімації
        int frame = 0;                     // Кадр анімації
        int flyGolubX = 220, flyGolubY = 65;   // Початкові координати голуба, що летить
        int goGolubX = 10, goGolubY = 740;     // Початкові координати голуба, що йде
        bool goToRight = true;            // Напрямок руху голуба

        int golubDomStep = 0;             // Лічильник кадрів голуба над домом
        int golubDomTooStep = 0;          // Лічильник кадрів другого голуба внад домом

        // Ігрова логіка
        private string hiddenWord = "";   // Слово, яке потрібно відгадати — інкапсуляція (приватне поле)
        private int wordLength = 4;       // Довжина слова
        private int maxTries = 6;         // Кількість спроб
        private int currentTries = 0;     // Поточна спроба
        private int currentRow = 0;       // Поточний рядок (спроба)
        private int currentCol = 0;       // Поточна колонка для введення символу

        // Словники
        private List<string> dictionary = new List<string>();             // Всі можливі слова — використання колекцій
        private List<string> hiddenWordsDictionary = new List<string>(); // Слова, з яких вибирається приховане

        private List<Button> allLetterButtons = new List<Button>();      // Кнопки алфавіту

        // Візуальні компоненти гри
        private Panel[,] panels;     // Панелі для сітки слів
        private Label[,] letters;    // Тексти літер в панелях

        // Таймер гри
        private TimeSpan time_span = TimeSpan.Zero; // Відлік часу
        private Form_menu formMenu;  // Посилання на головне меню


        // Конструктор форми, ініціалізує форму, прив’язує рівень гри та форму-меню
        public Form_words(int level, Form_menu f)
        {
            InitializeComponent();   // Ініціалізація елементів форми
            formMenu = f;            // Зберігаємо посилання на головне меню
            this.DoubleBuffered = true; // Подвійне буферування — зменшення миготіння анімацій

            wordLength = level;         // Встановлюємо довжину слова згідно обраного рівня
            panels = new Panel[wordLength, maxTries];  // Ініціалізуємо сітку панелей
            letters = new Label[wordLength, maxTries]; // Ініціалізуємо сітку міток

            CreateGrid();        // Створення ігрового поля
            LoadWords();         // Завантаження словника
            ChooseHiddenWord();  // Випадковий вибір слова

            // Налаштування анімації голубів
            pictureBox_golub2.Location = new Point(goGolubX, goGolubY);
            pictureBox_golub2.SizeMode = PictureBoxSizeMode.StretchImage;
            timer_animGoGolub.Start(); // Голуб ходить

            pictureBox_golubFly.Location = new Point(flyGolubX, flyGolubY);
            pictureBox_golubFly.SizeMode = PictureBoxSizeMode.StretchImage;
            timer_animGolubFly.Start(); // Голуби летить

            pictureBox_golubDom.SizeMode = PictureBoxSizeMode.StretchImage;
            timer_animGolubDom.Start(); // Голуб над домом
            pictureBox_golubDomToo.SizeMode = PictureBoxSizeMode.StretchImage;
            timer_animGolubDomToo.Start(); // Другий голуб ад домом
        }

        // Геттер до головного меню — принцип інкапсуляці
        public Form_menu GetForm_Menu()
        {
            return formMenu;
        }

        // Створення ігрової сітки панелей і міток
        private void CreateGrid()
        {
            int panelSize = 50; // Розмір клітинки
            int panelSpacing = 60; // Відстань між клітинками
            int gridWidth = wordLength * panelSpacing;
            int StartX = (this.ClientSize.Width - gridWidth) / 2; // Центрування по ширині
            int startY = 150;

            for (int row = 0; row < maxTries; row++)
            {
                for (int col = 0; col < wordLength; col++)
                {
                    // Створення панелі
                    Panel panel = new Panel()
                    {
                        Location = new Point(StartX + col * panelSpacing, startY + row * panelSpacing),
                        Size = new Size(panelSize, panelSize),
                        BackColor = Color.LightGray,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    // Вставка мітки в панель
                    Label label = new Label()
                    {
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Calibri", 20, FontStyle.Bold),
                        Text = ""
                    };

                    // Додаємо мітку в панель і панель у форму
                    panel.Controls.Add(label);
                    panels[col, row] = panel;
                    letters[col, row] = label;
                    Controls.Add(panel); // Додаємо на форму
                }
            }
        }

        // Завантаження відповідного словника
        private void LoadWords()
        {
            string filePath = "";

            switch (wordLength)
            {
                case 4: filePath = "dictionary_4.txt"; break;
                case 5: filePath = "dictionary_5.txt"; break;
                case 6: filePath = "dictionary_6.txt"; break;
            }

            // Читання файлу словника
            if (File.Exists(filePath))
            {
                dictionary = File.ReadLines(filePath).ToList();
                hiddenWordsDictionary = dictionary.ToList();
            }
            else
            {
                MessageBox.Show("Словник не знайдено!!");
                this.Close(); // Закриваємо гру
            }
        }

        // Вибір слова для відгадування
        private void ChooseHiddenWord()
        {
            Random rnd = new Random();
            int index = rnd.Next(dictionary.Count);
            hiddenWord = hiddenWordsDictionary[index].ToUpper(); // У верхньому регістрі
            hiddenWordsDictionary.RemoveAt(index); // Видаляємо, щоб не повторилось
        }

        // Обробник натискання на будь-яку літерну кнопку (екранна клавіатура).
        private void btn_letters_Click(object sender, EventArgs e)
        {
            // Перевіряємо, що sender — це кнопка, її Tag — літера, і вона має довжину 1
            if (sender is Button btn && btn.Tag is string letter && letter.Length == 1)
            {
                PlaceChar(letter[0]); // Вставляємо символ у відповідну клітинку
            }
            this.ActiveControl = button_check; // Повертаємо фокус на кнопку перевірки
        }

        // Метод для вставки символу в поточну клітинку
        private void PlaceChar(char c)
        {
            // Якщо ще не заповнено всі стовпці слова
            if (currentCol < wordLength)
            {
                // Встановлюємо введену літеру у відповідну клітинку
                letters[currentCol, currentRow].Text = c.ToString().ToUpper();
                currentCol++; // Переходимо до наступної клітинки
            }
        }

        // Метод для виклику вікна підтвердження виходу з гри
        private void button_close_Click(object sender, EventArgs e)
        {
            // Створюємо нову форму підтвердження виходу
            Form_exit form_exit = new Form_exit(this);
            // Якщо користувач натиснув OK, то дія могла б бути визначена тут
            if (form_exit.ShowDialog() == DialogResult.OK)
            {
                // можливо вийти з гри або повернутись в меню
            };
        }

        // Метод, який виконується при завантаженні форми
        private void Form_words_Load(object sender, EventArgs e)
        {
            // Перебираємо всі контролери на формі
            foreach (Control control in this.Controls)
            {
                // Якщо контрол — це кнопка з літерою
                if (control is Button btn && btn.Tag != null)
                {
                    allLetterButtons.Add(btn); // Додаємо її до списку кнопок з літерами
                }
            }
        }

        // Метод для видалення останньої введеної літери
        private void button_erase_Click(object sender, EventArgs e)
        {
            // Якщо є що видалити
            if (currentCol > 0)
            {
                currentCol--; // Переходимо назад на одну клітинку
                letters[currentCol, currentRow].Text = ""; // Очищаємо текст
            }
        }

        // Метод перевірки введеного слова
        private void button_check_Click(object sender, EventArgs e)
        {
            string guess = ""; // Введене слово

            // Формуємо слово із клітинок
            for (int i = 0; i < wordLength; i++)
            {
                guess += letters[i, currentTries].Text;
            }

            // Якщо слово неправильне або не повної довжини
            if (!dictionary.Contains(guess.ToLower()) || currentCol != wordLength)
            {
                for (int i = 0; i < wordLength; i++)
                {
                    letters[i, currentRow].Text = ""; // Очищаємо введення
                }

                currentCol = 0; // Починаємо заново введення
                Form_WrongWord form_WW = new Form_WrongWord(); // Повідомлення про помилку
                form_WW.ShowDialog();
                return;
            }

            // Копії масивів для перевірки
            char[] goal = hiddenWord.ToCharArray();
            char[] guessChars = guess.ToCharArray();
            char[] originalGuessChars = guess.ToCharArray();

            Color[] c = new Color[wordLength]; // Масив кольорів для клітинок

            // Зелений: правильна літера і позиція
            for (int i = 0; i < wordLength; i++)
            {
                if (guessChars[i] == goal[i])
                {
                    c[i] = Color.Green;
                    goal[i] = '-'; // Позначаємо, що ця літера вже використана
                    guessChars[i] = '+'; // Теж позначаємо
                }
            }

            // Жовтий: правильна літера, неправильна позиція
            for (int i = 0; i < wordLength; i++)
            {
                if (guessChars[i] != '+')
                {
                    int index = Array.IndexOf(goal, guessChars[i]);
                    if (index != -1)
                    {
                        c[i] = Color.Gold;
                        goal[index] = '-';
                    }
                    else
                    {
                        c[i] = Color.DimGray; // Немає такої літери
                    }
                }
            }

            // Застосовуємо кольори до клітинок
            for (int i = 0; i < wordLength; i++)
            {
                panels[i, currentTries].BackColor = c[i];
                MarkLetterButtonGray(originalGuessChars[i], c[i]); // Оновлюємо колір кнопки з літерою
            }

            // Якщо вгадано слово
            if (guess == hiddenWord)
            {
                timer_time.Stop();
                ShowResult(true);
                return;
            }

            // Переходимо до наступної спроби
            currentTries++;
            currentRow++;
            currentCol = 0;

            // Якщо закінчились спроби
            if (currentTries == maxTries)
            {
                timer_time.Stop();
                ShowResult(false);
            }
        }

        // Допоміжний метод — замальовує кнопку з літерою сірим
        private void MarkLetterButtonGray(char ch, Color color)
        {
            // Якщо літера жовта або зелена — не фарбуємо сірим
            if (color == Color.Gold || color == Color.Green)
                return;

            foreach (var btn in allLetterButtons)
            {
                if (btn.Text.Equals(ch.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    // Не змінюємо, якщо вже фарбована в жовтий або зелений
                    if (btn.BackColor == Color.Gold || btn.BackColor == Color.Green)
                        return;

                    btn.BackColor = Color.Gray;
                    break;
                }
            }
        }

        // Вивід результату — виклик форми з повідомленням про перемогу/поразку
        private void ShowResult(bool won)
        {
            Form_result form_result = new Form_result(this);
            form_result.SetResult(won, hiddenWord, label_time.Text, wordLength);
            form_result.Show();
        }

        // Метод для кнопки "Допомога" — показати результат і зупинити таймер
        private void button_help_Click(object sender, EventArgs e)
        {
            timer_time.Stop();
            ShowResult(false);
        }

        // Таймер для відображення часу гри
        private void timer_time_Tick(object sender, EventArgs e)
        {
            time_span = time_span.Add(TimeSpan.FromSeconds(1)); // Додаємо секунду
            label_time.Text = time_span.ToString(@"hh\:mm\:ss"); // Формат часу
        }

        // Анімація голуба, що ходить
        private void timer_animGoGolub_Tick(object sender, EventArgs e)
        {
            if (goToRight)
            {
                goGolubX += 3;
                if (goGolubX >= 540)
                {
                    goToRight = false;
                    steps = 0;
                }
            }
            else
            {
                goGolubX -= 3;
                if (goGolubX <= 10)
                {
                    goToRight = true;
                    steps = 0;
                }
            }

            // Зміна зображення кожні 5 тік (прибл. раз на 250 мс)
            steps++;
            if (steps >= 5)
            {
                steps = 0;
                frame = (frame + 1) % 10;

                if (goToRight)
                    AnimateRight(frame);
                else
                    AnimateLeft(frame);
            }

            pictureBox_golub2.Location = new Point(goGolubX, goGolubY);

        }
        // Анімація руху голуба праворуч
        void AnimateRight(int frame)
        {
            switch (frame)
            {
                case 0:
                case 2:
                case 4:
                case 6:
                case 8:
                    pictureBox_golub2.Image = Properties.Resources.GOLUB1;
                    break;
                case 1:
                case 3:
                case 5:
                case 7:
                    pictureBox_golub2.Image = Properties.Resources.GOLUB2;
                    break;
                case 9:
                    pictureBox_golub2.Image = Properties.Resources.GOLUB3;
                    break;
            }
        }
        // Анімація руху голуба ліворуч
        void AnimateLeft(int frame)
        {
            switch (frame)
            {
                case 0:
                case 2:
                case 4:
                case 6:
                case 8:
                    pictureBox_golub2.Image = Properties.Resources.GOLUB4;
                    break;
                case 1:
                case 3:
                case 5:
                case 7:
                    pictureBox_golub2.Image = Properties.Resources.GOLUB5;
                    break;
                case 9:
                    pictureBox_golub2.Image = Properties.Resources.GOLUB6;
                    break;
            }   
        }

        // Анімація голуба на будинку
        private void timer_animGolubDom_Tick(object sender, EventArgs e)
        {
            switch (golubDomStep % 20)
            {
                case 1:
                    pictureBox_golubDom.Image = Properties.Resources.golubDom1;
                    break;
                case 2:
                    pictureBox_golubDom.Image = Properties.Resources.golubDom2;
                    break;
            }
            golubDomStep++;
        }
        // Анімація другого голуба на будинку
        private void timer_animGolubDomToo_Tick(object sender, EventArgs e)
        {
            switch (golubDomTooStep % 20)
            {
                case 1:
                    pictureBox_golubDomToo.Image = Properties.Resources.golubDom2;
                    break;
                case 2:
                    pictureBox_golubDomToo.Image = Properties.Resources.golubDom1;
                    break;
            }
            golubDomTooStep++;
        }

        // Обробка натискань клавіш
        private void Form_words_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = Char.ToUpper(e.KeyChar); // Перетворюємо велику літеру
            if ("ФИСВУАПРШОЛДТЩЗЙКЕГМЦЧНЯХЮЖЄЇҐБІЬ".Contains(c))
            {
                PlaceChar(c); // Додаємо букву
            }
            else if (e.KeyChar == '\b') // Backspace
            {
                button_erase.PerformClick();
            }
            else if (e.KeyChar == (char)13) // Enter
            {
                button_check.PerformClick();
            }
        }

        // Анімація голуба, що летить
        private void timer_animGolubFly_Tick(object sender, EventArgs e)
        {
            // Рух праворуч
            flyGolubX += 5;

            // Анімація
            switch (steps)
            {
                case 0:
                case 1:
                case 2:
                    pictureBox_golubFly.Image = Properties.Resources.golubFly1;
                    break;

                case 3:
                case 4:
                case 5:
                    pictureBox_golubFly.Image = Properties.Resources.golubFly2;
                    break;
            }

            steps++;
            if (steps > 5)
            {
                steps = 0;
            }

            // Повернення до початку
            if (flyGolubX >= 600)
            {
                flyGolubX = 220; // Початкове положення
            }

            pictureBox_golubFly.Location = new Point(flyGolubX, flyGolubY);

        }
    }
}