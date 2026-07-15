Console.Write("Enter the bill total: ");
decimal billTotal = Convert.ToDecimal(Console.ReadLine());

Console.Write("Enter the tip percentage: ");
decimal tipPercentage = Convert.ToDecimal(Console.ReadLine());

decimal tipRate = tipPercentage / 100;
decimal tipAmount = billTotal * tipRate;
decimal grandTotal = billTotal + tipAmount;

Console.WriteLine();
Console.WriteLine($"Bill Total: {billTotal:C}");
Console.WriteLine($"Tip Percentage: {tipRate:P0}");
Console.WriteLine($"Tip Amount: {tipAmount:C}");
Console.WriteLine($"Grand Total: {grandTotal:C}");