namespace LogisticalApi.Helpers
{
    public class BranchLookup
    {
        /// <summary>
        /// Retrieves the branch name associated with the given code.
        /// </summary>
        /// <param name="code">The branch code to look up.</param>
        /// <returns>The corresponding branch name if found; otherwise, an empty string.</returns>
        public static string GetBranchName(string? code)
        {
            return BranchPairs.TryGetValue(code ?? string.Empty, out var branchName) ? branchName : string.Empty;
        }

        /// <summary>
        /// All branch code and name registered under IFB.
        /// Exported on 19-May-2025
        /// </summary>
        private static readonly Dictionary<string, string> BranchPairs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["HKA"] = "IFB AIR",
            ["HKC"] = "IFB CHINA HONG KONG",
            ["FAE"] = "IFB FAR EAST HONG KONG",
            ["JHB"] = "IFB JOHOR",
            ["KUL"] = "IFB KUALA LUMPUR",
            ["PEN"] = "IFB PENANG",
            ["BDO"] = "IFB BANDUNG",
            ["JKT"] = "IFB JAKARTA",
            ["MES"] = "IFB MEDAN",
            ["PPJ"] = "IFB PANJANG",
            ["SRG"] = "IFB SEMARANG",
            ["SUB"] = "IFB SURABAYA",
            ["BXP"] = "IFB BIALA PODLASKA",
            ["PEK"] = "IFB BEIJING",
            ["BJS"] = "IFB BEIJING",
            ["BKK"] = "IFB BANGKOK",
            ["BTH"] = "IFB BATAM",
            ["CAN"] = "IFB GUANGZHOU",
            ["CGO"] = "IFB ZHENGZHOU",
            ["CHQ"] = "IFB CHONGQING",
            ["DLC"] = "IFB DALIAN",
            ["GDY"] = "IFB GDYNIA",
            ["GWC"] = "IFB GLIWICE",
            ["HA1"] = "IFB HANOI (HA1)",
            ["HAN"] = "IFB HANOI",
            ["HGH"] = "IFB HANGZHOU",
            ["HKS"] = "IFB HONG KONG",
            ["LCJ"] = "IFB LODZ",
            ["NGB"] = "IFB NINGBO",
            ["NKG"] = "IFB NANJING",
            ["PNH"] = "IFB CAMBODIA",
            ["POZ"] = "IFB POZNAN",
            ["HC1"] = "IFB HO CHI MINH (HC1)",
            ["HCM"] = "IFB HO CHI MINH",
            ["SHA"] = "IFB SHANGHAI",
            ["SHE"] = "IFB SHENYANG",
            ["SIN"] = "IFB SINGAPORE",
            ["SZX"] = "IFB SHENZHEN",
            ["TAO"] = "IFB QINGDAO",
            ["TPE"] = "IFB TAIPEI",
            ["TSN"] = "IFB TIANJIN",
            ["WAW"] = "IFB WARSAW",
            ["WRO"] = "IFB WROCLAW",
            ["WHG"] = "IFB WUHAN",
            ["XIA"] = "IFB XIAN",
            ["XMN"] = "IFB XIAMEN",
            ["ZHU"] = "IFB ZHUHAI",
            ["RGN"] = "IFB MYANMAR",
            ["BOM"] = "IFB MUMBAI",
        };
    }
}
