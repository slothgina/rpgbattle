using System.Net;

int HeroHealth = 10;
int EnemyHealth = 10;

Random dice = new Random();

do
{
  int roll = dice.Next(1, 11);
  EnemyHealth -= roll;
  Console.WriteLine($"You rolled a {roll} EnemyHealth is now {EnemyHealth}");


if (EnemyHealth > 0) 
{
  Console.WriteLine("The enemy is still standing!");
  roll = dice.Next(1, 11);
  HeroHealth -= roll;
  Console.WriteLine($"You rolled a {roll} HeroHealth is now {HeroHealth}");
}
else if (HeroHealth > 0)
{
  Console.WriteLine($"The enemy has been defeated!");
}
}
while (HeroHealth > 0 && EnemyHealth > 0);
Console.WriteLine(HeroHealth > EnemyHealth ? "Hero wins!" : "Enemy wins!");


