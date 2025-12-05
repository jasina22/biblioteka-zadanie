using UnityEngine;
using TMPro; // WA¯NE! TMP zamiast zwyk³ego UI

public class biblioteka : MonoBehaviour
{
    [System.Serializable]
    public class Book
    {
        public string title;
        public Book(string title)
        {
            this.title = title;
        }
    }

    public Book[] books = new Book[]
    {
        new Book("Hobbit"),
        new Book("Dziady"),
        new Book("Harry Potter")
    };

    // --- UI Z TEXTMESH PRO ---
    public TMP_InputField inputAdd;
    public TMP_InputField inputRemove;
    public TextMeshProUGUI bookListText;

    private void Start()
    {
        ShowBooks();
    }

    public void ShowBooks()
    {
        bookListText.text = "Lista ksi¹¿ek:\n";

        for (int i = 0; i < books.Length; i++)
        {
            bookListText.text += (i + 1) + ". " + books[i].title + "\n";
        }
    }

    // WYWO£YWANE Z PRZYCISKU
    public void AddBook_UI()
    {
        string title = inputAdd.text;

        if (string.IsNullOrEmpty(title))
            return;

        AddBook(new Book(title));
        inputAdd.text = "";
    }

    // LOGIKA
    private void AddBook(Book b)
    {
        Book[] newArray = new Book[books.Length + 1];

        for (int i = 0; i < books.Length; i++)
            newArray[i] = books[i];

        newArray[newArray.Length - 1] = b;
        books = newArray;

        ShowBooks();
    }

    // WYWO£YWANE Z PRZYCISKU
    public void RemoveBook_UI()
    {
        if (!int.TryParse(inputRemove.text, out int number))
            return;

        RemoveBook(number - 1);
        inputRemove.text = "";
    }

    // LOGIKA
    private void RemoveBook(int index)
    {
        if (index < 0 || index >= books.Length)
            return;

        Book[] newArray = new Book[books.Length - 1];
        int j = 0;

        for (int i = 0; i < books.Length; i++)
        {
            if (i != index)
                newArray[j++] = books[i];
        }

        books = newArray;

        ShowBooks();
    }
}

