using System;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Text;
class Tests {
    static void Reject(Action a){
        try{a();}catch(IOException){return;}
        throw new Exception("Expected rejection");
    }
    static void Main(){
        string dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
        try{
            string src=Directory.CreateDirectory(Path.Combine(dir,"demo")).FullName;
            File.WriteAllText(Path.Combine(src,"SKILL.md"),"hello");
            Directory.CreateDirectory(Path.Combine(src,"docs"));
            File.WriteAllText(Path.Combine(src,"docs","file.txt"),"test");
            string zip=Path.Combine(dir,"test.zip");
            Library.Backup(src,zip);
            Reject(()=>Library.Backup(src,zip));
            using(var archive=ZipFile.OpenRead(zip)){
                var data=Library.Inspect(archive,Library.Skills(archive).Single());
                Library.Install(dir,"copy",data);
                if(File.ReadAllText(Path.Combine(dir,"copy","docs","file.txt"))!="test")throw new Exception();
                Reject(()=>Library.Install(dir,"demo",data));
                Reject(()=>Library.Install(dir,"CON",data));
                Reject(()=>Library.Install(dir,"../x",data));
            }
            using(var z=ZipFile.Open(zip,ZipArchiveMode.Update))z.CreateEntry("demo/../outside.txt");
            using(var z=ZipFile.OpenRead(zip)) Reject(()=>Library.Inspect(z,"demo/"));
            Console.WriteLine("PASS backup, nested restore, existing ZIP, conflict, reserved name, traversal, malicious ZIP");
        }finally{Directory.Delete(dir,true);}
    }
}
