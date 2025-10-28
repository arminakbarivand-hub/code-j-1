//Armin akbarivand
//tashkhis aval bodan

Console.WriteLine("yek adad vared konid");
string input = Console.ReadLine();
int n = int.Parse(input);
int k = n - 1;
if (n == 1)
{
    Console.WriteLine("na aval na morakab");
}
else
{
    do
    {
        int x = n % k;
        if (x == 0)
        {
            Console.WriteLine("adad morakab");
            break;
        }
        else
        {
            k = k - 1;
        }
    } while (k > 1);

    if (k == 1)
    {
        Console.WriteLine("adad aval");
    }
}
