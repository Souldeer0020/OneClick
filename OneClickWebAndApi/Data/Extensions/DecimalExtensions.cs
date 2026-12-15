namespace Extension
{
    public static partial class DecimalExtensions
    {
        public static decimal removeZeros(this decimal num)
        {
            try
            {
                decimal newNum = decimal.Parse(num.ToString("G29"));
                return newNum;
            }
            catch
            {
                return 0;
            }
        }

        public static string removeZerosToStr(this decimal num)
        {
            try
            {
                return num.ToString("G29");
            }
            catch
            {
                return "0";
            }
        }
    }
}
