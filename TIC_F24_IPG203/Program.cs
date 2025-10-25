using System;
using System.Collections.Generic;

public interface ILibraryItem
{
    string Id { get; }
    void Display_Infor();
    bool Borrow();
    void ReturnCopy();
    string Title { get; set; }
}

public abstract class LibraryItem : ILibraryItem
{
    public event ItemHandler OnItemChanged;
    public delegate void ItemHandler(string itemId, string msg);

    private readonly string id;
    private string title;
    private int availableCopies;
    private int totalCopies;

    public string Id => id;

    protected LibraryItem(string id, string title, int copies)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id required");

        this.id = id;
        Title = title;
        TotalCopies = copies;
        AvailableCopies = copies;
    }

    public virtual bool Borrow()
    {
        if (AvailableCopies <= 0)
        {
            OnItemChanged?.Invoke(this.Id, $"No copies for {Title}");
            return false;
        }
        AvailableCopies--;
        OnItemChanged?.Invoke(this.Id, $"{Title} borrowed. Left: {AvailableCopies}");
        return true;
    }

    public int AvailableCopies
    {
        get { return availableCopies; }
        protected set
        {
            availableCopies = value;
            if (availableCopies == 0)
                OnItemChanged?.Invoke(this.Id, $"Item {Title} out of stock");
        }
    }

    public string Title
    {
        get { return title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title required");
            title = value;
        }
    }

    public int TotalCopies
    {
        get { return totalCopies; }
        protected set
        {
            if (value <= 0)
                throw new ArgumentException("Copies must be positive");
            totalCopies = value;
        }
    }

    public abstract void Display_Infor();

    public virtual void ReturnCopy()
    {
        if (AvailableCopies < TotalCopies)
        {
            AvailableCopies++;
            OnItemChanged?.Invoke(this.Id, $"{Title} returned. Now: {AvailableCopies}");
        }
    }
}

public class Book_Item : LibraryItem
{
    public Book_Item(string id, string title, int copies, string author) : base(id, title, copies)
    {
        Book_Author = author;
    }

    public string Book_Author { get; set; }

    public override void Display_Infor()
    {
        Console.WriteLine($"[BOOK] {Title} - {Book_Author} | Available: {AvailableCopies}");
    }
}

public class Magazine : LibraryItem
{
    public Magazine(string id, string title, int copies, int issue) : base(id, title, copies)
    {
        IssueNumber = issue;
    }

    public int IssueNumber { get; set; }

    public override void Display_Infor()
    {
        Console.WriteLine($"[MAGAZINE] {Title} Issue {IssueNumber} | Available: {AvailableCopies}");
    }
}

public class DVD : LibraryItem
{
    public DVD(string id, string title, int copies, int duration) : base(id, title, copies)
    {
        Duration = duration;
    }

    public int Duration { get; set; }

    public override void Display_Infor()
    {
        Console.WriteLine($"[DVD] {Title} - {Duration}min | Available: {AvailableCopies}");
    }
}

public class Catalog
{
    private List<LibraryItem> items = new List<LibraryItem>();
    public static int TotalItems { get; set; } = 0;

    public void ShowAll()
    {
        foreach (var item in items)
            item.Display_Infor();
        Console.WriteLine($"Total available in library: {TotalItems}");
    }

    public void AddItem(LibraryItem item)
    {
        items.Add(item);
        TotalItems += item.AvailableCopies;
        item.OnItemChanged += HandleEvent;
    }

    public bool BorrowItem(string id)
    {
        var iteem = items.Find(x => x.Id == id);
        if (iteem == null) return false;

        bool success = iteem.Borrow();
        if (success)
            TotalItems--;

        return success;
    }

    private void HandleEvent(string itemId, string msg)
    {
        Console.WriteLine($"[EVENT] {itemId}: {msg}");
    }

    public void ReturnItem(string id)
    {
        var item = items.Find(x => x.Id == id);
        if (item == null) return;

        int befor = item.AvailableCopies;
        item.ReturnCopy();
        if (item.AvailableCopies > befor)
            TotalItems++;
    }
}

public static class Validator
{
    public static bool CheckPositive(int n) => n > 0;
    public static bool CheckString(string s) => !string.IsNullOrWhiteSpace(s);
}

public class Program
{
    public static void Main()
    {
        Catalog catalog = new Catalog();

        var book1 = new Book_Item("B1", "OOP Basics", 2, "Smith");
        var magazine1 = new Magazine("M1", "Tech Today", 1, 55);
        var dvd1 = new DVD("D1", "C# Tutorial", 1, 100);

        catalog.AddItem(book1);
        catalog.AddItem(magazine1);
        catalog.AddItem(dvd1);

        Console.WriteLine("START CATALOG");
        catalog.ShowAll();
        Console.WriteLine("-----------");

        Console.WriteLine("TEST BORROW:");
        catalog.BorrowItem("M1");
        catalog.BorrowItem("M1");
        catalog.BorrowItem("B1");

        Console.WriteLine("TEST RETURN:");
        catalog.ReturnItem("B1");
        catalog.ReturnItem("M1");

        Console.WriteLine("FINAL CATALOG");
        catalog.ShowAll();
    }
}