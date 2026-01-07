
int Deposit= Convert.ToInt32(Console.ReadLine());;
double Percent=0;
double Result=0;

if (Deposit < 100)
{
    Percent = 0.05;
}
else if (Deposit <= 200 && Deposit>100)
{
    Percent = 0.07;
}
else
{
    Percent = 0.10;
}

Result = Deposit + (Deposit * Percent);

Console.WriteLine(Result);