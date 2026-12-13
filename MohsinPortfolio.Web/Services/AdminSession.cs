namespace MohsinPortfolio.Web.Services;

public sealed class AdminSession
{
    public bool IsAuthenticated { get; private set; }

    public void SignIn() => IsAuthenticated = true;

    public void SignOut() => IsAuthenticated = false;
}
