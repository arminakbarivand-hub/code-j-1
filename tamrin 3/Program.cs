//Arminakbarivand
//hads ghavi goldbakh
string input;
int n;
do
{
    Console.WriteLine("yek adad vared konid");
adad_dige:
    input = Console.ReadLine();
    n = Convert.ToInt32(input);

    if (n >= 4 && n % 2 == 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("yek adad digar vared konid:");
        Console.WriteLine("(ke zog bodeh va bozorgtar az 4 bashad)");
        goto adad_dige;
    }

} while (true);
int k = 2;
int x = n - 2;
startloop:
int a = x - 1;
int b = k - 1;
do
{
    int y = x % a;
    if (y == 0)
    {
        x = x - 1;
        k = k + 1;

    }
    else
    {
        a = a - 1;
    }
} while (a > 1);
do
{
    int d = k % b;
    if (d == 0)
    {
        x = x - 1;
        k = k + 1;
        goto startloop;
    }
    else
    {
        b = b - 1;
    }
} while (b > 1);
if (b == 1)
{
    Console.WriteLine($"{k}, {x}");
}