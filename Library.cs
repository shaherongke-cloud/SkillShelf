using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Net;

class Library {
    public static void Check(string part) {
        if (String.IsNullOrWhiteSpace(part) || part.EndsWith(".") || part.EndsWith(" ") ||
            part.IndexOfAny(Path.GetInvalidFileNameChars())>=0 ||
            Regex.IsMatch(part,@"^(con|prn|aux|nul|com\d|lpt\d)(\.|$)",RegexOptions.IgnoreCase))
            throw new IOException("Invalid path / 路径无效: "+part);
    }
    public static void Plain(string path) {
        if ((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
            throw new IOException("Link skipped / 不支持链接: "+path);
    }
    public static void Root(string path) {
        for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)
            if(d.Exists) Plain(d.FullName);
    }
    public static IEnumerable<string> Files(string dir) {
        Plain(dir);
        foreach(var p in Directory.EnumerateFileSystemEntries(dir)) {
            Plain(p);
            if(Directory.Exists(p)) {
                if(Path.GetFileName(p)==".git") continue;
                foreach(var child in Files(p)) yield return child;
            } else yield return p;
        }
    }
    public static void Backup(string src,string output) {
        Root(src);
        if(Path.GetFullPath(output).StartsWith(Path.GetFullPath(src)+"\\",StringComparison.OrdinalIgnoreCase))
            throw new IOException("Save outside skill folder / 请选择技能目录以外的位置");
        var files=Files(src).ToList();
        using(var z=ZipFile.Open(output,ZipArchiveMode.Create))
            foreach(var p in files) z.CreateEntryFromFile(p,p.Substring(Directory.GetParent(src).FullName.TrimEnd('\\').Length+1).Replace('\\','/'));
    }
    public static byte[] Download(string url) {
        var m=Regex.Match(url.Trim(),@"^https://github\.com/([\w.-]+)/([\w.-]+?)(?:\.git)?/?$");
        if(!m.Success) throw new IOException("https://github.com/owner/repo");
        Check(m.Groups[1].Value); Check(m.Groups[2].Value);
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        var req=(HttpWebRequest)WebRequest.Create("https://codeload.github.com/"+m.Groups[1].Value+"/"+m.Groups[2].Value+"/zip/HEAD");
        req.AllowAutoRedirect=false; req.Timeout=20000; req.ReadWriteTimeout=20000;
        using(var response=req.GetResponse())
        using(var stream=response.GetResponseStream()) return Read(stream,32*1024*1024);
    }
    static byte[] Read(Stream input,int max) {
        var data=new MemoryStream(); var buf=new byte[8192]; int n;
        while((n=input.Read(buf,0,buf.Length))>0) {
            if(data.Length+n>max) throw new IOException("Size limit / 超出大小限制");
            data.Write(buf,0,n);
        }
        return data.ToArray();
    }
    public static List<string> Skills(ZipArchive z) {
        if(z.Entries.Count>10000) throw new IOException("Too many entries / 文件过多");
        return z.Entries.Where(e=>e.Name=="SKILL.md").Select(e=>e.FullName.Substring(0,e.FullName.Length-8)).ToList();
    }
    public static Dictionary<string,byte[]> Inspect(ZipArchive z,string prefix) {
        var result=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        int budget=32*1024*1024;
        foreach(var e in z.Entries.Where(x=>x.FullName.StartsWith(prefix,StringComparison.Ordinal)&&x.Name!="")) {
            string relative=e.FullName.Substring(prefix.Length);
            foreach(var part in relative.Split('/')) Check(part);
            if(result.Count>=1000 || e.Length>budget) throw new IOException("Skill too large / 技能过大");
            using(var s=e.Open()) result.Add(relative,Read(s,budget));
            budget-=result[relative].Length;
        }
        if(!result.ContainsKey("SKILL.md") || result["SKILL.md"].Length>524288) throw new IOException("Invalid SKILL.md");
        return result;
    }
    public static List<string> Describe(Dictionary<string,byte[]> data,string folder) {
        var lines=new List<string>();
        foreach(var item in data){
            string status="";
            if(folder!=null){
                var local=Path.Combine(folder,item.Key);
                Root(Path.GetDirectoryName(local));
                if(!File.Exists(local))status="+ ";
                else {
                    Plain(local);
                    status=new FileInfo(local).Length==item.Value.Length &&
                        File.ReadAllBytes(local).SequenceEqual(item.Value)?"= ":"~ ";
                }
            }
            lines.Add(status+item.Key+"   ("+item.Value.Length+" B)");
        }
        if(folder!=null)foreach(var f in Files(folder)){
            var rel=f.Substring(folder.Length+1).Replace('\\','/');
            if(!data.ContainsKey(rel))lines.Add("- "+rel);
        }
        return lines;
    }
    public static void Install(string root,string name,Dictionary<string,byte[]> files) {
        Check(name);
        if(!Regex.IsMatch(name,@"^[a-zA-Z0-9_][a-zA-Z0-9_.-]{0,99}$")) throw new IOException("Use letters, numbers, _ or - / 请使用英文名称");
        Root(root);
        Directory.CreateDirectory(root);
        var target=Path.Combine(root,name);
        if(Directory.Exists(target)||File.Exists(target)) throw new IOException("Already exists / 同名目录已存在");
        var tmp=Path.Combine(root,".pending-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp);
        try {
            foreach(var item in files) {
                foreach(var part in item.Key.Split('/')) Check(part);
                string p=Path.Combine(tmp,item.Key);
                Directory.CreateDirectory(Path.GetDirectoryName(p));
                using(var f=File.Open(p,FileMode.CreateNew)) f.Write(item.Value,0,item.Value.Length);
            }
            Directory.Move(tmp,target);
        } finally { if(Directory.Exists(tmp)) Directory.Delete(tmp,true); }
    }
}
