
public class GeoCodeRoot
{
    public GeoCode[] GeoCodes { get; set; }
}

public class GeoCode
{
    public int place_id { get; set; }
    public string licence { get; set; }
    public string powered_by { get; set; }
    public string osm_type { get; set; }
    public long osm_id { get; set; }
    public string[] boundingbox { get; set; }
    public string lat { get; set; }
    public string lon { get; set; }
    public string display_name { get; set; }
    public string _class { get; set; }
    public string type { get; set; }
    public float importance { get; set; }
}
