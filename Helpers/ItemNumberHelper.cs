using System;
using System.Linq;
using UP_02.models;

namespace UP_02.Helpers
{
    /// <summary>
    /// Хелпер для генерации уникальных артикулов товаров.
    /// Формат: буква + 3 цифры + буква + 1 цифра (например, A112T4).
    /// </summary>
    public static class ItemNumberHelper
    {
        /// <summary>
        /// Генерирует уникальный артикул, отсутствующий в базе данных.
        /// </summary>
        /// <returns>Строка-артикул длиной 6 символов.</returns>
        public static string Generate()
        {
            Random random = new Random();
            string itemNumber;

            do
            {
                // Первая буква: A-Z
                char firstLetter = (char)('A' + random.Next(26));

                // Три цифры: 100-999 (чтобы всегда ровно 3)
                int digits = random.Next(100, 1000);

                // Вторая буква: A-Z
                char secondLetter = (char)('A' + random.Next(26));

                // Последняя цифра: 0-9
                int lastDigit = random.Next(0, 10);

                itemNumber = $"{firstLetter}{digits}{secondLetter}{lastDigit}";
            }
            // Проверка уникальности по БД
            while (Core.Context.Products.Any(p => p.ItemNumber == itemNumber));

            return itemNumber;
        }
    }
}