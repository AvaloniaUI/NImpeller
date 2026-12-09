namespace Avalonia.NImpeller;

public partial record struct ImpellerISize
{
    public ImpellerISize()
    {
        
    }

    public ImpellerISize(int width, int height)
    {
        Width = width;
        Height = height;
    }
}