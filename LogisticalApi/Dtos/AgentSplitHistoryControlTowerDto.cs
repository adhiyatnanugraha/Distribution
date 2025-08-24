
public class AgentSplitHistoryControlTowerDto
{
    public List<SplitItem> Items { get; set; }
}

public record SplitItem(int Count, string Category);

