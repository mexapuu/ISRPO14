public class Book
{
    public string Title { get; private set; }
    public bool IsIssued { get; private set; }

    public Book(string title)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Без названия" : title.Trim();
        IsIssued = false;
    }

    public void Issue()
    {
        IsIssued = true;
    }

    public void ReturnBook()
    {
        IsIssued = false;
    }
}