// coding challenge project

//variables delared. double so it does not have to be a whole number
double milesDriven;
double gallonsUsed;

//asks user for miles input
Console.WriteLine("How many miles have you driven?: ");
milesDriven = double.Parse(Console.ReadLine()); //user input
Console.WriteLine($"You have driven {milesDriven} miles!"); //displaying data back to user. 

//asks user for gallons input
Console.WriteLine("How many gallons of gas have you used?: ");
gallonsUsed = double.Parse(Console.ReadLine());
Console.WriteLine($"You have used {gallonsUsed} gallons!");


double mpg = milesDriven / gallonsUsed; // miles per gallon calculation

//printing results
Console.WriteLine($"Your vehicle has an efficiency of {mpg} miles per gallon!");