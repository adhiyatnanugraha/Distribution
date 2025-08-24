namespace LogisticalApi.Models
{
  public record MasterData
  {
    public int Id {get; set;}
    public string Type { get; set; }
    public Dropdown[] Data { get; set; }
  }
}
