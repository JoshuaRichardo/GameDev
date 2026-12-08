using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu Tools > Bangun Lone Tiger (Windows): hasilnya Rilis/LoneTiger-Windows.zip
public static class BangunLoneTiger
{
    [MenuItem("Tools/Bangun Lone Tiger (Windows)")]
    static void Bangun()
    {
        PlayerSettings.productName = "Lone Tiger";
        PlayerSettings.companyName = "JoshuaRichardo";

        const string folder = "Builds/LoneTiger";
        if (Directory.Exists(folder)) Directory.Delete(folder, true);

        var opsi = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = folder + "/LoneTiger.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };

        BuildReport laporan = BuildPipeline.BuildPlayer(opsi);
        if (laporan.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build Lone Tiger gagal: " + laporan.summary.result);
            return;
        }

        // Folder simbol debug tidak perlu ikut dibagikan
        foreach (var sisa in Directory.GetDirectories(folder))
            if (sisa.Contains("DoNotShip") || sisa.Contains("BackUpThisFolder"))
                Directory.Delete(sisa, true);

        Directory.CreateDirectory("Rilis");
        const string zip = "Rilis/LoneTiger-Windows.zip";
        File.Delete(zip);
        ZipFile.CreateFromDirectory(folder, zip, System.IO.Compression.CompressionLevel.Optimal, false);
        Debug.Log($"Lone Tiger siap: {zip} ({new FileInfo(zip).Length / 1048576f:0.0} MB)");
    }
}
