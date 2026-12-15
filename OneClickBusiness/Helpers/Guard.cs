using System;

namespace OneClickBusiness.Helpers
{
    public static class Guard
    {
        public static void NotNullOrEmpty(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{name} is required.");
        }
    }
}
