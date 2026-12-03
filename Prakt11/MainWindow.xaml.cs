using System.Text.RegularExpressions;
using System.Windows;

namespace Prakt11
{
    /// <summary>
    /// Главное окно программы
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Кнопка выполнения 1-го задания
        private void BtnTask1_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем список перед новым выводом
            lbResult1.Items.Clear();

            // Берем строку из первого текстового поля
            string s = tbInput1.Text;

            // Шаблон: по краям 'a', внутри \d+ (любая цифра 1 и более раз)
            string pattern = @"a\d+a";

            // Вызываем метод поиска из нашего модуля RegexModule
            MatchCollection matches = RegexModule.FindMatches(s, pattern);

            // Если совпадения найдены — выводим их в ListBox через простой цикл
            if (matches.Count > 0)
            {
                for (int i = 0; i < matches.Count; i++)
                {
                    lbResult1.Items.Add(matches[i].Value);
                }
            }
            else
            {
                MessageBox.Show("Совпадений не найдено");
            }
        }

        // Кнопка выполнения 2-го задания
        private void BtnTask2_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем список перед новым выводом
            lbResult2.Items.Clear();

            // Берем строку из второго текстового поля
            string s = tbInput2.Text;

            // Шаблон: по краям 'a', а внутри [^ex\s] — любой символ, КРОМЕ 'e', 'x' и пробела (\s)
            string pattern = @"a[^ex\s]a";

            // Вызываем метод поиска из модуля RegexModule
            MatchCollection matches = RegexModule.FindMatches(s, pattern);

            // Если совпадения найдены выводим
            if (matches.Count > 0)
            {
                for (int i = 0; i < matches.Count; i++)
                {
                    lbResult2.Items.Add(matches[i].Value);
                }
            }
            else
            {
                MessageBox.Show("Совпадений не найдено");
            }
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Разработчик: Иванов Иван Иванович (впиши свои ФИО!)\n" +
                "Практическая работа №11 (Вариант 12)\n\n" +
                "Задание:\n" +
                "1. Дана строка 'a1a a22a a333a a4444a a55555a aba aca'. Найти строки, в которых по краям стоят буквы 'a', а между ними любое количество цифр.\n" +
                "2. Дана строка 'aba aea aca aza axa a-a a#a'. Найти строки, в которых по краям стоят буквы 'a', а между ними - не 'e' и не 'x'.",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}