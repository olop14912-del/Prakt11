using System.Text.RegularExpressions;

namespace Prakt11
{
    /// <summary>
    /// Программный модуль для поиска подстрок с помощью регулярных выражений
    /// </summary>
    public static class RegexModule
    {
        /// <summary>
        /// Находит все совпадения в тексте по заданному шаблону
        /// </summary>
        /// <param name="text">Исходная строка, в которой ищем</param>
        /// <param name="pattern">Шаблон регулярного выражения</param>
        /// <returns>Коллекция найденных строк</returns>
        public static MatchCollection FindMatches(string text, string pattern)
        {
            // Создаем объект класса Regex с нужным шаблоном
            Regex regex = new Regex(pattern);

            // Ищем все совпадения в строке text и возвращаем результат
            return regex.Matches(text);
        }
    }
}