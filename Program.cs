using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;

class Shelf:Form {
    bool en,busy;
    string T(string zh,string eng){return en?eng:zh;}
    Color ink=Color.FromArgb(22,40,52),green=Color.FromArgb(0,113,94);
    ComboBox roots;
    ListBox list;
    TextBox search,body;
    Label heading,info;
    Button compareZip,compareRemote,backupButton;
    string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    string[] paths;
    string Root { get{return paths[roots.SelectedIndex];} }
    string Selected {get{return list.SelectedItem==null?null:Path.Combine(Root,list.SelectedItem.ToString());}}
    static void Place(Control host,Control c,int x,int y,int w,int h){
        c.SetBounds(x,y,w,h);host.Controls.Add(c);
    }
    Label Caption(string s,int x,int y,int w,int size,bool bold){
        var l=new Label{Text=s,Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular),AutoEllipsis=true};
        Place(this,l,x,y,w,36);return l;
    }
    Button Btn(Control host,string title,int x,int y,int w,Action click,bool primary=false){
        var b=new Button{Text=title,FlatStyle=FlatStyle.Flat,BackColor=primary?green:Color.White,ForeColor=primary?Color.White:ink,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderColor=primary?green:Color.FromArgb(213,224,223);
        b.Click+=(s,e)=>{try{if(!busy)click();}catch(Exception ex){Alert(ex.Message);}};
        Place(host,b,x,y,w,36);return b;
    }
    void Alert(string msg){MessageBox.Show(this,msg,"SkillShelf");}
    public Shelf(bool demo){
        Text="SkillShelf   /   0.2.0";Font=new Font("Microsoft YaHei UI",10);
        BackColor=Color.FromArgb(241,246,245);ForeColor=ink;StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;ClientSize=new Size(960,626);
        paths=demo?new[]{Path.Combine(Application.StartupPath,"examples")}:
            new[]{Path.Combine(Environment.GetEnvironmentVariable("CODEX_HOME")??Path.Combine(home,".codex"),"skills"),Path.Combine(home,".agents","skills"),Path.Combine(home,".claude","skills")};
        LayoutShelf(0);
    }
    void LayoutShelf(int index){
        SuspendLayout();
        while(Controls.Count>0)Controls[0].Dispose();
        Caption("SkillShelf",24,17,190,20,true).ForeColor=green;
        Caption(paths.Length==1?T("示例技能库","Demo library"):T("本地技能管理","Local skills"),26,56,200,10,false);
        Btn(this,T("刷新","Refresh"),310,28,92,()=>RefreshList());
        backupButton=Btn(this,T("备份 ZIP","Backup ZIP"),412,28,120,Backup);
        Btn(this,T("从 ZIP 安装","Import ZIP"),542,28,124,()=>Import(false));
        Btn(this,T("从 GitHub 安装","From GitHub"),676,28,158,()=>Import(true),true);
        Btn(this,en?"中文":"EN",844,28,90,()=>{var chosen=list.SelectedItem;var filter=search.Text;en=!en;LayoutShelf(roots.SelectedIndex);search.Text=filter;if(chosen!=null)list.SelectedItem=chosen;});
        roots=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        roots.Items.AddRange(paths.Length==1?new[]{"Demo"}:new[]{"Codex","Agents  /  Shared","Claude Code"});
        roots.SelectedIndex=index;Place(this,roots,26,107,244,32);
        if(paths.Length==1){roots.Visible=false;Caption(T("示例目录  /  examples","Demo  /  examples"),24,107,244,10,true).ForeColor=green;}
        search=new TextBox();Place(this,search,26,177,244,30);
        Caption(T("按目录名搜索","Search by folder"),24,148,245,9,false);
        list=new ListBox{BorderStyle=BorderStyle.None,IntegralHeight=false,ItemHeight=32,DrawMode=DrawMode.OwnerDrawFixed};
        list.DrawItem+=(s,e)=>{if(e.Index<0)return;bool active=(e.State&DrawItemState.Selected)!=0;
            e.Graphics.FillRectangle(active?Brushes.PaleTurquoise:Brushes.White,e.Bounds);
            TextRenderer.DrawText(e.Graphics,"  "+list.Items[e.Index],Font,e.Bounds,active?green:ink,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);};
        Place(this,list,26,216,244,350);
        heading=Caption("",296,101,314,15,true);
        compareZip=Btn(this,T("比较 ZIP","Compare ZIP"),614,100,132,()=>Import(false,true));
        compareRemote=Btn(this,T("比较 GitHub","Compare GitHub"),756,100,178,()=>Import(true,true));
        body=new TextBox{Multiline=true,ScrollBars=ScrollBars.Vertical,ReadOnly=true,BackColor=Color.White,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Consolas",11)};
        Place(this,body,300,149,634,417);
        info=Caption("",24,582,910,9,false);
        roots.SelectedIndexChanged+=(s,e)=>{search.Clear();RefreshList();};
        search.TextChanged+=(s,e)=>RefreshList();
        list.SelectedIndexChanged+=(s,e)=>ShowSkill();
        RefreshList();ResumeLayout();
    }
    void RefreshList(){
        list.Items.Clear();
        try{
            Library.Root(Root);
            if(Directory.Exists(Root))foreach(var d in Directory.GetDirectories(Root).OrderBy(x=>x)){
                string n=Path.GetFileName(d);
                if(n.StartsWith(".")||n.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)<0)continue;
                try{Library.Plain(d);var f=Path.Combine(d,"SKILL.md");if(File.Exists(f)){Library.Plain(f);list.Items.Add(n);}}catch(IOException){}
            }
            info.Text=list.Items.Count+T(" 个技能     "," skills     ")+(paths.Length==1?"examples":Root);
            if(list.Items.Count>0)list.SelectedIndex=0;else ShowSkill();
        }catch(Exception e){ShowSkill();info.Text=e.Message;}
    }
    void ShowSkill(){
        compareRemote.Enabled=compareZip.Enabled=backupButton.Enabled=Selected!=null;
        heading.Text=Selected==null?T("未找到技能","No skills found"):list.SelectedItem.ToString();
        body.Text=T("选择其他目录、清空搜索，或导入含 SKILL.md 的 ZIP。","Switch folders, clear search, or import a ZIP containing SKILL.md.");
        if(Selected!=null)try{
            var f=Path.Combine(Selected,"SKILL.md");Library.Plain(f);
            body.Text=new FileInfo(f).Length>524288?"SKILL.md > 512 KB":String.Join("\r\n",File.ReadAllLines(f));
        }catch(Exception e){body.Text=e.Message;}
    }
    void Backup(){
        if(Selected==null)return;
        using(var d=new SaveFileDialog{Filter="ZIP|*.zip",FileName=list.SelectedItem+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".zip"})
            if(d.ShowDialog()==DialogResult.OK){Library.Backup(Selected,d.FileName);Alert(T("备份完成","Backup saved"));}
    }
    Form Dialog(string title,int h){
        return new Form{Text=title,Font=Font,ForeColor=ink,BackColor=BackColor,ClientSize=new Size(680,h),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false};
    }
    async void Import(bool remote,bool compare=false){
        if(compare&&Selected==null)return;
        try{
            Stream stream;
            if(remote){
                using(var prompt=Dialog("GitHub  /  https://github.com/owner/repo",106)){
                    var url=new TextBox();Place(prompt,url,16,15,646,30);
                    prompt.AcceptButton=Btn(prompt,T("读取默认分支","Read default branch"),446,54,216,()=>prompt.DialogResult=DialogResult.OK,true);
                    if(prompt.ShowDialog(this)!=DialogResult.OK)return;
                    var address=url.Text;busy=true;Enabled=false;UseWaitCursor=true;
                    try{stream=new MemoryStream(await Task.Run(()=>Library.Download(address)));}
                    finally{busy=false;Enabled=true;UseWaitCursor=false;}
                }
            }else using(var pick=new OpenFileDialog{Filter="ZIP|*.zip"}){
                if(pick.ShowDialog()!=DialogResult.OK)return;
                if(new FileInfo(pick.FileName).Length>33554432)throw new IOException("ZIP > 32 MB");
                stream=File.OpenRead(pick.FileName);
            }
            using(stream)using(var zip=new ZipArchive(stream,ZipArchiveMode.Read))
            using(var dialog=Dialog(compare?T("比较文件","Compare files"):T("核对来源和文件后再安装","Review source and files before installing"),540)){
                var skills=Library.Skills(zip);
                if(skills.Count==0){Alert(T("未找到 SKILL.md","Missing SKILL.md"));return;}
                var choices=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
                choices.Items.AddRange(skills.Select(x=>x+"SKILL.md").ToArray());Place(dialog,choices,18,16,644,30);
                var name=new TextBox{ReadOnly=compare};Place(dialog,name,18,62,644,30);
                var preview=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.White};Place(dialog,preview,18,105,644,360);
                Dictionary<string,byte[]> data=null;
                var ok=Btn(dialog,compare?T("关闭","Close"):T("确认安装","Install"),504,484,158,()=>{
                    if(!compare)Library.Install(Root,name.Text.Trim(),data);
                    dialog.DialogResult=DialogResult.OK;
                },true);
                Place(dialog,new Label{Text=compare?Selected:Root,AutoEllipsis=true},18,490,470,38);
                choices.SelectedIndexChanged+=(s,e)=>{
                    try{
                        var key=skills[choices.SelectedIndex];data=Library.Inspect(zip,key);
                        name.Text=compare?list.SelectedItem.ToString():Path.GetFileName(key.TrimEnd('/'));
                        if(!compare&&key=="")name.Text="imported-skill";
                        var lines=Library.Describe(data,compare?Selected:null);
                        preview.Text=(compare?T("+ 仅压缩包   ~ 内容不同   = 相同   - 仅本地","+ archive   ~ changed   = same   - local"):T("仅安装可信技能。可在上方修改目录名。","Only install trusted skills. Edit folder name above."))+"\r\n\r\n"+String.Join("\r\n",lines)+"\r\n\r\n"+Encoding.UTF8.GetString(data["SKILL.md"]).Replace("\r","").Replace("\n","\r\n");
                        ok.Enabled=true;
                    }catch(Exception ex){preview.Text=ex.Message;ok.Enabled=false;}
                };
                choices.SelectedIndex=0;
                if(dialog.ShowDialog(this)==DialogResult.OK&&!compare){search.Clear();RefreshList();list.SelectedItem=name.Text.Trim();}
            }
        }catch(Exception e){Alert(e.Message);}
    }
    [STAThread] static void Main(string[] args){
        Application.EnableVisualStyles();
        var app=new Shelf(args.Contains("--demo"));
        if(args.Contains("--verify-demo")){
            app.Show();app.search.Text="release";
            if(app.list.Items.Count!=1 || !app.body.Text.Contains("Release notes"))Environment.Exit(1);
            app.search.Text="no-match";if(app.compareZip.Enabled)Environment.Exit(2);
            app.search.Clear();if(!app.compareZip.Enabled)Environment.Exit(3);
            app.Close();return;
        }
        if(args.Contains("--capture")){
            app.Show();app.search.Focus();Application.DoEvents();
            using(var bmp=new Bitmap(app.Width,app.Height)){app.DrawToBitmap(bmp,new Rectangle(0,0,app.Width,app.Height));bmp.Save("docs/preview.png",System.Drawing.Imaging.ImageFormat.Png);}
            app.Close();return;
        }
        Application.Run(app);
    }
}

