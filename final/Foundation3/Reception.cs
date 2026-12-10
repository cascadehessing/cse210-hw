
public class Reception : Event
{
    private string _rsvpEmail;

    public Reception(string title, string description, string date,
                     string time, Address address, string rsvpEmail)
        : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string GetEventType()
    {
        return "Reception";
    }

    public override string GetFullDetails()
    {
        return $"{GetStandardDetails()}\n" +
               $"Event Type: Reception\n" +
               $"RSVP Email: {_rsvpEmail}";
    }
}
