
public class GocharaModel
{
    public Location location { get; set; }
    public Time time { get; set; }
    public Ayanamsasettings ayanamsaSettings { get; set; }
}

public class Location
{
    public string locationName { get; set; }
    public string latitude { get; set; }
    public string longitude { get; set; }
}

public class Time
{
    public int year { get; set; }
    public int month { get; set; }
    public int day { get; set; }
    public int hour { get; set; }
    public int minutes { get; set; }
    public int seconds { get; set; }
}

public class Ayanamsasettings
{
    public string ayanamsaType { get; set; }
    public Ayanamsa ayanamsa { get; set; }
}

