using System.Data.Entity;
using OneClickData.Models;
using OneClickPOS; // غيرها حسب اسم الكونتكست عندك

public sealed class DbContextSingleton
{
    private static Entities _context;
    private static readonly object _lock = new object();

    public static Entities Instance
    {
        get
        {
            if (_context == null)
            {
                lock (_lock)
                {
                    if (_context == null)
                    {
                        _context = new Entities(Program.CS);
                    }
                }
            }
            return _context;
        }
    }

    public static void Dispose()
    {
        if (_context != null)
        {
            _context.Dispose();
            _context = null;
        }
    }
}
