/*
 * Ask the user for a comma seperated list of first names.
 * Split the string into a string array.
 * Loop through the array and print Hello name for each person.
 */

string data = "John,Jane,Joe,Jack,Jill";
List<string> names = data.Split(',').ToList();
foreach (string name in names)
{
    Console.WriteLine($"Hello {name}");
}
