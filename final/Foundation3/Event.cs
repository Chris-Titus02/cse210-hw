public class Event
{
    private string _type;
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public Event(string type, string title, string description, string date, string time, Address address)
    {
        _type = type;
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetStandardDetails()
    {
        return $"{_title}\n{_description}\nDate: {_date}\nTime: {_time}\nAddress: {_address.GetFullAddress()}";
    }

    // Each event type adds its own details
    public virtual string GetFullDetails()
    {
        return $"Type: {_type}\n{GetStandardDetails()}";
    }

    public string GetShortDescription()
    {
        return $"{_type}: {_title} - {_date}";
    }
}
