using System;
using System.IO;

namespace PhoenixGlobalIllumination
{
    // 0.1.1 "Mod Enabled". Its own file, so that it is neither a setting of a category nor part of a Share code.
    // A missing or damaged file means ON.
    internal sealed class MasterSwitch
    {
        readonly string path;
        readonly Action<string> log;
        internal bool On {get;private set;}=true;
        internal bool Failed {get;private set;}
        internal MasterSwitch(string folder,Action<string> log)
        {
            path=Path.Combine(folder,"mod-v1.cfg");this.log=log;
            try{if(File.Exists(path) && new FileInfo(path).Length<=16)On=File.ReadAllText(path).Trim()!="1|0";}
            catch(Exception e){log("mod switch not read "+e.Message);}
        }
        internal void Set(bool on)
        {
            On=on;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string tmp=path+".tmp";File.WriteAllText(tmp,on?"1|1":"1|0");
                if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
                Failed=false;
            }
            catch(Exception e){Failed=true;log("mod switch not saved "+e.Message);}
        }
    }
}
