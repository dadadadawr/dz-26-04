using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_26_04
{
    public class MethodBook
    {
        private string title;
        private string author;
        private string publisher;
        private int year;
        private int pageCount;

        public MethodBook(string title, string author, string publisher, int year, int pageCount)
        {
            this.title = title;
            this.author = author;
            this.publisher = publisher;
            this.year = year;
            this.pageCount = pageCount;
        }

        // Методы вместо свойств
        public string GetTitle() => title;
        public void SetTitle(string newTitle) => title = newTitle ?? throw new ArgumentNullException(nameof(newTitle));

        public string GetAuthor() => author;

        public string GetPublisher() => publisher;

        public int GetYear() => year;
        public void SetYear(int newYear) => year = newYear;

        public int GetPageCount() => pageCount;
        public void SetPageCount(int newPageCount) => pageCount = newPageCount;

        // Метод вместо вычисляемого свойства
        public string GetInformation() =>
            $"Название: {title}, Автор: {author}, Издательство: {publisher}, Год: {year}, Страниц: {pageCount}";
    }

}
