namespace Array;

public interface IArray
{
    public void Access(int index);

    // FOR TESTING
    public byte GetProbe(int index);
    public byte GetSecret(int index);
}
