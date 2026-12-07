namespace Interfaces
{
    public interface IToken
    {
        Task<bool> IsValidTokenAsync(string token);
    }
}
