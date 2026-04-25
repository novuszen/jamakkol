namespace JamakkolWeb.Extensions
{
    public static class ZoidacExtensions
    {
        public static int CircularCount(int a, int b)
        {
            if (a > b) return (12 - a) + b + 1;
            return (b - a) + 1;
        }
    }
}
