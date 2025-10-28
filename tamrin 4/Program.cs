//Armin akbarivand
//daryaft adad fard gheire aval , yaftan do adad aval ke majmoe yeki ba do barabar digari barabar adad daryafti bashad.

string input;
int n;

Console.WriteLine("yek adad vared konid");
adad_digar:
input = Console.ReadLine();
n = Convert.ToInt32(input);
if (n % 2 == 1)
{
    int K = n - 1;
    do
    {
        int z = n % K;
        if (z == 0)
        {
            break;
        }
        else
        {
            K = K - 1;
        }
    } while (K > 1);
    if (K == 1) ;
    Console.WriteLine("yek adad digar vared konid");
    Console.WriteLine("(ke fard bodeh va aval nabashad)");
    return;
}
else
{
    Console.WriteLine("yek adad digar vared konid");
    Console.WriteLine("(ke fard bodeh va aval nabashad)");
    goto adad_digar;
}
int a = 2;
startloop:
int b = n - 2 * a;
int t = a - 1;
int r = b - 1;
do
{
    int y = a % t;
    if (y == 0)
    {
        a = a + 1;
    }
    else
    {
        t = t - 1;
    }
} while (t > 1);
do
{
    int x = b % r;
    if (x == 0)
    {
        a = a + 1;
        goto startloop;
    }
    else
    {
        r = r - 1;
    }
} while (r > 1);
if (r == 1)
{
    Console.WriteLine($"{a}, {b}");
}
