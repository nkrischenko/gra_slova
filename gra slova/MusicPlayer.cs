using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media; // Для роботи з аудіо (SoundPlayer)

namespace gra_slova
{
    // Внутрішній клас MusicPlayer — інкапсулює логіку відтворення фонової музики
    internal class MusicPlayer
    {
        // Статичне поле — об'єкт для відтворення звуку з файлу
        private static SoundPlayer player = new SoundPlayer("music.wav");

        // Статична змінна, яка вказує чи зараз музика грає
        private static bool isPlaying = true;

        // Статичний конструктор — виконується один раз при першому зверненні до класу
        static MusicPlayer()
        {
            try
            {
                // Завантажити аудіофайл у пам’ять
                player.Load();

                // Почати відтворення в циклі
                player.PlayLooping();
            }
            catch
            {
            }
        }

        // Статичний метод — перемикає стан(грати/зупинити)
        public static void Toggle()
        {
            if (isPlaying)
            {
                // Зупинити музику
                player.Stop();
                isPlaying = false;
            }
            else
            {
                // Відтворювати музику в циклі
                player.PlayLooping();
                isPlaying = true;
            }
        }

        // Повертає поточний стан — чи грає музика
        public static bool IsPlaying()
        {
            return isPlaying;
        }
    }
}
