// Unit 2 - Evaluación de condiciones con expresiones booleanas

// Comando para comentar todas las líneas seleccionadas: Ctrl K + Ctrl C


// | Operator   | Meaning           | Example   | Resultado
// | ==         | Igual a           | 5 == 5	| true
// | !=         | No es igual a     | 5 != 3    | true
// | >          | Mayor que	        | 10 > 3    | true
// | <          | Menor que         | 3 < 10    | true
// | >=         | Mayor o igual que | 5 >= 5    | true
// | <=         | Menor o igual que | 4 <= 3    | false

// Sintaxis de la instrucción If

// int total = 17;

// if (total >= 15)
//{
//    Console.WriteLine("You win!");
//}

// Build dice game code base. With the dice.Next(1, 21) it makes the "dice" to have the second number minus one faces
// so in the case of 21, the dice is simulated to have 20 faces.

// Roll the dice
Random dice = new Random();

int roll1 = dice.Next(1, 21);
int roll2 = dice.Next(1, 21);
int roll3 = dice.Next(1, 21);
int total = roll1 + roll2 + roll3;

 // Display the roll and total
Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

 // Award a bonus for doubles or triples
if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
     if ((roll1 == roll2) && (roll2 == roll3))
     {
          Console.WriteLine("You rolled triples! +6 bonus to total!");
          total += 6;
          Console.WriteLine($"Your new total is {total}!");
     }
     else
     {
          Console.WriteLine("You rolled doubles! +2 bonus to total!");
          total +=2;
          Console.WriteLine($"Your new total is {total}!");
     }
}

 // Display the final result
if (total >= 16)
{
     Console.WriteLine("You win a new car!");
}
else if (total >=10)
{
     Console.WriteLine("You win a new laptop!");
}
else if (total == 7)
{
     Console.WriteLine("You win a trip for two!");
}
else
{
     Console.WriteLine("You win a kitten"!);
}
