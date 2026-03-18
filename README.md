# WeeklyProject02_ProductList Level 3 and 4

## Summary

**goal:** A console app that display a product list.

**Requirement:**
  1. It starts by asking the user for: 
    1. Category 
    2. Product Name 
    3. Price
  2. Your application needs at least 2 classes. 
  3.	Use these classes when you add items to a list. 
  4.	You should be able to add items to the list(s) until you write "q" (for quit). 
  5.	Summarize price when presenting list. 
  6.	The list should be sorted from low price to high and a sum at the bottom. 
  7.	Make it possible to add more products after presenting the list. 
  8.	Add Error handling to your console app. 
  9.	Refactor your code using "Linq" if possible.
  10.	Add a Search function making it possible to search for products in presented list 
  11. Highlight the searched item in presented list.

**UI:**
See *Example Output.pdf*

## System Design
**Class Diagram:**

![Class Diagram](ClassDiagram.png)

AddItem() = Function to add an item to the list and return false when the user enters "q".

Display() = Function to sort the list, print the product list, and then calculate and print the total price. Includes error handling for user price input. Both the sorting and calculating parts use LINQ. If it receives a string argument, it prints the product(s) with the same name as the argument in color.

ColoredString() = Function to print text in the console with color.

**Flow Chart:**

![Flow Chart](FlowChart.png)

**Test**

1. Sorted from low price to high and a sum at the bottom. (Done)
2. Error handling of the price. (Done)
3. Search for products in the list and highlight it.  (Done)
4. Possible to add more products after presenting the list. (Done)

![Screen Shot](TestScreenShot.png)

![Screen Shot](TestScreenShot2.png)
