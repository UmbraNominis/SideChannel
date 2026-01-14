namespace Array;

public class VulnerableArray : IArray
{
    // FOR TESTING ONLY
    public int NumberOfSecrets = 6;

    public byte GetProbe(int index)
    {
        return probe[index];
    }

    public byte GetSecret(int index)
    {
        return secret[index];
    }

    private byte[] probe = new byte[256 * 4096];
    private byte[] secret = new byte[] { 42, 7, 19, 88, 123, 200 };
    private int secretLength;

    public VulnerableArray()
    {
        NumberOfSecrets = secret.Length;
        secretLength = secret.Length;

        for (int i = 0; i < probe.Length; i++)
            probe[i] = 1;
    }

    public void Access(int index)
    {
        if (index < secretLength)
        {
            int value = secret[index];
            int offset = value * 4096;
            probe[offset] += 1;
        }
    }
}