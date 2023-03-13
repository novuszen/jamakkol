namespace Jamakkol.Extensions
{
    public static class ZoidacExtensions
    {
        public static int CircularCount(int a, int b)
        {
//            To calculate the count between two numbers, taking into account circular referencing, you can use the following logic:

//If a is greater than b, add 12 to b to represent a full circle and calculate the count as (12 - a) +b + 1.

//If a is less than or equal to b, simply calculate the count as (b - a) +1.
            if (a > b)
            {
                return (12 - a) + b + 1;
            }
            else
            {
                return (b - a) + 1;
            }
        }
    }
}
