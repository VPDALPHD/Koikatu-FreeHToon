using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
using System.Collections.Generic;

[BepInPlugin("local.kk.freehtoon","FreeH Toon","1.2.0")]
[BepInProcess("Koikatu.exe"), BepInProcess("KoikatuVR.exe")]
public sealed class FreeHToon : BaseUnityPlugin
{
    ConfigEntry<KeyboardShortcut> shortcut;
    ConfigEntry<bool> active;
    ConfigEntry<float> width,depth,rim,ink;
    Texture2D ramp;
    MaterialPropertyBlock block;
    HFlag scene;
    float next;
    readonly HashSet<Renderer> owned = new HashSet<Renderer>();
    readonly List<Renderer> stale = new List<Renderer>();
    readonly HashSet<Renderer> seen = new HashSet<Renderer>();
    const string Marker="_FreeHToonOwner";
    void Awake(){
        shortcut=Config.Bind("Controls","Panel",new KeyboardShortcut(KeyCode.F7,KeyCode.LeftControl),"Show or hide the settings panel");
        active=Config.Bind("Toon","Enabled",true,"Enable FreeH Toon");
        width=Config.Bind("Toon","LineWidth",0.49f,"Character outline width (0-1)");
        depth=Config.Bind("Toon","ShadowDepth",0.39f,"Shadow density (0-1)");
        rim=Config.Bind("Toon","Rim",0.09f,"Rim light strength (0-1)");
        ink=Config.Bind("Toon","LineDepth",1f,"Outline darkness");
        block=new MaterialPropertyBlock();
        ramp=new Texture2D(256,4,TextureFormat.RGBA32,false,true);
        ramp.name="FreeH Toon Ramp";
        ramp.hideFlags=HideFlags.HideAndDontSave;
        ramp.wrapMode=TextureWrapMode.Clamp;
        ramp.filterMode=FilterMode.Bilinear;
        for(int i=0;i<256;i++){
            float v=Ramp(i/255f);
            for(int y=0;y<4;y++) ramp.SetPixel(i,y,new Color(v,v,v,1));
        }
        ramp.Apply(false,true);
        show=false;
        Config.SaveOnConfigSet=false;
        Logger.LogInfo("Panel ready: "+shortcut.Value);
    }
    static float Step(float x,float edge,float half){
        float t=(x-edge+half)/(2*half);
        return t<=0?0:t>=1?1:t*t*(3-2*t);
    }
    public static float Ramp(float x){
        return .32f*Step(x,.315f,.015f)+.68f*Step(x,.505f,.012f);
    }

    bool show,applied,dirty;
    Rect box=new Rect(32,70,396,356);
    Font font;
    float saveAt;
    Texture originalRamp;
    Color originalShadow,originalLine;
    float originalWidth;
    Component proc;
    System.Reflection.FieldInfo flags;
    System.Type procType;
    float searchAt;
    void Update(){
        if(shortcut.Value.IsDown()){
            show=!show;
            Logger.LogInfo("Panel open = "+show);
            if(!show)Save();
        }
        if(dirty && Time.realtimeSinceStartup>=saveAt)Save();
    }
    void Save(){if(dirty){Config.Save();dirty=false;}}
    void Mark(){dirty=true;saveAt=Time.realtimeSinceStartup+.45f;next=0;}
    void OnGUI(){
        if(!show)return;
        if(!font)font=Font.CreateDynamicFontFromOSFont("Microsoft YaHei",16);
        var skin=GUI.skin;
        var old=skin.font;
        var z=GUI.depth;
        GUI.depth=-10000;
        if(font)skin.font=font;
        box.x=Mathf.Clamp(box.x,0,Mathf.Max(0,Screen.width-box.width));
        box.y=Mathf.Clamp(box.y,0,Mathf.Max(0,Screen.height-box.height));
        try{box=GUI.Window(GetInstanceID(),box,Draw,"人物三渲二    /    FreeH Toon    1.2");}
        finally{skin.font=old;GUI.depth=z;}
        if(box.Contains(Event.current.mousePosition))Input.ResetInputAxes();
    }
    void Draw(int id){
        if(GUI.Button(new Rect(351,3,37,24),"×")){show=false;Save();}
        var msg=!scene?"等待自由 H 场景":!scene.isFreeH?"当前不是自由 H":!active.Value?"已关闭，使用原画面":applied?"已应用人物色阶 · 轮廓光覆盖 "+owned.Count+" 个网格":"正在应用";
        GUI.Label(new Rect(18,33,366,26),msg);
        if(GUI.Button(new Rect(18,65,360,35),active.Value?"三渲二   已开启    ·    点击关闭":"三渲二   已关闭    ·    点击开启")){
            active.Value=!active.Value;Mark();Save();
        }
        Row(116,"描边粗细",width);
        Row(155,"描边深度",ink);
        Row(194,"阴影深度",depth);
        Row(233,"轮廓光",rim);
        if(GUI.Button(new Rect(18,279,170,32),"恢复默认")){
            width.Value=.49f;ink.Value=1;depth.Value=.39f;rim.Value=.09f;Mark();
        }
        if(GUI.Button(new Rect(208,279,170,32),"保存并关闭")){Save();show=false;}
        GUI.Label(new Rect(18,320,360,27),"实时预览 · 自动保存 · "+shortcut.Value);
        GUI.DragWindow(new Rect(0,0,340,29));
    }
    void Row(int y,string label,ConfigEntry<float> setting){
        GUI.Label(new Rect(18,y,100,28),label);
        float v=GUI.HorizontalSlider(new Rect(115,y+7,199,20),setting.Value,0,1);
        if(v!=setting.Value){setting.Value=v;Mark();}
        GUI.Label(new Rect(333,y,55,28),setting.Value.ToString("0.00"));
    }
    void Locate(){
        if(proc && flags!=null){scene=flags.GetValue(proc) as HFlag;return;}
        scene=null;
        if(Time.realtimeSinceStartup<searchAt)return;
        searchAt=Time.realtimeSinceStartup+.6f;
        if(procType==null){
            var asm=typeof(HFlag).Assembly;
            procType=asm.GetType("VRHScene")??asm.GetType("HSceneProc");
            if(procType!=null)flags=procType.GetField("flags");
        }
        if(procType!=null && flags!=null){
            foreach(Component c in Resources.FindObjectsOfTypeAll(procType)){
                if(!c || !c.gameObject.scene.isLoaded)continue;
                proc=c;scene=flags.GetValue(c) as HFlag;break;
            }
        }
        if(!scene)scene=FindObjectOfType<HFlag>();
    }
    void LateUpdate(){
        Locate();
        if(!active.Value || !scene || !scene.isFreeH){Restore();return;}
        if(!applied){
            originalRamp=Shader.GetGlobalTexture("_RampG");
            originalWidth=Shader.GetGlobalFloat("_linewidthG");
            originalLine=Shader.GetGlobalColor("_LineColorG");
            originalShadow=Shader.GetGlobalColor("_ambientshadowG");
            applied=true;
            Logger.LogInfo("Free H detected, applying character shader globals");
        }
        Shader.SetGlobalTexture("_RampG",ramp);
        ChaShader.ChangeLineWidth(width.Value);
        ChaShader.ChangeLineColor(ink.Value);
        ChaShader.ChangeAmbientShaodwColor(depth.Value);
        if(Time.realtimeSinceStartup<next)return;
        next=Time.realtimeSinceStartup+.85f;
        seen.Clear();
        foreach(var c in FindObjectsOfType<ChaControl>())
        foreach(var r in c.GetComponentsInChildren<Renderer>(true)){
            if(!(r is SkinnedMeshRenderer || r is MeshRenderer) || !seen.Add(r))continue;
            r.GetPropertyBlock(block);
            if(!block.isEmpty){
                if(!Ours()){owned.Remove(r);continue;}
                block.SetFloat("_rimpower",rim.Value);r.SetPropertyBlock(block);
                continue;
            }
            owned.Remove(r);
            bool ok=false;
            foreach(var m in r.sharedMaterials)
                if(m && m.HasProperty("_rimpower")){ok=true;break;}
            if(!ok)continue;
            block.SetFloat(Marker,1);
            block.SetFloat("_rimpower",Mathf.Clamp01(rim.Value));
            r.SetPropertyBlock(block);
            owned.Add(r);
        }
        foreach(var r in owned)if(!r || !seen.Contains(r))stale.Add(r);
        foreach(var r in stale){Release(r);owned.Remove(r);}
        stale.Clear();
        seen.Clear();

    }
    bool Ours(){return block.GetFloat(Marker)==1;}
    void Release(Renderer r){
        if(!r)return;
        r.GetPropertyBlock(block);
        if(Ours())r.SetPropertyBlock(null);
    }
    void Restore(){
        if(applied){
            Shader.SetGlobalTexture("_RampG",originalRamp);
            Shader.SetGlobalFloat("_linewidthG",originalWidth);
            Shader.SetGlobalColor("_LineColorG",originalLine);
            Shader.SetGlobalColor("_ambientshadowG",originalShadow);
            applied=false;next=0;originalRamp=null;
        }
        if(owned.Count==0)return;
        foreach(var r in owned)Release(r);
        owned.Clear();
    }
    void OnDisable(){Restore();}
    void OnDestroy(){
        Save();if(font)Destroy(font);
        Restore();
        if(ramp)Destroy(ramp);
    }
}

