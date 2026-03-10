using Newtonsoft.Json;
record SalesData(double Total);
record SalesTotal(double OverallTotal);
class Program
{
    public static string currentDirectory = Directory.GetCurrentDirectory();
    public static string nl = Environment.NewLine;
    public static string salesTotalsDir = Path.Combine(currentDirectory, "salestotalDir");
    public static string storeDirName = "stores";
    public static string storesDir = Path.Combine(currentDirectory, storeDirName);
    public static void Main()
    {
        Directory.CreateDirectory(salesTotalsDir);
        var salesFiles = FindFiles(storesDir);
        File.AppendAllText(
            Path.Combine(salesTotalsDir, "totals.txt"),
            $"{CalculateSalesTotal(salesFiles)}{nl}"
        );
        MakeSalesSummary(salesFiles);
        MakeTotalsSummary(salesFiles);
        MakeSummary(salesFiles);
    }
    static IEnumerable<string> FindFiles(string folderName) => Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories).Where(file => Path.GetExtension(file) == ".json");
    static double CalculateSalesTotal(IEnumerable<string> files) => files.Aggregate(0.0, (total, file) => total + JsonConvert.DeserializeObject<SalesData?>(File.ReadAllText(file))?.Total ?? 0);
    static void MakeTotalsSummary(IEnumerable<string> files) => MakeSummary(files.Where(file => Path.GetFileNameWithoutExtension(file) == "salestotals"), "totals-summary.txt");
    static void MakeSalesSummary(IEnumerable<string> files) => MakeSummary(files.Where(file => Path.GetFileNameWithoutExtension(file) == "sales"), "sales-summary.txt");
    static void MakeSummary(IEnumerable<string> files) => MakeSummary(files, "summary.txt");
    static void MakeSummary(IEnumerable<string> files, string outFileName)
    {
        double runningTotal = 0;
        var lines = "";
        foreach (var file in files)
        {
            var folder = Directory.GetParent(file)!.Name;
            var fileName = Path.GetFileNameWithoutExtension(file);
            double total = fileName switch
            {
                "salestotals" => JsonConvert.DeserializeObject<SalesTotal?>(File.ReadAllText(file))?.OverallTotal ?? 0,
                "sales" => JsonConvert.DeserializeObject<SalesData?>(File.ReadAllText(file))?.Total ?? 0,
                _ => 0
            };
            lines += $"  {Path.Combine(folder == storeDirName ? [folder, fileName] : [storeDirName, folder, fileName])}: {total:C}{nl}";
            runningTotal += total;
        }
        File.WriteAllText(
            Path.Combine(salesTotalsDir, outFileName),
            $"Sales Summary{nl}----------------------------{nl} Total Sales: {runningTotal:C}{nl}{nl} Details:{nl}{lines}"
        );
    }
}
