//Create production list
ProductList productList = new ProductList();

//Add items until user enter "q" and print the list
inputProductLoop();

//New loop
while (true)
{
    bool quitProgram = false;
    productList.ColoredString("To enter a new product - enter \"P\" | To search for a product - enter: \"S\" | To quit - enter: \"Q\" ",
    ConsoleColor.Blue);

    string userInput = Console.ReadLine().Trim().ToLower() ?? "None";

    switch (userInput)
    {
        case ("p"):
            inputProductLoop();
            break;

        case ("s"):
            Console.Write("Enter a Product Name: ");
            string? inputSearchName = Console.ReadLine();
            productList.Display(inputSearchName);
            break;

        case("q"):
            quitProgram = true;
            break;

        default:
            Console.WriteLine("Invalid input");
            break;
    }

    if (quitProgram == true) break;
}

//Functions
void inputProductLoop()
{
    while (true)
    {
        bool enterQ = productList.AddItem();
        if (!enterQ) break;
    }

    //Print the list
    productList.Display();
}

//Classes
public class ProductList
{
    //Variables
    private List<Product> productList = new List<Product>();

    //Initial
    public ProductList()
    {
    }

    //Methods
    public bool AddItem()
    {
        ColoredString("To enter a new product - follow the steps | To quit - enter: \"Q\" ", ConsoleColor.Yellow);

        Console.Write("Enter a Catergory: ");

        string inputCatergory = Console.ReadLine() ?? "Unknown";

        if (inputCatergory.Trim().ToLower() == "q") return false;

        Console.Write("Enter a Product Name: ");
        string inputName = Console.ReadLine() ?? "Unknown";

        Console.Write("Enter a Price: ");
        string? inputPrice = Console.ReadLine();

        //Error handling of the price
        if (decimal.TryParse(inputPrice, out decimal roundPrice))
        {
            roundPrice = Math.Round(roundPrice, 2); //Round to 2 decimals
            Product newProduct = new Product(inputCatergory, inputName, roundPrice);
            productList.Add(newProduct);
        }
        else Console.WriteLine("Invalid input of price. Please try again. ");

        return true;
    }

    public void Display(string? searchItem = null)
    {
        //Sort - order by price, from low to high
        var sortedList = productList
            .OrderBy(product => product.price)
            .ToList();

        //Print list
        Console.WriteLine(new string('-', 20 * 3));
        
        ColoredString("Category".PadRight(20) + "Name".PadRight(20) + "Price".PadRight(20), ConsoleColor.Green);

        foreach (var product in sortedList) 
        {
            if (product.name == searchItem)
            {
                ColoredString(product.category.PadRight(20) + product.name.PadRight(20) + product.price.ToString().PadRight(20), ConsoleColor.Magenta);
            }
            else
            {
                Console.WriteLine(product.category.PadRight(20) + product.name.PadRight(20) + product.price.ToString().PadRight(20));
            }
        }


        //Calculate total price
        var totalPrice = productList.Sum(product => product.price);

        Console.WriteLine();
        Console.WriteLine(" ".PadRight(20) + "Total amount: ".PadRight(20) + totalPrice.ToString().PadRight(20));    

        Console.WriteLine(new string('-', 20 * 3));
    }

    public void ColoredString(string text, ConsoleColor consoleColor)
    {
        Console.ForegroundColor = consoleColor;
        Console.WriteLine(text);
        Console.ResetColor(); 
    }

}

public class Product
{
    //Variables
    public string category { get; set; }
    public string name { get; set; }
    public decimal price { get; set; }

    //Initial
    public Product (string category, string name, decimal price)
    {
        this.category = category;
        this.name = name;
        this.price = price;
    }
}




