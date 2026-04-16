using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_26_04
{
    public class FeaturesBook
    {
        private string _title;
        private string _author;

        // Свойство для чтения и записи названия
        public string Title
        {
            get => _title;
            set => _title = value ?? throw new ArgumentNullException(nameof(value));
        }

        // Свойство только для чтения автора
        public string Author => _author;

        // Автоматическое свойство только для чтения издательства
        public string Publisher { get; }

        public int Year { get; set; }
        public int PageCount { get; set; }

        public FeaturesBook(string title, string author, string publisher, int year, int pageCount)
        {
            Title = title;
            _author = author;
            Publisher = publisher;
            Year = year;
            PageCount = pageCount;
        }

        // Вычисляемое свойство
        public string Information =>
            $"Название: {Title}, Автор: {Author}, Издательство: {Publisher}, Год: {Year}, Страниц: {PageCount}";
    }

}
