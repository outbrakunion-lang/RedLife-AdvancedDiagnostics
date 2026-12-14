using System.Text.Json;

namespace RedLife.Shared;

internal static class LocalReport
{
    internal const int MaxBytes=8*1024*1024;
    internal static string WriteJson(string directory,string prefix,object report)
    {
        if(string.IsNullOrWhiteSpace(prefix)||prefix.Length>40||prefix.Any(c=>!((c>='a'&&c<='z')||(c>='A'&&c<='Z')||(c>='0'&&c<='9')||c=='-'||c=='_')))
            throw new ArgumentException("Invalid report prefix",nameof(prefix));
        ArgumentNullException.ThrowIfNull(report);
        var data=JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions{WriteIndented=true});
        if(data.Length>MaxBytes)throw new IOException("Report exceeds 8 MiB limit");
        Directory.CreateDirectory(directory);
        var path=Path.Combine(directory,prefix+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff",System.Globalization.CultureInfo.InvariantCulture)+"-"+Guid.NewGuid().ToString("N")+".json");
        var temp=path+".tmp";
        try
        {
            using(var file=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){file.Write(data);file.Flush(true);}
            File.Move(temp,path);
            return path;
        }
        finally{if(File.Exists(temp))try{File.Delete(temp);}catch{}}
    }
}
