using System;
using System.Collections.Generic;
namespace BepInEx.Configuration{
 public struct KeyboardShortcut{public KeyboardShortcut(UnityEngine.KeyCode main,params UnityEngine.KeyCode[] mods){if(main!=UnityEngine.KeyCode.F7||mods[0]!=UnityEngine.KeyCode.LeftControl)throw new Exception();} public bool IsDown(){return UnityEngine.Input.ctrl && UnityEngine.Input.f7;}}
 public class SettingChangedEventArgs:EventArgs{}
 public class ConfigEntry<T>{public T Value;}
 public class File{public bool SaveOnConfigSet;public void Save(){}public event EventHandler<SettingChangedEventArgs> SettingChanged=delegate{};public ConfigEntry<T> Bind<T>(string a,string b,T v,string c){return new ConfigEntry<T>{Value=v};}}
}
namespace BepInEx{
 public class BepInPlugin:Attribute{public BepInPlugin(params string[] p){}}
 [AttributeUsage(AttributeTargets.Class,AllowMultiple=true)]public class BepInProcess:Attribute{public BepInProcess(string p){}}
 public class BaseUnityPlugin{
 public Configuration.File Config=new Configuration.File();public BaseUnityPlugin Logger{get{return this;}}public void LogInfo(string s){Console.WriteLine(s);}
 public static HFlag flag=new HFlag();public static ChaControl c=new ChaControl();
 public T FindObjectOfType<T>(){return (T)(object)flag;}public T[] FindObjectsOfType<T>(){return new T[]{(T)(object)c};}public int GetInstanceID(){return 7;}public void Destroy(object o){}
 }}
public class HFlag:UnityEngine.Obj{public bool isActiveAndEnabled=true,isFreeH;}
public class ChaControl{public UnityEngine.Renderer[] rr;public T[] GetComponentsInChildren<T>(bool b){return (T[])(object)rr;}}
namespace UnityEngine{
 public class Obj{public static implicit operator bool(Obj o){return o!=null;}}
 public class Texture:Obj{} public class Texture2D:Texture{public Texture2D(params object[] p){}public object name,hideFlags,wrapMode,filterMode;public void SetPixel(int i,int j,Color c){}public void Apply(bool a,bool b){}}
 public enum TextureFormat{RGBA32} public enum HideFlags{HideAndDontSave}public enum TextureWrapMode{Clamp}public enum FilterMode{Bilinear}
 public struct Color{public Color(params float[] p){}}public struct Vector4{public Vector4(params float[] p){}}
 public static class Time{public static float realtimeSinceStartup;}
 public enum KeyCode{F7,F9,LeftControl,LeftShift,RightShift}public class Input{public static bool GetKey(KeyCode k){return shift;}public static bool shift,f9,ctrl,f7;public static bool GetKeyDown(KeyCode k){return f9;}public static void ResetInputAxes(){}}
 public class Mathf{public static float Max(float a,float b){return Math.Max(a,b);}public static float Clamp(float v,float a,float b){return Math.Min(b,Math.Max(a,v));}public static float Clamp01(float v){return v;}}
 public class Material:Obj{public bool HasProperty(string s){return true;}}
 public class MaterialPropertyBlock{
 public Dictionary<string,object> d=new Dictionary<string,object>();
 public bool isEmpty{get{return d.Count==0;}}
 public float GetFloat(string k){return d.ContainsKey(k)?(float)d[k]:0;}
 public Texture2D GetTexture(string k){return d.ContainsKey(k)?(Texture2D)d[k]:null;}
 public void SetTexture(string k,Texture2D v){d[k]=v;}public void SetFloat(string k,float v){d[k]=v;}public void SetVector(string k,Vector4 v){d[k]=v;}}
 public class Renderer:Obj{
 public Material[] sharedMaterials={new Material()};public MaterialPropertyBlock p=new MaterialPropertyBlock();
 public void GetPropertyBlock(MaterialPropertyBlock b){b.d=new Dictionary<string,object>(p.d);}
 public void SetPropertyBlock(MaterialPropertyBlock b){p.d.Clear();if(b!=null)p.d=new Dictionary<string,object>(b.d);}}
 public class MeshRenderer:Renderer{}public class SkinnedMeshRenderer:Renderer{}

 public class Component:Obj{public Component gameObject,scene;public bool isLoaded=true;}
 public class HSceneProc:Component{public HFlag flags=BepInEx.BaseUnityPlugin.flag;public HSceneProc(){gameObject=scene=this;}}
 public class Resources{public static Component[] FindObjectsOfTypeAll(Type t){return new Component[]{new HSceneProc()};}}
 public class Font:Obj{public static Font CreateDynamicFontFromOSFont(string s,int i){return new Font();}}
 public struct Rect{public float x,y,width,height;public Rect(float a,float b,float c,float d){x=a;y=b;width=c;height=d;}public bool Contains(object o){return false;}}
 public class Screen{public static int width=1920,height=1080;}
 public class Event{public static Event current=new Event();public object mousePosition;}
 public class GUI{public static GUI skin=new GUI();public Font font;public static int depth;public static bool click;
 public static Rect Window(int id,Rect r,Action<int> draw,string name){draw(id);return r;}
 public static void DragWindow(Rect r){}public static void Label(Rect r,string s){}
 public static bool Button(Rect r,string s){return click&&r.y==65;}
 public static float HorizontalSlider(Rect r,float v,float a,float b){return r.y==123?.77f:v;}}
 public class Shader{public static Texture tex;public static float width=.307f;
 public static Texture GetGlobalTexture(string s){return tex;}public static Color GetGlobalColor(string s){return new Color();}public static float GetGlobalFloat(string s){return width;}
 public static void SetGlobalFloat(string s,float v){width=v;}public static void SetGlobalColor(string s,Color c){}public static void SetGlobalTexture(string s,Texture v){tex=v;}}
 public class ChaShader{public static void ChangeLineWidth(float x){Shader.width=x;}public static void ChangeLineColor(float x){}public static void ChangeAmbientShaodwColor(float x){}}
 public class Test: BepInEx.BaseUnityPlugin{
 static void Check(bool ok){if(!ok)throw new Exception();}
 public static void Main(){
 var t=new FreeHToon();
 Action<string> call=s=>typeof(FreeHToon).GetMethod(s,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(t,null);
 Action tick=()=>{Time.realtimeSinceStartup++;call("LateUpdate");};
 var a=new SkinnedMeshRenderer();var b=new MeshRenderer();b.p.SetFloat("foreign",1);
 c.rr=new Renderer[]{a,b};call("Awake");tick();Check(a.p.isEmpty);
 Input.f9=true;call("Update");call("OnGUI");Input.f9=false;Input.f7=true;call("Update");Check(!(bool)typeof(FreeHToon).GetField("show",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(t));Input.ctrl=true;call("Update");
 flag.isFreeH=true;tick();Check(Shader.tex!=null&&b.p.d.Count==1&&Shader.width==.49f);
 call("OnGUI");tick();Check(Shader.width==.77f);
 GUI.click=true;call("OnGUI");tick();Check(Shader.tex==null&&Shader.width==.307f&&a.p.isEmpty);
 call("OnGUI");tick();Check(Shader.tex!=null&&Shader.width==.77f);
 call("Update");call("OnGUI");tick();Check(Shader.tex!=null);
 c.rr=new Renderer[]{b};tick();Check(a.p.isEmpty);
 c.rr=new Renderer[]{a,b};tick();flag.isFreeH=false;tick();Check(a.p.isEmpty&&b.p.GetFloat("foreign")==1);
 flag.isFreeH=true;tick();call("OnDisable");Check(a.p.isEmpty);
 float last=0;var levels=new HashSet<float>();for(int i=0;i<256;i++){float v=FreeHToon.Ramp(i/255f);Check(v>=last&&v<=1);last=v;if(i>0&&v==FreeHToon.Ramp((i-1)/255f))levels.Add(v);}
 Check(levels.Count==3);Console.WriteLine("PASS");}
 }}
