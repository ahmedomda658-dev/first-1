int pages = 464;
if (pages > 300)
{
    Console.WriteLine("Long Book");
}
else
{
    Console.WriteLine("Short Book");
}

bool isAvailable = true;
if (pages > 300 && isAvailable == true)
{
    Console.WriteLine("You can borrow this book");
}

string title = "Refactoring";
switch (title)
{
    case "Clean Code":
        Console.WriteLine("Great choice!");
        break;
    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;
    default:
        Console.WriteLine("Never heard of it");
        break;
}

string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
Console.WriteLine(sizeLabel);

string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine((i + 1) + ". " + books[i]);
}

int j = 0;
while (j < books.Length)
{
    Console.WriteLine(books[j]);
    j++;
}

int c = 1;
do
{
    Console.WriteLine("Checking book...");
    c++;
} while (c <= 3);

foreach (var book in books)
{
    Console.WriteLine(book);
}

foreach (var book in books)
{
    if (book == "Refactoring")
        break;

    Console.WriteLine(book);
}

foreach (var book in books)
{
    if (book == "The Pragmatic Programmer")
        continue;

    Console.WriteLine(book);
}

PrintFirstBook();

void PrintFirstBook()
{
    if (books.Length == 0)
        return;

    Console.WriteLine(books[0]);
}