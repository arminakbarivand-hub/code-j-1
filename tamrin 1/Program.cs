//armin akbarivand
//zog ya fard bodan

Console.WriteLine("yek adad vared konid");
string input = Console.ReadLine();
int n = int.Parse(input);
int x = n % 2;
if (x == 0)
{
    Console.WriteLine("adad zog ast");
}
else
{
    Console.WriteLine("adad fard ast");
}