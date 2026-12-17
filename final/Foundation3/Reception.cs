public class Reception : Event
{
    private string _email;

    public Reception(string title, string description, string date, string time, Address address, string email)
        : base("Reception", title, description, date, time, address)
    {
        _email = email;
    }

    public override string GetFullDetails()
    {
        return $"{base.GetFullDetails()}\nRSVP to: {_email}";
    }
}
