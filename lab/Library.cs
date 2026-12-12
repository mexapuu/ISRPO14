public class Library
{
    private readonly List<Book> _books = new List<Book>();

    public void AddBook(Book book)
    {
        _books.Add(book);
    }

    public Book? FindBookByTitle(string title)
    {
        string clean = title.Trim().ToLower();
        foreach (Book book in _books)
        {
            if (book.Title.ToLower() == clean)
            {
                return book;
            }
        }
        return null;
    }
}