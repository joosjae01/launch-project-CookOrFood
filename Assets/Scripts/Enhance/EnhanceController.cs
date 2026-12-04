using UnityEngine;

public class EnhanceController
{
    private EnhanceContext _context;

    public EnhanceController(EnhanceContext context)
    {
        _context = context;
    }

    public void AddEnhance(EnhanceBase enhance) => enhance.Apply(_context);
    public void RemoveEnhance(EnhanceBase enhance) => enhance.Remove(_context);
}
