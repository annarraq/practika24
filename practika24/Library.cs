using System.Collections.Generic;

namespace Practice24
{
    public static class Library
    {
        public static List<Book> AllBooks { get; set; } = new List<Book>();

        static Library()
        {
            AllBooks.Add(new Book("Война и мир", "Толстой"));
            AllBooks.Add(new Book("Преступление и наказание", "Достоевский"));
            AllBooks.Add(new Book("Мастер и Маргарита", "Булгаков"));
        }
    }
}